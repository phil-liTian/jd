using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.HostCore.Util
{
    /// <summary>
    /// 公共业务
    /// </summary>
    public static class CommonBLL
    {
        /// 
        /// <summary>
        /// 是否标准版商场
        /// </summary>
        public static bool IsSPMall(long mallID)
        {
            return mallID >= 10000;
        }


        #region 根据页面类型获取url

        public static string UrlCompile(this ActivityType type, TargetPageType viewType, long mallID, long? refID = null, string sID = null, string refName = null, int hc = 0, string url = "", long? cid = null, long? scid = null, long? CategoryID = null, long? SubCategoryID = null)
        {
            if (IsSPMall(mallID))
            {
                return UrlCompile_SP(type, viewType, mallID, refID, url, CategoryID, SubCategoryID);
            }

            var link = "javascript:void(0);";
            var paras = "_mid=" + mallID + "&_targetType=" + (int)viewType + "&_actType=" + (int)type + "&_url=" + "&cid=" + cid.GetValueOrDefault() + "&scid=" + scid.GetValueOrDefault();
            if (viewType == TargetPageType.List)
            {
                switch (type)
                {
                    case ActivityType.Activity:
                        if (hc == 1)
                        {
                            link = "/activity/eventlist?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Activity.Description() + "" + TargetPageType.List.Description());
                        }
                        else
                        {
                            link = "/activity/list?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Activity.Description() + "" + TargetPageType.List.Description());
                        }
                        break;
                    case ActivityType.Promotion:
                        if (hc == 1)
                        {
                            link = "/promotion/discountlist?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Promotion.Description() + "" + TargetPageType.List.Description());
                        }
                        else
                        {
                            link = "/promotion/list?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Promotion.Description() + "" + TargetPageType.List.Description());
                        }
                        break;
                    case ActivityType.MallGroupon:
                    case ActivityType.ShopGroupon:
                        link = "/v2/groupon/List?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.MallGroupon.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.Product:
                        link = "/mall/appdowntem/?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Product.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Shop:
                        link = "/Shop/List?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Shop.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.LuckDraw:
                    case ActivityType.Game:
                        link = "/game/List?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Game.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.Food:
                        link = "/food/shoplist?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Food.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.Movie:
                        link = "/movie/list?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Movie.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.MovieTheatre:
                        link = "/movie/CinemaList?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Movie.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.BonusExchange:
                        link = "/mallcard/mallgiftlist?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.BonusExchange.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.Park:
                        link = "/park/parklist?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Park.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.MallNews:
                        link = "/article/list?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.MallNews.Description() + "" + TargetPageType.List.Description());
                        break;
                    case ActivityType.AuctionActivity:
                        link = "/auction/index?" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.AuctionActivity.Description() + "" + TargetPageType.List.Description());
                        break;
                    default:
                        break;
                }

                link = WebConfig.PPLapp + link;
            }
            else if (viewType == TargetPageType.Detail)
            {
                switch (type)
                {
                    case ActivityType.Activity:
                    case ActivityType.PointEvent:
                        link = "/activity/p?pid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Activity.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Promotion:
                        link = "/promotion/detail?promtionId=" + refID + "&pid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Promotion + "" + TargetPageType.Detail);
                        break;
                    case ActivityType.MallGroupon:
                    case ActivityType.ShopGroupon:
                        link = "/groupon/p?gid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.MallGroupon.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Product:
                        link = "/mall/appdowntem/?pid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Product.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Shop:
                        link = "/shop/detail?shopId=" + refID + "&sid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Shop.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Game:
                        link = "/game/solt?gid=" + refID + "&_targetType=3&_actType=&_url=" + Uri.EscapeDataString("/game/solt?gid=" + refID + "") + "&_activityName=" + Uri.EscapeDataString(ActivityType.Shop.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.LuckDraw:
                        link = "/" + mallID + "/?biid=" + refID+ "&_needLogin=1";
                        break;
                    case ActivityType.Food:
                        link = "/food/detail?shopId=" + refID + "&sid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Shop.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Movie:
                        link = "/movie/detail?shopId=" + sID + "&movieid=" + refID + "&sid=" + sID + "&fid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Movie.Description() + "" + TargetPageType.Detail.Description());//有问题的。
                        break;
                    case ActivityType.BonusExchange:
                        link = "/mallcard/mallgiftdetail?gid=" + refID + "&sid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.BonusExchange.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.Park:
                        link = "/park/mallparkdetails?parkId=" + refID + "&pid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.Park.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.MallNews:
                        link = "/article/detail?id=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.MallNews.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    case ActivityType.AuctionActivity:
                        link = "/auction/detail?aid=" + refID + "&" + paras + "&_activityName=" + Uri.EscapeDataString(ActivityType.AuctionActivity.Description() + "" + TargetPageType.Detail.Description());
                        break;
                    default:
                        break;
                }

                if (type == ActivityType.LuckDraw)
                {
                    link = WebConfig.Lottery2Lapp + link;
                }
                else
                {
                    link = WebConfig.PPLapp + link;
                }
            }
            else if (viewType == TargetPageType.WebView)
            {
                link = url;
            }

            return link;
        }

        ///根据页面类型获取url 
        private static string UrlCompile_SP(ActivityType type, TargetPageType viewType, long mallID, long? refID = null, string url = "", long? CategoryID = null, long? SubCategoryID = null)
        {
            var link = "javascript:void(0);";
            long cateID = CategoryID.HasValue ? CategoryID.Value : -1;
            long subCateID = SubCategoryID.HasValue ? SubCategoryID.Value : -1;

            string activityIndexUrl = WebConfig.SPLapp + "a/home/{0}/promotion/index?t=1&orderF=5&IsNew=true";//活动根分类 0:mid
            string activityListUrl = WebConfig.SPLapp + "a/home/{0}/promotion/list?t=1&cateID={1}&subCateID={2}&orderF=5&IsNew=true";//活动列表 0:mid
            string activityDetailUrl = WebConfig.SPLapp + "a/home/{0}/activity/detail?id={1}";//活动详情
            string promotionIndexUrl = WebConfig.SPLapp + "a/home/{0}/promotion/index?t=2&orderF=5&IsNew=true";//优惠根分类
            string promotionListUrl = WebConfig.SPLapp + "a/home/{0}/promotion/list?t=2&cateID={1}&subCateID={2}&orderF=5&IsNew=true";//优惠列表
            string promotionDetailUrl = WebConfig.SPLapp + "a/home/{0}/promotion/detail?id={1}";//优惠详情
            string tuanListUrl = WebConfig.SPLapp + "a/tuan/{0}/tuan/index";
            string tuanDetailUrl = WebConfig.SPLapp + "a/tuan/{0}/tuan/detail?tid={1}";

            string shopListUrl = WebConfig.SPLapp + "a/home/{0}/shop/list";//商户列表
            string shopDetailUrl = WebConfig.SPLapp + "a/home/{0}/shop/detail?id={1}&_st_type={1}";//商户详情
            string resShopListUrl = WebConfig.SPLapp + "a/home/{0}/food/list";//餐饮商户列表
            string movieShopListUrl = WebConfig.SPLapp + "a/movie/{0}";//电影列表
            string movieShopDetailUrl = WebConfig.SPLapp + "a/home/{0}/shop/detail?id={1}";//电影商户详情
            string LuckDrawDetailUrl = WebConfig.SPLapp + "a/lottery/{0}/?biid={1}&_needLogin=1";//游戏
            string IncentiveUrl = WebConfig.SPLapp + "a/incentive/{0}/IncentiveInfo/detail?ibrID={1}";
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
                        link = string.Format(IncentiveUrl,mallID,refID.Value);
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
        #endregion

        #region 获取电商默认json
        /// <summary>
        /// 获取电商默认json
        /// </summary>
        /// <returns></returns>
        public static string GetJsonFile()
        {
            var jsonFile = System.Web.HttpRuntime.AppDomainAppPath + "Res/ShoppingIndexPage.json";
            var jsonStr= System.IO.File.ReadAllText(jsonFile,encoding: Encoding.GetEncoding("gb2312"));
            if(!string.IsNullOrEmpty(jsonStr))
            {
                jsonStr = jsonStr.Replace("\r", "").Replace("\n", "");
            }
            return jsonStr;
        }
        #endregion
    }
}
