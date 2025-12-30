using System;
using System.Collections.Generic;
using System.Text;

namespace Builder
{
    public class UIManager
    {
        public void Build(IUserProfileBuilder builder)
        {
            builder.BuildHeader();
            builder.BuildBody();
            builder.BuildFooter();
        }
    }


}
