// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

#nullable enable

using System;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Events;
using osuTK;

namespace osu.Game.Graphics
{
    /// <summary>
    /// Wraps a drawable so it can be repositioned and resized by the UI layout editor.
    ///
    /// <para>
    /// While <see cref="UiLayout.EditMode"/> is active the wrapper shows an accent outline, a resize handle in its
    /// bottom-right corner and handles dragging; otherwise it passes all input through to its child.
    /// </para>
    ///
    /// <para>
    /// Wrappers nest safely: hit testing prefers the innermost wrapper, so each element moves on its own rather than
    /// dragging its whole parent group along.
    /// </para>
    /// </summary>
    public partial class UiMovable : Container
    {
        private readonly string key;

        /// <summary>
        /// The wrapped child's own position inside its parent. The editor stores deltas on top of this.
        /// </summary>
        private Vector2 basePosition;

        /// <summary>
        /// Pointer position (in the parent's space) where the current drag started.
        /// </summary>
        private Vector2 dragStartParentSpace;

        /// <summary>
        /// <see cref="Position"/> at the start of the current drag.
        /// </summary>
        private Vector2 dragOrigin;

        private float dragStartScale = 1f;
        private bool resizing;

        /// <summary>
        /// Screen-space distance from the scale anchor to the cursor when a resize drag started.
        /// </summary>
        private float resizeStartDistance;

        /// <summary>
        /// Screen-space point around which the element scales (its origin).
        /// </summary>
        private Vector2 resizeAnchor;

        /// <summary>
        /// Size of the square grab area in the bottom-right corner used for scaling, in local units.
        /// </summary>
        private const float resize_handle_size = 20f;

        private readonly Box resizeHandle;

        private UiMovable(string key)
        {
            this.key = key;
            Position = UiLayout.GetOffset(key);

            AddInternal(resizeHandle = new Box
            {
                Anchor = Anchor.BottomRight,
                Origin = Anchor.BottomRight,
                Size = new Vector2(resize_handle_size),
                Margin = new MarginPadding(2),
                Colour = OsuColour.Accent(0.95f),
                Alpha = 0,
            });
        }

        /// <summary>
        /// Wraps <paramref name="child"/> in a movable container, preserving the child's layout.
        /// </summary>
        public static UiMovable Wrap(string key, Drawable child)
        {
            var wrapper = new UiMovable(key)
            {
                Anchor = child.Anchor,
                Origin = child.Origin,
                Margin = child.Margin,
                RelativeSizeAxes = child.RelativeSizeAxes,
            };

            // the size of relative axes has to be copied across before auto-sizing is enabled: setting Size on a
            // CompositeDrawable which already has AutoSizeAxes throws.
            var relativeSize = Vector2.Zero;
            if ((child.RelativeSizeAxes & Axes.X) != 0) relativeSize.X = child.Size.X;
            if ((child.RelativeSizeAxes & Axes.Y) != 0) relativeSize.Y = child.Size.Y;

            wrapper.Size = relativeSize;

            // auto-size on every axis the child does not size relatively, so the wrapper matches the child's bounds.
            wrapper.AutoSizeAxes = Axes.Both & ~child.RelativeSizeAxes;
            wrapper.Child = child;
            wrapper.Scale = new Vector2(UiLayout.GetScale(key));

            // preserve absolute offsets the child already had; the editor only ever stores deltas on top of them.
            wrapper.basePosition = child.Position;
            wrapper.Position = wrapper.basePosition + UiLayout.GetOffset(key);

            child.Anchor = Anchor.TopLeft;
            child.Origin = Anchor.TopLeft;
            child.Margin = default;
            child.Position = Vector2.Zero;

            return wrapper;
        }

