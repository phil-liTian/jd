using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MallcooOpenPlatform.User
{
    public class UserInfo
    {
        public string OpenUserID { get; set; }
        public string NickName { get; set; }
        public string Avatar { get; set; }
        public string Mobile { get; set; }
        public string WXOpenID { get; set; }
        public string MallCardNo { get; set; }
        public string MallCardName { get; set; }
        public string ThirdPartyCardID { get; set; }
        public string ThirdPartyCardNo { get; set; }
        public double Score { get; set; }
        public long MallCardTypeID { get; set; }
        public string UserName { get; set; }
        public int Gender { get; set; }
        public int? Age { get; set; }
        public string Birthday { get; set; }
    }
}
