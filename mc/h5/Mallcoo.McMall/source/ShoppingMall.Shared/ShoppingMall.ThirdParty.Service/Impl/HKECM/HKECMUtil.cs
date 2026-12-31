using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM
{
    /// <summary>
    /// 海库ecm帮助类
    /// </summary>
    public static class HKECMUtil
    {
        /// <summary>
        /// 海库与猫酷的物流公司对应字典
        /// </summary>
        private static Dictionary<string, string> ExpressCompanyCompareDic = new Dictionary<string, string>()
        {
            { "SF", "顺丰速运" },{ "EMS","EMS"},{ "ZJS","宅急送"},{ "YTO","圆通速递"}
            ,{ "ZTO","中通速递"},{ "HTKY","百世快递"},{ "UC","优速物流"},{ "STO","申通快递"},{ "TTKDEX","天天快递"},{ "QFKD","全峰快递"},{ "FAST","快捷速递"}
            ,{ "POSTB","邮政快递"},{ "GTO","国通快递"},{ "YUNDA","韵达快运"},{ "JD","京东物流"}
        };

        /// <summary>
        /// 获取猫酷认识的物流公司名称
        /// </summary>
        /// <param name="expressCode"></param>
        /// <returns></returns>
        public static string GetExpressCompany(string expressCode)
        {
            if (string.IsNullOrWhiteSpace(expressCode))
            {
                return "";
            }

            if (ExpressCompanyCompareDic.ContainsKey(expressCode))
            {
                return ExpressCompanyCompareDic[expressCode];
            }

            return "商家自行配送";
        }

        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="timestampStr"></param>
        /// <returns></returns>
        public static string GetSign(string timestampStr)
        {
            string preSignStr = HKECMConfig.USER_ID + HKECMConfig.PASSWORD + timestampStr;
            return BaseService.EncryptMD5(preSignStr);
        }
    }
}
