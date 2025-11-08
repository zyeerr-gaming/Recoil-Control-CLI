using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
    [DllImport("user32.dll")]
    public static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    public static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    public static extern bool GetCursorPos(out POINT point);

    public struct POINT { public int X; public int Y; }

    const int VK_LBUTTON = 0x01;
    const int VK_RBUTTON = 0x02;

    static void Main()
    { 
        Console.WriteLine("=== Recoil Control (CLI) ===");
        Console.WriteLine("Made By - zyeerr");
        Console.WriteLine();

        bool EnableRCS = true;
        int RcCustomStrength = 7;
        int DelayRate = 7;

        Console.WriteLine($"Current strength: {RcCustomStrength}");
        Console.WriteLine("Press Enter to change strength, or Ctrl+C to quit.");
        Console.WriteLine("Hold LEFT + RIGHT mouse buttons to apply.");

        while (EnableRCS)
        {
            // Check for Enter key press to change strength
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Enter)
                {
                    Console.Write("\nEnter new recoil strength: ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out int strength))
                        RcCustomStrength = strength;
                    Console.WriteLine($"Strength set to {RcCustomStrength}. Press Enter to change again.");
                }
            }

            bool leftPressed = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
            bool rightPressed = (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;

            if (leftPressed && rightPressed)
            {
                if (GetCursorPos(out POINT currentPos))
                {
                    SetCursorPos(currentPos.X, currentPos.Y + RcCustomStrength);
                }
            }

            Thread.Sleep(DelayRate);
        }
    }
}