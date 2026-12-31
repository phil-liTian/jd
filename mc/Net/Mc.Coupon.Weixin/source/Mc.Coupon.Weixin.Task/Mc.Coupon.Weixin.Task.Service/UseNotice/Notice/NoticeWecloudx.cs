using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Task.Repository;
using Mc.Coupon.Weixin.ThirdService.ContractModel;
using Mc.Coupon.Weixin.ThirdService.Service;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Service.UseNotice.Notice
{
    /// <summary>
    /// 平安
    /// </summary>
    public class NoticeWecloudx : IUseNotice
    {
        private readonly CardVoucherRuleRepoAsync ruleRepo = RepositoryContainer.Resolve<CardVoucherRuleRepoAsync>();

        bool IUseNotice.CheckNoticeType(NoticeType noticeType)
        {
            return noticeType == NoticeType.Wecloudx;
        }

        async Task<bool> IUseNotice.Notice(UseNoticeConfig config, UseNoticeTask task)
        {
            var that = this as IUseNotice;

            //推送前检查
            bool checkResult = await Check(that, config, task);
            if (!checkResult)
            {
                return true;
            }

            WecloudxRequest useRequest = new WecloudxRequest() { request_id = task.ID, encrypt_data = task.Request };
            WecloudxResponse useResponse = await WecloudxService.GetInstance.UseNotice(useRequest, config.IdentityID, config.PubKey, config.Url);
            task.Response += string.Format("【{0}|{1}】", config.NoticeType, Newtonsoft.Json.JsonConvert.SerializeObject(useResponse));
            //成功
            return useResponse.code == 0;
        }

        private async Task<bool> Check(IUseNotice that, UseNoticeConfig config, UseNoticeTask task)
        {
            if (!that.CheckNoticeType(config.NoticeType))
            {
                return false;
            }

            if (config.RuleIDs == null || config.RuleIDs.Count == 0)
            {
                task.Response += string.Format("【{0}|未找到配置券模板，直接成功(RuleIDs无值)】", config.NoticeType);
                return false;
            }

            #region 是否曾推送成功过
            if (task.SuccessResults != null)
            {
                var successResult = task.SuccessResults.FirstOrDefault(x => x.NoticeType == config.NoticeType);
                if (successResult != null && successResult.NoticeResult)
                {
                    return false;
                }
            }
            #endregion

            #region 判断被核销券在不在配置的券模板中
            List<CardVoucherRule> ruleList = await ruleRepo.GetBaseInfoByIDs(config.RuleIDs);
            CardVoucherRule rule = ruleList.FirstOrDefault(x => x.RuleNo == task.StockID);
            if (rule == null)
            {
                task.Response += string.Format("【{0}|未找到配置券模板，直接成功(无需推送)】", config.NoticeType);
                return false;
            }
            #endregion

            return true;
        }
    }
}
