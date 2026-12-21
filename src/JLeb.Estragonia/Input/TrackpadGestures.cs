using Avalonia;
using Avalonia.Input;
using Avalonia.Input.Raw;

namespace JLeb.Estragonia.Input;

/// <summary>
/// Godot's trackpad gestures as Avalonia input, the way Avalonia's own macOS backend (Avalonia.Native's <c>AvnView.mm</c>)
/// reports them: a two-finger scroll is a mouse wheel, a pinch a <see cref="RawPointerEventType.Magnify"/> gesture.
/// <para>
/// Godot on macOS turns a scroll with precise deltas and a phase (every trackpad and Magic Mouse scroll) into an
/// <c>InputEventPanGesture</c> whose delta is <c>-0.03 ×</c> the event's scrolling delta in points, and a pinch into an
/// <c>InputEventMagnifyGesture</c> whose factor is <c>1 + magnification</c>. Avalonia.Native makes a wheel delta of the
/// scrolling delta divided by 50 and a magnify delta of the magnification, so a list scrolls by as much here as it does in an
/// Avalonia window of its own.
/// </para>
/// </summary>
public static class TrackpadGestures {

	/// <summary>What Godot's macOS backend multiplies a precise scrolling delta by before negating it into a pan delta.</summary>
	public const double GodotPanPerPoint = 0.03;

	/// <summary>The points of a precise scrolling delta Avalonia.Native counts as one wheel step.</summary>
	public const double PointsPerWheelStep = 50.0;

	/// <summary>The Avalonia wheel delta for a Godot pan delta (positive Y scrolls towards the top, positive X towards the left).</summary>
	public static Vector WheelDelta(double panX, double panY) {
		const double scale = 1.0 / (GodotPanPerPoint * PointsPerWheelStep);
		return new Vector(-panX * scale, -panY * scale);
	}

	/// <summary>The Avalonia magnify delta for a Godot magnify factor (above 0 when the fingers move apart).</summary>
	public static Vector MagnifyDelta(double factor)
		=> new(factor - 1.0, factor - 1.0);

	/// <summary>A two-finger scroll as Avalonia's wheel event.</summary>
	public static RawMouseWheelEventArgs Wheel(IInputDevice device, ulong timestamp, IInputRoot root, Point position,
		double panX, double panY, RawInputModifiers modifiers)
		=> new(device, timestamp, root, position, WheelDelta(panX, panY), modifiers);

	/// <summary>A pinch as Avalonia's magnify gesture (raised as <see cref="InputElement.PointerTouchPadGestureMagnifyEvent"/>).</summary>
	public static RawPointerGestureEventArgs Magnify(IInputDevice device, ulong timestamp, IInputRoot root, Point position,
		double factor, RawInputModifiers modifiers)
		=> new(device, timestamp, root, RawPointerEventType.Magnify, position, MagnifyDelta(factor), modifiers);

}
