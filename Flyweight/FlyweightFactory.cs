using System;
using System.Collections.Generic;
using System.Text;

namespace Flyweight
{
    // Flyweight Factory (Very Important)
    public class CharacterFactory
    {
        private readonly Dictionary<char, ICharacter> _characters =
            new Dictionary<char, ICharacter>();

        public ICharacter GetCharacter(char key)
        {
            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(key, "Segoe UI", "Black");
            }

            return _characters[key];
        }
    }
}
