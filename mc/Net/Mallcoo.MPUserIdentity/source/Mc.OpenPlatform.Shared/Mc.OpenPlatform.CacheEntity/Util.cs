using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.CacheEntity
{
    internal static class Util
    {
        public const string GlobalPrefix = "cuser_"; //client user

        public const string Prefix_User = Util.GlobalPrefix + "User:";
        public const string Prefix_UserToken = Util.GlobalPrefix + "Token:";
    }
}
