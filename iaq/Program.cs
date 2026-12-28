using System.Data;

namespace iaq
{
    /// <summary>
    /// The actual program itself.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The program title as ASCII art.
        /// </summary>
        public const string art = "8888888        d8888  .d88888b.                    888    d8b\r\n  888         d88888 d88P\" \"Y88b                   888    Y8P\r\n  888        d88P888 888     888                   888\r\n  888       d88P 888 888     888 888  888  8888b.  888888 888  .d88b.  88888b.  .d8888b\r\n  888      d88P  888 888     888 888  888     \"88b 888    888 d88\"\"88b 888 \"88b 88K\r\n  888     d88P   888 888 Y8b 888 888  888 .d888888 888    888 888  888 888  888 \"Y8888b.\r\n  888    d8888888888 Y88b.Y8b88P Y88b 888 888  888 Y88b.  888 Y88..88P 888  888      X88\r\n8888888 d88P     888  \"Y888888\"   \"Y88888 \"Y888888  \"Y888 888  \"Y88P\"  888  888  88888P'\r\n                            Y8b";
        
        /// <summary>
        /// The real actual program method itself.
        /// </summary>
        public static void Main()
        {
            var conf = new Configuration();
            string reset = conf.ColorScheme.Reset;
            string command = conf.ColorScheme.Command.GetForegroundString();
            Console.WriteLine(art);
            Console.Write($"{command}[COMMAND]{reset} ");
        }
    }

    /// <summary>
    /// Represents an RGB color used in the <see cref="ColorScheme">ColorScheme</see> class.
    /// </summary>
    /// <param name="R">The red value of the color 0-255</param>
    /// <param name="G">The green value of the color 0-255</param>
    /// <param name="B">The blue calue of the color 0-255</param>
    public record struct Color(int R, int G, int B)
    {
        /// <summary>
        /// Generates the string to set the foreground color to the color.
        /// </summary>
        /// <seealso cref="GetBackgroundString()"/>
        /// <returns>The generated color string</returns>
        public readonly string GetForegroundString() => $"\x1b[38;2;{R};{G};{B}m";

        /// <summary>
        /// Generates the string to set the background color to the color.
        /// </summary>
        /// <seealso cref="GetForegroundString()"/>
        /// <returns>The generated color string</returns>
        public readonly string GetBackgroundString() => $"\x1b[48;2;{R};{G};{B}m";
    }

    /// <summary>
    /// Represents the color scheme used in the IAQuations terminal.
    /// </summary>
    public class ColorScheme
    {
        /// <summary>
        /// The color that is used for the [COMMAND] prompt when the program is waiting for the user to input a command. Blue (0000ff) by default.
        /// </summary>
        public Color Command = new(0, 0, 255);

        /// <summary>
        /// The color that is used for special text. Cyan (00ffff) by default.
        /// </summary>
        public Color Special = new(0, 255, 255);

        /// <summary>
        /// String that allows you to reset the colors and formatting
        /// </summary>
        public readonly string Reset = "\x1b[0m";

        /// <summary>
        /// String that allows you to set 
        /// </summary>
        public readonly string Bold = "\x1b[1m";
    }

    /// <summary>
    /// The configuration for IAQuations terminal.
    /// </summary>
    public class Configuration
    {
        /// <summary>
        /// The color scheme for IAQuations terminal
        /// </summary>
        public ColorScheme ColorScheme = new();
    }
}