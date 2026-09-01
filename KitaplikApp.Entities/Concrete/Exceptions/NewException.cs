using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Entities.Concrete.Exceptions
{
    public class NewException : BaseException
    {
        public NewException(string message) : base(message)
        {
        }
    }
}
