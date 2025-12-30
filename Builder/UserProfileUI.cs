using System;
using System.Collections.Generic;
using System.Text;

namespace Builder
{
    public class UserProfileUI
    {
        public string? Header { get; set; }
        public string? Body { get; set; }
        public string? Footer { get; set; }

        public void Show()
        {
            Console.WriteLine(Header);
            Console.WriteLine(Body);
            Console.WriteLine(Footer);
        }
    }

}
