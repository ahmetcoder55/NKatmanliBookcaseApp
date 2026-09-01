using System;
using System.Collections.Generic;
using System.Text;

namespace KitaplikApp.Entities.Concrete.Exceptions
{
    public abstract class BaseException:Exception
    {
        protected BaseException(string message):base(message)
        {
            
        }
    }
}
