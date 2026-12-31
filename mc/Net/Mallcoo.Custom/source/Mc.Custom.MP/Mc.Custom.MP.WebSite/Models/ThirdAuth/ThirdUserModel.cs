using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.ThirdAuth
{
    public class ThirdUserModel
    {
        public string prjName { get; set; }
        public string accountID { get; set; }
        public string accountName { get; set; }
        public string unitNo { get; set; }
        public string mobile { get; set; }

        public string redirectUrl { get; set; }

        public string nickName { get; set; }

        public string remark { get; set; }
        public string shopName { get; set; }
    }

    public class BindUserModel : ThirdUserModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }


    public class JYUserModel
    {
        public string Propertyname { get; set; }
        public string MerchantID { get; set; }
        public string Merchantname { get; set; }
        public string UnitNo { get; set; }
        public string Mobile { get; set; }
    }

}