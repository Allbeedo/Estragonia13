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
/// What a key press types (<see cref="KeyText"/>): a printable character, never the control character Godot gives a key
/// with Ctrl held — otherwise Ctrl+S typed an invisible character into the focused field and never saved (B1035).
/// </summary>
public class KeyTextTests {

	[Fact]
	public void A_printable_character_is_typed_a_control_character_or_none_is_not() {
		Assert.Equal("s", KeyText.Of('s'));
		Assert.Equal("2", KeyText.Of('2'));
		Assert.Equal("ä", KeyText.Of('ä'));
		Assert.Equal("😀", KeyText.Of(0x1F600));   // beyond the first plane: a surrogate pair

		Assert.Null(KeyText.Of(0x13));   // Ctrl+S on Windows
		Assert.Null(KeyText.Of(0));      // a key with no character
		Assert.Null(KeyText.Of(0x7F));   // delete
		Assert.Null(KeyText.Of(0xD800)); // a lone surrogate is no code point
		Assert.Null(KeyText.Of(0x110000));
	}

	[AvaloniaFact]
	public void Ctrl_S_in_a_text_box_leaves_its_text_and_goes_on_unhandled() {
		var box = new TextBox { Text = "2", Width = 100 };
		var window = new Window { Content = box, Width = 200, Height = 100 };
		window.Show();
		box.Focus();
		box.SelectAll();
		Avalonia.Threading.Dispatcher.UIThread.RunJobs();

		var impl = (ITopLevelImpl)window.PlatformImpl!;
		var root = (IInputRoot)impl.GetType().GetProperty("InputRoot")!.GetValue(impl)!;

		// What GodotTopLevelImpl.OnKey sends for Ctrl+S: the key, then the text only when there is any.
		var down = new RawKeyEventArgs(GodotDevices.Keyboard, 1, root, RawKeyEventType.KeyDown, Key.S, RawInputModifiers.Control,
			PhysicalKey.S, "s");
		impl.Input!(down);
		var handled = down.Handled;
		if (KeyText.Of(0x13) is { } text) {
			var typed = new RawTextInputEventArgs(GodotDevices.Keyboard, 2, root, text);
			impl.Input!(typed);
			handled |= typed.Handled;
		}

		Assert.False(handled);           // Godot gets it: the application's Ctrl+S saves
		Assert.Equal("2", box.Text);     // and the field keeps what it had
		window.Close();
	}

}
