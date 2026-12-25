using System;

namespace JLeb.Estragonia.Input;

/// <summary>
/// The text a Godot key press types into Avalonia, the way Avalonia's own platforms report it: only a printable character.
/// <para>
/// Godot gives a key with Ctrl held the control character of its letter (Ctrl+S is U+0013 on Windows) or no character at all
/// (U+0000). Avalonia's Win32 backend sends no text input for either (its <c>WM_CHAR</c> handling skips control characters), so
/// a <c>TextBox</c> never types one and the key goes on unhandled — to the application's own shortcut. Sending it as text
/// would type an invisible character into the focused field and mark the key handled, so Ctrl+S would never save.
/// </para>
/// </summary>
public static class KeyText {

	/// <summary>
	/// The text for a key press's Unicode code point, or <see langword="null"/> when it types nothing: no character, a control
	/// character, or a value that is not a code point.
	/// </summary>
	public static string? Of(long unicode) {
		if (unicode <= 0 || unicode > 0x10FFFF || unicode is >= 0xD800 and <= 0xDFFF)
			return null;

		var text = Char.ConvertFromUtf32((int) unicode);
		return text.Length == 1 && Char.IsControl(text[0]) ? null : text;
	}

}
