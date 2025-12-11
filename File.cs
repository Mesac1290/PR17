using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp41
{
    struct File
    {

        public FileAccess Permissions;

        public bool CanRead()
        {
            return Permissions != FileAccess.Read;
        }
        public bool CanWrite()
        {
            return Permissions != FileAccess.Write;
        }
    }
}
