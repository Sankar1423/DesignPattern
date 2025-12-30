using System;
using System.Collections.Generic;
using System.Text;

namespace Iterator
{
    public class UserCollection : IAggregate<string>
    {
        private List<string> _users = new List<string>
    {
        "Arun",
        "Bala",
        "Charan"
    };

        public IIterator<string> CreateIterator()
        {
            return new UserIterator(_users);
        }
    }

    public class UserIterator : IIterator<string>
    {
        private readonly List<string> _users;
        private int _position = 0;

        public UserIterator(List<string> users)
        {
            _users = users;
        }

        public bool HasNext()
        {
            return _position < _users.Count;
        }

        public string Next()
        {
            return _users[_position++];
        }
    }
}
