using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.MultiMedia.Upload.Exceptions
{
    public class EncryptException : Exception
    {
        public EncryptException(string msg)
        {
            this.Msg = msg;
        }

        public string Msg { get; set; }

    }
}
