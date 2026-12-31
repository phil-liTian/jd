using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mallcoo.ClientUser.WebApi.TDIdentify
{
    public class TDIdentifyException : Exception
    {
        public TDIdentifyException(int score, string result)
        {
            this.Score = score;
            this.Result = result;
        }

        public TDIdentifyException(int score, string result, string openId, string signid)
        {
            this.Score = score;
            this.Result = result;
            this.OpenID = openId;
            this.SignID = signid;
        }

        public int Score { get; set; }

        public string Result { get; set; }

        public string OpenID { get; set; }

        public string SignID { get; set; }

    }
}
