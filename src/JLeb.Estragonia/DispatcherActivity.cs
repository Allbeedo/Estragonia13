using System.Threading;

namespace JLeb.Estragonia;

/// <summary>
/// How much work Avalonia's dispatcher has handed Godot: a count of the posts its implementation made (signals for queued jobs, timer
/// ticks), from any thread. A host that slows its frames down while idle can compare it between frames to tell that work is queued —
/// Godot runs posted work once a frame, so a capped frame rate otherwise holds each step of async work back by a frame.
/// </summary>
public static class DispatcherActivity {

	private static long _posts;

	/// <summary>Gets the number of posts made so far.</summary>
	public static long Posts
		=> Interlocked.Read(ref _posts);

	private static long _ticks;

	/// <summary>Gets the number of timer ticks posted so far (a <c>DispatcherTimer</c>'s, Avalonia's own included) — not counted in <see cref="Posts"/>.</summary>
	public static long Ticks
		=> Interlocked.Read(ref _ticks);

	internal static void Posted()
		=> Interlocked.Increment(ref _posts);

	internal static void Ticked()
		=> Interlocked.Increment(ref _ticks);

}
