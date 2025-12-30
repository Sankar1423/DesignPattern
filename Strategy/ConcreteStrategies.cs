using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Strategy
{
    //Strategy Interface
    public interface ISortStrategy
    {
        void Sort(List<string> items);
    }

    //Concrete Strategies
    //Sort by Name(A–Z)
    public class SortByName : ISortStrategy
    {
        public void Sort(List<string> items)
        {
            items.Sort();
            Console.WriteLine("Sorted by Name");
        }
    }

    //Sort by Length
    public class SortByLength : ISortStrategy
    {
        public void Sort(List<string> items)
        {
            items.Sort((a, b) => a.Length.CompareTo(b.Length));
            Console.WriteLine("Sorted by Length");
        }
    }

    //Context(Uses Strategy)
    public class ListView
    {
        private ISortStrategy _sortStrategy;

        public void SetStrategy(ISortStrategy strategy)
        {
            _sortStrategy = strategy;
        }

        public void Display(List<string> items)
        {
            _sortStrategy.Sort(items);

            foreach (var item in items)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
        }
    }


    //✔ Context does not know sorting logic
    //✔ Just delegates to strategy
}
