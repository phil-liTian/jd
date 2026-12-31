using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite
{
    public class DictData
    {
        /// <summary>
        /// 商家列表排序
        /// 1:默认排序，2：点赞最多，3：优惠优先，:4：团购优先，5：名称A~Z，6：名称Z~A
        /// </summary>
        public readonly static Dictionary<int, string> ShopSortDict = new Dictionary<int, string>()
        {
            { 1, "默认排序"},
            { 2, "点赞最多"},
            { 3, "优惠优先"},
            { 4, "团购优先"},
            { 5, "名称A~Z"},
            { 6, "名称Z~A"}
        };

        /// <summary>
        /// 优惠活动排序
        /// 1：开始时间降序，2：开始时间升序，3：结束时间降序，4：结束时间升序，5：默认排序
        /// </summary>
        public readonly static Dictionary<int, string> PromotionSortDict = new Dictionary<int, string>() {
            {1,"开始时间降序" },
            {2,"开始时间升序" },
            {3,"结束时间降序" },
            {4,"结束时间升序" },
            {5,"默认排序" }
        };

        /// <summary>
        /// 首页各个地方跳转地址的替换（将占位符替换成对应的域名）
        /// key：占位符，value：值
        /// </summary>
        public readonly static Dictionary<string, string> HomeIndexUrlDict = new Dictionary<string, string>()
        {
            { "{{SiteDomain_Home}}",BasicWebConfig.SiteDomain_Home},
            { "{{SiteDomain_UserCenter}}",BasicWebConfig.SiteDomain_UserCenter},
            { "{{SiteDomain_Park}}",BasicWebConfig.SiteDomain_Park},
            { "{{SiteDomain_Tuan}}",BasicWebConfig.SiteDomain_Tuan},
            { "{{SiteDomain_Movie}}",BasicWebConfig.SiteDomain_Movie}
        };
    }
}