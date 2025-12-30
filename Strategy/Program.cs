// Strategy pattern allows selecting an algorithm at runtime by encapsulating it in a separate class

using Strategy;

List<string> users = new List<string>
        {
            "Arun",
            "Karthik",
            "Bo",
            "Suresh"
        };

ListView listView = new ListView();

// Sort by Name
listView.SetStrategy(new SortByName());
listView.Display(users);

// Sort by Length
listView.SetStrategy(new SortByLength());
listView.Display(users);

Console.ReadLine();
 
//Strategy object is swapped, Context behavior changes, No conditionals used

//In UI applications, sorting or validation rules can change. Strategy pattern encapsulates these behaviors
//and lets the UI switch them dynamically without using if–else blocks.