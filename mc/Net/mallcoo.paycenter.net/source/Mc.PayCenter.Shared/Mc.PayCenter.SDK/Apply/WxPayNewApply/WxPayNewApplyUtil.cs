using Mc.PayCenter.Entity.Apply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.Apply
{
    /// <summary>
    /// 电商收付通进件工具类
    /// </summary>
    public class WxPayNewApplyUtil
    {
        /// <summary>
        /// 添加分账方
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="mchName"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WxPayNewApplylReceiversAddResult> ReceiversAdd(string subMchId, string mchName,string relationType, WxBusinessApplyAccount account)
        {
            WxPayNewApplylReceiversData request = new WxPayNewApplylReceiversData()
            {
                account = subMchId,
                name = mchName,
                relation_type = relationType,
                type = "MERCHANT_ID",
                appid = account.ServiceAppId
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/receivers/add";
            return await WxPayNewApplyClient.PostAsync<WxPayNewApplylReceiversData, WxPayNewApplylReceiversAddResult>(url, request, account);
        }
    }
}
