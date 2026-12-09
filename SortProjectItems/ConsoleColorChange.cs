using System;

public class ConsoleColorChange
	: IDisposable
{
	private readonly ConsoleColor original;

	public ConsoleColorChange(ConsoleColor to)
	{
		original = Console.ForegroundColor;
		Console.ForegroundColor = to;
	}

	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	private bool disposed;

	private void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			Console.ForegroundColor = original;
			disposed = true;
		}
	}
}