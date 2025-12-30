using System;
using System.Collections.Generic;
using System.Text;

namespace Flyweight
{
    //Flyweight Interface
    public interface ICharacter
    {
        void Display(int x, int y); // extrinsic state
    }

    // Concrete Flyweight (Shared Object)
    public class Character : ICharacter
    {
        // Intrinsic (shared) state
        private readonly char _symbol;
        private readonly string _font;
        private readonly string _color;

        public Character(char symbol, string font, string color)
        {
            _symbol = symbol;
            _font = font;
            _color = color;
        }

        public void Display(int x, int y)
        {
            Console.WriteLine(
                $"Character '{_symbol}' at ({x},{y}) Font={_font}, Color={_color}"
            );
        }
    }
}
