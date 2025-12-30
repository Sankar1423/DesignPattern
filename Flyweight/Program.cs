// Flyweight pattern minimizes memory usage by sharing common object data among many objects instead of
// duplicating it.

using Flyweight;

CharacterFactory factory = new CharacterFactory();

string text = "HELLO";

int x = 0;
foreach (char c in text)
{
    ICharacter character = factory.GetCharacter(c);
    character.Display(x, 0); // extrinsic state
    x += 10;
}

Console.ReadLine();
//In UI or text editors, thousands of similar objects exist. Flyweight shares common data like font and color
//and passes unique data like position externally, drastically reducing memory usage.”