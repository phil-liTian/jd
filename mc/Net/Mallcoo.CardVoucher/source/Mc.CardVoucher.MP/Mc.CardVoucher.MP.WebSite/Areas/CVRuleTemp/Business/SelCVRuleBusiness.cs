using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.WebSite.Core;

namespace Mc.CardVoucher.MP.WebSite.Areas.CVRuleTemp.Business
{
    /// <summary>
    /// 选券控件Business
    /// </summary>
    public static class SelCVRuleBusiness
    {
        #region 获取列表表格中跳转到券模板的URL
        /// <summary>
        /// 获取列表表格中跳转到券模板的URL【商场券】
        /// </summary>
        /// <param name="platformType">所属平台</param>
        /// <param name="item">当前行的数据项</param>
        /// <returns></returns>
        public static string GetToRuleUrl(int platformType, CardVoucherRuleResponse item)
        {
            //商场券
            string toRuleUrl = string.Empty;
            switch ((Mc.CouponCenter.Enum.PlatformType)platformType)
            {
                case CouponCenter.Enum.PlatformType.Mallcoo: //猫酷券
                    if (item.LevelType == LevelType.Mall)
                    {
                        toRuleUrl = string.Format("{0}CardVoucher/CardVoucherEdit?cvrid={1}&mallID={2}&cvTypeID={3}&groupID=1", WebConfig.SiteDomain, item.ID, item.MallID, (int)item.Type);
                    }
                    else
                    {
                        toRuleUrl = string.Format("{0}GroupRule/CardVoucherView?cvrid={1}&mgroupID={2}&cvTypeID={3}", WebConfig.SiteDomain, item.ID, item.GroupID, (int)item.Type);
                    }
                    break;
                case CouponCenter.Enum.PlatformType.Weixin: //微信券
                    toRuleUrl = string.Format("{0}CardVoucherRule/List?&mallID={1}", WebConfig.Site_MP_WXCoupon, item.MallID);
                    break;
            }

            return toRuleUrl;
        }


        /// <summary>
        /// 获取列表表格中跳转到券模板的URL【集团券】
        /// </summary>
        /// <param name="item">当前行的数据项</param>
        /// <returns></returns>
        public static string GetToGroupRuleUrl(CardVoucherRuleResponse item)
        {
            //集团券
            string toGroupRuleUrl = string.Format("{0}GroupRule/CardVoucherEdit?cvrid={1}&mgroupID={2}&cvTypeID={3}&groupID=1", WebConfig.SiteDomain, item.ID, item.GroupID, (int)item.Type);
            return toGroupRuleUrl;
        }
        #endregion

        #region 获取新增猫酷券模板URL
        /// <summary>
        /// 获取新增猫酷券模板URL
        /// </summary>
        /// <param name="level">当前层级</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="mgroupID">集团ID</param>
        /// <returns></returns>
        public static string GetAddMallcooRuleUrl(LevelType level, long mallID, long mgroupID)
        {
            //新增猫酷券地址处理
            string addMallcooRuleUrl = string.Empty;

            //集团券
            if (level == LevelType.Group)
            {
                addMallcooRuleUrl = string.Format("{0}GroupRule/CardVoucherEdit?mgroupID={1}&groupID=1&cvrid=0&cvTypeID=", WebConfig.SiteDomain, mgroupID);
            }
            else if (level == LevelType.Mall)
            {
                addMallcooRuleUrl = string.Format("{0}CardVoucher/CardVoucherEdit?mallID={1}&groupID=1&cvrid=0&cvTypeID=", WebConfig.SiteDomain, mallID);
            }

            return addMallcooRuleUrl;
        }
        #endregion
    }
}