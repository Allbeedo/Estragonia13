using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Platform;
using JLeb.Estragonia.Input;
using Xunit;

namespace JLeb.Estragonia.Tests;

/// <summary>
/// Godot's trackpad gestures in Avalonia (<see cref="TrackpadGestures"/>): a two-finger scroll scrolls a list as much as
/// Avalonia's own macOS backend would, a pinch raises the touchpad magnify event — the events Estragonia makes from
/// Godot's <c>InputEventPanGesture</c> and <c>InputEventMagnifyGesture</c>.
/// </summary>
public class TrackpadGesturesTests {

	[Fact]
	public void A_pan_is_the_wheel_avalonia_native_makes_from_the_same_scroll() {
		// 30 points of scrolling: Godot's pan delta is -0.03 × 30 = -0.9; Avalonia.Native's wheel delta is 30 / 50 = 0.6.
		var down = TrackpadGestures.WheelDelta(0, -0.9);
		Assert.Equal(0, down.X, 9);
		Assert.Equal(0.6, down.Y, 9);   // positive: towards the top, as a wheel turned up

		var sideways = TrackpadGestures.WheelDelta(1.5, 0);
		Assert.Equal(-1.0, sideways.X, 9);   // 50 points scrolled the other way: one step to the right
		Assert.Equal(0, sideways.Y, 9);
	}

	[Fact]
	public void A_pinch_is_its_magnification() {
		Assert.Equal(new Vector(0.25, 0.25), TrackpadGestures.MagnifyDelta(1.25));   // fingers apart
		Assert.True(TrackpadGestures.MagnifyDelta(0.9).X < 0);                       // fingers together
	}

	[AvaloniaFact]
	public void A_pan_reaches_the_control_under_the_pointer_as_a_wheel_and_a_pinch_as_a_magnify() {
		var target = new Border { Background = Avalonia.Media.Brushes.White, Width = 200, Height = 200 };
		var window = new Window { Content = target, Width = 200, Height = 200 };
		window.Show();
		Avalonia.Threading.Dispatcher.UIThread.RunJobs();
		AvaloniaHeadlessPlatform.ForceRenderTimerTick();
		Avalonia.Threading.Dispatcher.UIThread.RunJobs();

		Vector? wheeled = null, magnified = null;
		target.PointerWheelChanged += (_, e) => { wheeled = e.Delta; e.Handled = true; };   // as a list that scrolls
		target.AddHandler(InputElement.PointerTouchPadGestureMagnifyEvent, (_, e) => { magnified = e.Delta; e.Handled = true; });

		var impl = (ITopLevelImpl)window.PlatformImpl!;
		var root = (IInputRoot)impl.GetType().GetProperty("InputRoot")!.GetValue(impl)!;
		var mouse = GodotDevices.GetMouse(GodotDevices.EmulatedDeviceId);
		var at = new Point(100, 100);

		// Fingers moved up 150 points (natural scrolling: the content follows them): Godot's pan delta is +4.5.
		var wheel = TrackpadGestures.Wheel(mouse, 1, root, at, 0, 4.5, RawInputModifiers.None);
		impl.Input!(wheel);
		Assert.True(wheel.Handled);   // what Estragonia reports to Godot: the panel used it, Godot never sees it
		Assert.NotNull(wheeled);
		Assert.Equal(-3.0, wheeled!.Value.Y, 9);   // three wheel steps towards the bottom

		var pinch = TrackpadGestures.Magnify(mouse, 2, root, at, 1.2, RawInputModifiers.None);
		impl.Input!(pinch);
		Assert.True(pinch.Handled);
		Assert.Equal(0.2, magnified!.Value.X, 6);
		window.Close();
	}

}