        /// <summary>
        /// Wraps <paramref name="child"/> so it can be moved by the layout editor while sitting inside a flow
        /// container. Flow containers recompute (and overwrite) the position of their direct children on every layout
        /// pass, which would snap a dragged element straight back; the returned holder takes that role instead and
        /// auto-sizes to the movable wrapper, leaving the wrapper's <see cref="Drawable.Position"/> fully free.
        /// </summary>
        public static Drawable WrapInFlow(string key, Drawable child)
        {
            return new Container
            {
                AutoSizeAxes = Axes.Both,
                Child = Wrap(key, child),
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            UiLayout.EditMode.ValueChanged += onEditModeChanged;
            UiLayout.Changed += onLayoutChanged;

            applyEditMode(UiLayout.EditMode.Value);
            onLayoutChanged();
        }

        protected override bool ShouldBeConsideredForInput(Drawable child)
        {
            if (!UiLayout.EditMode.Value)
                return base.ShouldBeConsideredForInput(child);

            // while editing, input has to reach nested wrappers (so each element can be grabbed on its own), but plain
            // content must be skipped so it cannot steal the drag or fire while the layout is being edited.
            return leadsToMovable(child);
        }

        /// <summary>
        /// Whether <paramref name="drawable"/> is itself a movable wrapper or a container that (transitively) holds one,
        /// in which case hit testing has to descend into it. Anything else is inert while editing.
        /// </summary>
        private static bool leadsToMovable(Drawable drawable)
        {
            if (drawable is UiMovable)
                return true;

            if (drawable is Container container)
            {
                foreach (var child in container.Children)
                {
                    if (leadsToMovable(child))
                        return true;
                }
            }

            return false;
        }

        protected override bool OnMouseDown(MouseDownEvent e)
        {
            if (!UiLayout.EditMode.Value)
                return false;

            resizing = isInsideResizeHandle(e.ScreenSpaceMousePosition);
            captureDragStart(e.ScreenSpaceMousePosition);

            if (resizing)
                captureResizeStart(e.ScreenSpaceMousePosition);

            // consume the click so the interface underneath is not accidentally activated while editing.
            return true;
        }

        protected override bool OnDragStart(DragStartEvent e)
        {
            if (!UiLayout.EditMode.Value)
                return false;

            captureDragStart(e.ScreenSpaceMousePosition);
            return true;
        }

        protected override void OnDrag(DragEvent e)
        {
            if (!UiLayout.EditMode.Value)
                return;

            if (resizing)
            {
                float currentDistance = Vector2.Distance(resizeAnchor, e.ScreenSpaceMousePosition);
                float ratio = resizeStartDistance > 1f ? currentDistance / resizeStartDistance : 1f;

                applyScale(dragStartScale * ratio);
                return;
            }

            // positions are expressed in the parent's space, so the visual delta is measured there directly.
            Vector2 currentPointer = parentSpaceOf(e.ScreenSpaceMousePosition);
            Position = dragOrigin + (currentPointer - dragStartParentSpace);
        }

        protected override void OnDragEnd(DragEndEvent e)
        {
            if (!UiLayout.EditMode.Value)
                return;

            if (resizing)
                UiLayout.SetScale(key, Scale.X);
            else
                UiLayout.SetOffset(key, Position - basePosition);

            resizing = false;
        }

        /// <summary>
        /// Mouse wheel scaling while hovering the element in edit mode.
        /// </summary>
        protected override bool OnScroll(ScrollEvent e)
        {
            if (!UiLayout.EditMode.Value)
                return false;

            applyScale(Scale.X * (e.ScrollDelta.Y > 0 ? 1.08f : 1f / 1.08f));
            UiLayout.SetScale(key, Scale.X);
            return true;
        }

        private void captureDragStart(Vector2 screenSpacePosition)
        {
            dragStartParentSpace = parentSpaceOf(screenSpacePosition);
            dragOrigin = Position;
            dragStartScale = Scale.X;
        }

        private void captureResizeStart(Vector2 screenSpacePosition)
        {
            resizeAnchor = originScreenPoint();
            resizeStartDistance = Vector2.Distance(resizeAnchor, screenSpacePosition);
        }

        private Vector2 parentSpaceOf(Vector2 screenSpacePosition)
            => Parent != null ? Parent.ToLocalSpace(screenSpacePosition) : screenSpacePosition;

        /// <summary>
        /// The screen-space point that stays fixed while scaling: the wrapper's own origin.
        /// </summary>
        private Vector2 originScreenPoint()
        {
            var quad = ScreenSpaceDrawQuad;

            switch (Origin)
            {
                default:
                case Anchor.Centre:
                    return quad.Centre;

                case Anchor.TopLeft:
                    return quad.TopLeft;

                case Anchor.TopRight:
                    return quad.TopRight;

                case Anchor.BottomLeft:
                    return quad.BottomLeft;

                case Anchor.BottomRight:
                    return quad.BottomRight;

                case Anchor.TopCentre:
                    return (quad.TopLeft + quad.TopRight) / 2;

                case Anchor.BottomCentre:
                    return (quad.BottomLeft + quad.BottomRight) / 2;

                case Anchor.CentreLeft:
                    return (quad.TopLeft + quad.BottomLeft) / 2;

                case Anchor.CentreRight:
                    return (quad.TopRight + quad.BottomRight) / 2;
            }
        }

        private bool isInsideResizeHandle(Vector2 screenSpacePosition)
        {
            var quad = ScreenSpaceDrawQuad;
            float reach = resize_handle_size * Math.Max(Scale.X, 0.0001f) * 0.9f;

            return Vector2.Distance(screenSpacePosition, quad.BottomRight) <= reach;
        }

        private void applyScale(float value)
        {
            Scale = new Vector2(Math.Clamp(value, UiLayout.MIN_SCALE, UiLayout.MAX_SCALE));
        }

        private void onEditModeChanged(ValueChangedEvent<bool> e) => applyEditMode(e.NewValue);

        private void applyEditMode(bool enabled)
        {
            if (enabled)
            {
                // BorderThickness requires masking, otherwise the game throws on draw.
                Masking = true;
                CornerRadius = 12;
                BorderThickness = 2f;
                BorderColour = OsuColour.Accent(0.85f);
                resizeHandle.FadeIn(120);
            }
            else
            {
                BorderThickness = 0f;
                Masking = false;
                resizeHandle.FadeOut(120);
                resizing = false;
            }
        }

        private void onLayoutChanged()
        {
            Position = basePosition + UiLayout.GetOffset(key);
            Scale = new Vector2(UiLayout.GetScale(key));
        }

        protected override void Dispose(bool isDisposing)
        {
            if (isDisposing)
            {
                UiLayout.EditMode.ValueChanged -= onEditModeChanged;
                UiLayout.Changed -= onLayoutChanged;
            }

            base.Dispose(isDisposing);
        }
    }
}
