//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Service.Test
{
    public class BaseTest
    {
        public static CMSUserSModel user = new CMSUserSModel()
        {
            ID = 1,
            Avatar = "",
            Mobile = "",
            Name = "chenzhuojie",
            NickName = "陈卓杰",
        };
    }
}
