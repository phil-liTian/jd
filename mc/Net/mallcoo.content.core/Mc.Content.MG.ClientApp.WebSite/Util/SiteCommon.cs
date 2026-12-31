using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Content.Entity.Sales;

namespace Mc.Content.MG.ClientApp.WebSite.Util
{
    public static class SiteCommon
    {


        public static ClientType GetClientType(this HttpContextBase context)
        {
           ClientType clientType = ClientType.Web;
            var request = context.Request;
           
            var _type = request["_type"];// 判断是否是商场app打开  1，安卓， 2.ios
            var _platform = request["_platform"];//判断是否猫管家app打开的 1.安卓 ，2ios
            if (!string.IsNullOrEmpty(_platform))
            {
                clientType = _platform == "1" ? ClientType.Android : ClientType.Ios;
            }
            else
            {
                if (!string.IsNullOrEmpty(_type))
                {
                    clientType = _type == "1" ? ClientType.Android : ClientType.Ios;
                }
                else if (!string.IsNullOrEmpty(request.UserAgent) && request.UserAgent.ToLower().Contains("micromessenger"))
                {
                    clientType = ClientType.WeiXin;
                }
                else
                {
                    clientType = ClientType.Web;
                }
            }

            return clientType;
        }

    }
}