using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel
{
   public  class AppUserRegisterDailyResponse : PageResponseModel<AppUserRegisterModel>
    {

    }

    public class AppUserRegisterModel
    {
        public string ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public string ShopID { get; set; }
        public string ShopName { get; set; }

        public string MallAreaID { get; set; }

        public string MallAreaName { get; set; }

     
        public DateTime Date { get; set; }
       
        public DateTime CreateTime { get; set; }

        public string AppSettingID { get; set; }
        /// <summary>
        /// 激活用户数
        /// </summary>
        public long InstallCount { get; set; }

        public long AndroidInstallCount { get; set; }

        public long IosInstallCount { get; set; }

        public long FollowCount { get; set; }

        public long CancelCount { get; set; }

        public long WxCount { get; set; }

        public long RegisterCount { get; set; }

        public long AndroidRegCount { get; set; }

        public long IOSRegCount { get; set; }

        public double RegRate { get; set; }

        public double AndroidRegRate { get; set; }

        public double IOSRegRate { get; set; }

        public long OutCount { get; set; }

        public double OutRate { get; set; }

        public double AndroidOutRate { get; set; }

        public double IOSOutRate { get; set; }

        public long AndroidOpenCount { get; set; }

        public long IOSOpenCount { get; set; }
        public long OpenCount { get; set; }

        public int Type { get; set; }

        public double Avg { get; set; }

        public long InstallAllCount { get; set; }
        public double CardRate { get; set; }

        public long CardCount { get; set; }

        public long CardOpenCount { get; set; }

        public long CardBindCount { get; set; }

        public long NetFollowCount { get; set; }
    }
   
}
