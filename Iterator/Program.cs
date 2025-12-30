//Iterator pattern provides a way to access elements of a collection sequentially without exposing its
//internal representation
using Iterator;

UserCollection users = new UserCollection();
IIterator<string> iterator = users.CreateIterator();

while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}
Console.ReadLine();

//Iterator pattern is used when UI needs to traverse a collection without knowing how the data is stored.
//It separates traversal logic from collection logic.