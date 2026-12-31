using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.Business
{
    /// <summary>
    /// 系统功能
    /// </summary>
    public class SysfuncBusiness
    {
        /// <summary>
        /// 根据系统功能获得url
        /// </summary>
        /// <returns></returns>
        public static string GetSysFuncURL(long mallID, ActivityType activityType)
        {
            string url = "";
            //home
            if (activityType == ActivityType.Wait)
            {
                url = "{{SiteDomain_Home}}{{MallID}}/Other/Comingsoon";
            }
            else if (activityType == ActivityType.Feedback)//意见反馈
            {
                url = "{{SiteDomain_Home}}{{MallID}}/Feedback/List";
            }
            else if (activityType == ActivityType.CouponPack)//我的券包
            {
                url = "{{SiteDomain_Home}}{{MallID}}/Coupon/Index";
            }
            else if (activityType == ActivityType.MyQueue)//我的排号
            {
                url = "{{SiteDomain_Home}}{{MallID}}/Food/RankList";
            }

            //uesr
            else if (activityType == ActivityType.Mine)
            {
                url = "{{SiteDomain_UserCenter}}{{MallID}}/Center";
            }
            else if (activityType == ActivityType.BonusSearch)
            {
                url = "{{SiteDomain_UserCenter}}{{MallID}}/Point/List";
            }
            else if (activityType == ActivityType.MemberBenefits)
            {
                url = "{{SiteDomain_UserCenter}}{{MallID}}/Right/Privilege";
            }
            else if (activityType == ActivityType.CheckIn)
            {
                url = "{{SiteDomain_UserCenter}}{{MallID}}/Checkin/Detail";
            }
            else if (activityType == ActivityType.Notice)
            {
                url = "{{SiteDomain_UserCenter}}{{MallID}}/Notice/List";
            }
            else if (activityType == ActivityType.SelfIntegral)
            {
                url = "{{SiteDomain_UserCenter}}{{MallID}}/SelfIntegral";
            }

            //park车场
            else if (activityType == ActivityType.Park)
            {
                url = "{{SiteDomain_Park}}{{MallID}}/Park/List";
            }
            else if (activityType == ActivityType.ParkOrder)
            {
                url = "{{SiteDomain_Park}}{{MallID}}/Order/List";
            }

            //团购
            else if (activityType == ActivityType.MallGroupon)
            {
                url = "{{SiteDomain_Tuan}}{{MallID}}/Order/Index";
            }

            //电影
            else if (activityType == ActivityType.MovieOrder)//电影订单
            {
                url = "{{SiteDomain_Movie}}{{MallID}}/Order/List";
            }

            return url;
        }

    }
}
