using System;
using System.Collections.Generic;
using System.Text;

namespace Builder
{
    public interface IUserProfileBuilder
    {
        void BuildHeader();
        void BuildBody();
        void BuildFooter();
        UserProfileUI GetUI();
    }

}
