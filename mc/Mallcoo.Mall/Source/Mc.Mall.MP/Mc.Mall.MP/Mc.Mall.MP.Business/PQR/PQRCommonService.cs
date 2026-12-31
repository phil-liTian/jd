using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PQR
{
    public class PQRCommonService
    {
        public static string UrlCompile_SP(ActivityType? type, TargetPageType viewType, long mallID, long? refID = null, string url = "", long? CategoryID = null, long? SubCategoryID = null)
        {
            var link = "";
            long cateID = CategoryID.HasValue ? CategoryID.Value : -1;
            long subCateID = SubCategoryID.HasValue ? SubCategoryID.Value : -1;

            string activityIndexUrl = BusWebConfig.SPLapp + "a/home/{0}/promotion/index?t=1&orderF=5&IsNew=true";//活动根分类 0:mid
            string activityListUrl = BusWebConfig.SPLapp + "a/home/{0}/promotion/list?t=1&cateID={1}&subCateID={2}&orderF=5&IsNew=true";//活动列表 0:mid
            string activityDetailUrl = BusWebConfig.SPLapp + "a/home/{0}/activity/detail?id={1}";//活动详情
            string promotionIndexUrl = BusWebConfig.SPLapp + "a/home/{0}/promotion/index?t=2&orderF=5&IsNew=true";//优惠根分类
            string promotionListUrl = BusWebConfig.SPLapp + "a/home/{0}/promotion/list?t=2&cateID={1}&subCateID={2}&orderF=5&IsNew=true";//优惠列表
            string promotionDetailUrl = BusWebConfig.SPLapp + "a/home/{0}/promotion/detail?id={1}";//优惠详情
            string tuanListUrl = BusWebConfig.SPLapp + "a/tuan/{0}/tuan/index";
            string tuanDetailUrl = BusWebConfig.SPLapp + "a/tuan/{0}/tuan/detail?tid={1}";

            string shopListUrl = BusWebConfig.SPLapp + "a/home/{0}/shop/list";//商户列表
            string shopDetailUrl = BusWebConfig.SPLapp + "a/home/{0}/shop/detail?id={1}&_st_type={1}";//商户详情
            string resShopListUrl = BusWebConfig.SPLapp + "a/home/{0}/food/list";//餐饮商户列表
            string movieShopListUrl = BusWebConfig.SPLapp + "a/movie/{0}";//电影列表
            string movieShopDetailUrl = BusWebConfig.SPLapp + "a/home/{0}/shop/detail?id={1}";//电影商户详情

            string LuckDrawDetailUrl = BusWebConfig.SiteDomain_SPLuckDraw + "{0}/?biid={1}";

            //满赠
            string incentiveListUrl = BusWebConfig.SPLapp + "a/incentive/{0}/";
            string incentiveDetailUrl = BusWebConfig.SPLapp + "a/incentive/{0}/IncentiveInfo/detail?ibrID={1}";

            if (viewType == TargetPageType.List)
            {
                switch (type)
                {
                    case ActivityType.Activity:
                        if (cateID == -1)
                        {//根分类
                            link = string.Format(activityIndexUrl, mallID);
                        }
                        else
                        {
                            link = string.Format(activityListUrl, mallID, cateID, subCateID);
                        }
                        break;
                    case ActivityType.Promotion:
                        if (cateID == -1)
                        {//根分类
                            link = string.Format(promotionIndexUrl, mallID);
                        }
                        else
                        {
                            link = string.Format(promotionListUrl, mallID, cateID, subCateID);
                        }
                        break;
                    case ActivityType.MallGroupon:
                        link = string.Format(tuanListUrl, mallID);
                        break;
                    case ActivityType.Shop:
                        link = string.Format(shopListUrl, mallID);
                        break;
                    case ActivityType.ResShop:
                        link = string.Format(resShopListUrl, mallID);
                        break;
                    case ActivityType.Movie:
                        link = string.Format(movieShopListUrl, mallID);
                        break;

                    case ActivityType.Incentive:
                        link = string.Format(incentiveListUrl, mallID);
                        break;

                    default:
                        break;
                }
            }
            else if (viewType == TargetPageType.Detail)
            {
                switch (type)
                {
                    case ActivityType.Activity:
                        link = string.Format(activityDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.Promotion:
                        link = string.Format(promotionDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.MallGroupon:
                        link = string.Format(tuanDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.Shop:
                        link = string.Format(shopDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.ResShop:
                        link = string.Format(shopDetailUrl, mallID, refID.Value);
                        break;
                    case ActivityType.Movie:
                        link = string.Format(movieShopDetailUrl, mallID, refID.Value);
                        break;

                    case ActivityType.LuckDraw:
                        link = string.Format(LuckDrawDetailUrl, mallID, refID.Value);
                        break;

                    case ActivityType.Incentive:
                        link = string.Format(incentiveDetailUrl, mallID, refID.Value);
                        break;
                    default:
                        break;
                }
            }
            else if (viewType == TargetPageType.WebView)
            {
                link = url;
            }
            else if (viewType == TargetPageType.Link)
            {
                link = url;
            }
            return link;
        }
    }
}
