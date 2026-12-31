using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

#if Mc_Coupon_API
namespace Mc.CardVoucher.API.Business
#else
namespace Mc.CardVoucher.MP.Business
#endif
{
    /// <summary>
    /// 券业务逻辑
    /// </summary>
    public class CouponBusiness
    {
        /// <summary>
        /// 猫酷券的券模块类别值
        /// </summary>
        public const int PLATFORMTYPE_VALUE = 1;

        #region 券模板编号
        /// <summary>
        /// 集团券模板编号前缀
        /// </summary>
        public const string RULE_NO_PREFIX_GROUP = "KQJT";

        /// <summary>
        /// 商场券模板编号前缀
        /// </summary>
        public const string RULE_NO_PREFIX_MALL = "KQ";

        /// <summary>
        /// 商户券模板编号前缀
        /// </summary>
        public const string RULE_NO_PREFIX_SHOP = "KQSH";
        #endregion

        #region 部分时段可用

        /// <summary>
        /// 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
        /// </summary>
        /// <param name="partTimeList">星期配置</param>
        /// <param name="dpTList">时段配置</param>
        /// <returns></returns>
        public static bool IsPartTimeUse(List<int> partTimeList, List<DailyPartTime> dpTList)
        {
            //配置了星期，且不是一周七天
            if (partTimeList != null && partTimeList.Count > 0 && partTimeList.Count < 7)
            {
                return true;
            }
            //配置了使用时段
            if (dpTList != null && dpTList.Count > 0)
            {
                return true;
            }

            return false;
        }
        #endregion

        #region 获取券Logo
        /// <summary>
        /// 获取券Logo
        /// </summary>
        /// <param name="rule">券模板实体</param>
        /// <param name="maxCount">获取最大的logo数量（默认：3）</param>
        /// <returns></returns>
        public static List<string> GetLogos(CardVoucherRule rule, int maxCount = 3)
        {
            if (rule == null) { return null; }
            return GetLogos(rule.Verification, rule.MallLogo, rule.JoinShopList, maxCount);
        }
        /// <summary>
        /// 获取券Logo
        /// </summary>
        /// <param name="verificationType">核销方</param>
        /// <param name="mallLogo">商场logo</param>
        /// <param name="joinShopList">核销商户集合</param>
        /// <param name="maxCount">获取最大的logo数量（默认：3）</param>
        /// <returns></returns>
        public static List<string> GetLogos(VerificationType verificationType, string mallLogo, List<JoinShop> joinShopList, int maxCount = 3)
        {
            List<string> logoList = new List<string>();
            if (verificationType == VerificationType.MallVerification)
            {
                if (!string.IsNullOrWhiteSpace(mallLogo))
                {
                    logoList.Add(mallLogo);
                }
            }
            else if (verificationType == VerificationType.ShopVerification)
            {
                foreach (var joinShop in joinShopList)
                {
                    if (!string.IsNullOrWhiteSpace(joinShop.Logo) && logoList.Count < maxCount)
                    {
                        logoList.Add(joinShop.Logo);
                    }
                    if (logoList.Count >= maxCount) { break; }
                }
            }

            return logoList;
        }
        #endregion

        #region 获取卡券模板编号
        /// <summary>
        /// 获取卡券模板编号
        /// </summary>
        /// <param name="maxRuleNo">数据库中最大卡券模板编号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="groupID">集团ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="addType">新增类别，具体描述见后台的“CardVoucherRuleService.Add”方法</param>
        /// <returns></returns>
        public static string GetCouponRuleNo(string maxRuleNo, long mallID, long groupID, long shopID, int addType)
        {
            //商户券（addType != 5 是因为商家赠与商场的券应该走商场券模板编号规则）
            if (mallID > 0 && shopID > 0 && addType != 5)
            {
                return GetCouponRuleNo_Shop(maxRuleNo, mallID, shopID);
            }
            //商场券 或 集团分配至商场券
            else if (mallID > 0)
            {
                return GetCouponRuleNo_Mall(maxRuleNo, mallID);
            }
            //集团券
            else if (groupID > 0)
            {
                return GetCouponRuleNo_Group(maxRuleNo, groupID);
            }

            return string.Empty;
        }

        #region 获取卡券模板编号【商场】
        /// <summary>
        /// 获取卡券模板编号
        /// </summary>
        /// <param name="maxRuleNo">数据库中最大卡券模板编号</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        private static string GetCouponRuleNo_Mall(string maxRuleNo, long mallID)
        {
            string DQTime = DateTime.Now.ToString("yyyyMMdd");

            //判断当前编号是否为空或者是否为同一天的
            if (string.IsNullOrEmpty(maxRuleNo) || DQTime != maxRuleNo.Substring(mallID.ToString().Length + 2, 8))
            {
                return RULE_NO_PREFIX_MALL + mallID + DQTime + "0001";
            }

            string number = ((Convert.ToInt32(maxRuleNo.Substring(mallID.ToString().Length + 10)) + 1).ToString()).PadLeft(4, '0');
            return RULE_NO_PREFIX_MALL + mallID + DQTime + number;

        }
        #endregion

        #region 获取卡券模板编号【集团】
        /// <summary>
        /// 获取卡券模板编号【集团】
        /// </summary>
        /// <param name="maxRuleNo">数据库中最大卡券模板编号</param>
        /// <param name="groupID">集团ID</param>
        /// <returns></returns>
        private static string GetCouponRuleNo_Group(string maxRuleNo, long groupID)
        {
            //固定集团ID长度
            string groupIDStr = groupID.ToString().PadLeft(4, '0');

            string DQTime = DateTime.Now.ToString("yyyyMMdd");

            //判断当前编号是否为空或者是否为同一天的
            if (string.IsNullOrEmpty(maxRuleNo) || DQTime != maxRuleNo.Substring(groupIDStr.ToString().Length + 4, 8))
            {
                return RULE_NO_PREFIX_GROUP + groupIDStr + DQTime + "0001";
            }

            string number = ((Convert.ToInt32(maxRuleNo.Substring(groupIDStr.ToString().Length + 12)) + 1).ToString()).PadLeft(4, '0');
            return RULE_NO_PREFIX_GROUP + groupIDStr + DQTime + number;
        }
        #endregion

        #region 获取卡券模板编号【商户】
        /// <summary>
        /// 获取卡券模板编号【商户】
        /// </summary>
        /// <param name="maxRuleNo">数据库中最大卡券模板编号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        private static string GetCouponRuleNo_Shop(string maxRuleNo, long mallID, long shopID)
        {
            //固定商户ID长度
            string groupIDStr = shopID.ToString().PadLeft(7, '0');

            string DQTime = DateTime.Now.ToString("yyyyMMdd");

            //判断当前编号是否为空或者是否为同一天的
            if (string.IsNullOrEmpty(maxRuleNo) || DQTime != maxRuleNo.Substring(groupIDStr.ToString().Length + 4, 8))
            {
                return RULE_NO_PREFIX_SHOP + groupIDStr + DQTime + "0001";
            }

            string number = ((Convert.ToInt32(maxRuleNo.Substring(groupIDStr.ToString().Length + 12)) + 1).ToString()).PadLeft(4, '0');
            return RULE_NO_PREFIX_SHOP + groupIDStr + DQTime + number;
        }
        #endregion

        #endregion

        #region 获取投放渠道编号

        /// <summary>
        /// 获取投放渠道编号
        /// </summary>
        /// <param name="maxRuleNo">数据库中最大编号</param>
        /// <returns></returns>
        public static string GetPutInChannelRuleNo(string maxRuleNo)
        {
            string DQTime = DateTime.Now.ToString("yyyyMMdd");

            //判断当前编号是否为空或者是否为同一天的
            if (string.IsNullOrEmpty(maxRuleNo) || DQTime != maxRuleNo.Substring(2, 8))
            {
                return "QD" + DQTime + "0001";
            }

            string number = ((Convert.ToInt32(maxRuleNo.Substring(10)) + 1).ToString()).PadLeft(4, '0');
            return "QD" + DQTime + number;
        }

        #endregion

        #region 生成券简介

        /// <summary>
        /// 生成券简介
        /// </summary>
        /// <param name="type"></param>
        /// <param name="DiscountAmount"></param>
        /// <param name="InsteadMoney"></param>
        /// <param name="InsteadTime"></param>
        /// <param name="Deductible"></param>
        /// <param name="ReduceMoney"></param>
        /// <param name="ExchangeInfo"></param>
        /// <param name="YouHuiInfo"></param>
        /// <param name="Desc"></param>
        /// <returns></returns>
        public static string GenerateCouponDesc(CardVoucherType type, double? DiscountAmount, double InsteadMoney, long InsteadTime, double? Deductible
            , double? ReduceMoney, string ExchangeInfo, string YouHuiInfo, string Desc)
        {
            CardVoucherRule cvr = new CardVoucherRule()
            {
                Type = type,
                DiscountAmount = DiscountAmount,
                InsteadMoney = InsteadMoney,
                InsteadTime = InsteadTime,
                Deductible = Deductible,
                ReduceMoney = ReduceMoney,
                ExchangeInfo = ExchangeInfo,
                YouHuiInfo = YouHuiInfo,
                Desc = Desc
            };
            return GenerateCouponDesc(cvr);
        }

        /// <summary>
        /// 生成券简介
        /// </summary>
        /// <param name="cvr"></param>
        public static string GenerateCouponDesc(CardVoucherRule cvr)
        {
            string desc = string.Empty;

            switch (cvr.Type)
            {
                case CardVoucherType.DiscountCoupon:
                    if (!cvr.Deductible.HasValue || cvr.Deductible == 0)
                    {
                        desc = string.Format("凭此券消费打{0}折", cvr.DiscountAmount.ToString());
                    }
                    else
                    {
                        desc = string.Format("凭此券消费打{0}折，满{1}元可以使用", cvr.DiscountAmount.ToString(), cvr.Deductible.ToString());
                    }
                    break;
                case CardVoucherType.ParkingTicket:
                    if (cvr.InsteadTime == 0)
                    {
                        desc = string.Format("凭此券可以抵用停车费{0}元", cvr.InsteadMoney.ToString());
                    }
                    else
                    {
                        desc = string.Format("凭此券可以免费停车{0}分钟;", cvr.InsteadTime.ToString());
                    }
                    break;
                case CardVoucherType.Vouchers:
                    if (!cvr.Deductible.HasValue || cvr.Deductible == 0)
                    {
                        desc = string.Format("价值{0}元代金券一张", cvr.ReduceMoney.ToString());
                    }
                    else
                    {
                        desc = string.Format("价值{0}元代金券一张，满{1}元可以使用", cvr.ReduceMoney.ToString(), cvr.Deductible.ToString());
                    }
                    break;
                case CardVoucherType.ExchangeVoucher:
                case CardVoucherType.EntranceVoucher:   //入场券的入场说明也放在“ExchangeInfo”中
                    desc = cvr.ExchangeInfo;
                    break;
                case CardVoucherType.Coupon:
                    desc = cvr.YouHuiInfo;
                    break;
                default:
                    desc = cvr.Desc == null ? "" : cvr.Desc;
                    break;

            }

            return desc;
        }
        #endregion

        #region 获取指定日期是星期几的数字

        /// <summary>
        /// 获取指定日期是星期几的数字
        /// </summary>
        /// <param name="dt">指定日期，不传就是今天</param>
        /// <returns></returns>
        public static int GetDayOfWeek(DateTime dt = default(DateTime))
        {
            if (dt == default(DateTime)) { dt = DateTime.Now; }
            switch (dt.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                case DayOfWeek.Sunday:
                    return 7;
                default:
                    return 1;
            }
        }

        #endregion

        #region 根据券类型获取其要展示的类型描述
        /// <summary>
        /// 根据券类型获取其要展示的类型描述
        /// </summary>
        /// <param name="type">券类型枚举</param>
        /// <returns>券类型枚举对应的描述</returns>
        public static string GetTypeDesc(CardVoucherType type)
        {
            switch (type)
            {
                case CardVoucherType.Vouchers:
                    return "代";
                case CardVoucherType.DiscountCoupon:
                    return "折";
                case CardVoucherType.ExchangeVoucher:
                    return "兑";
                case CardVoucherType.Coupon:
                    return "惠";
                case CardVoucherType.ParkingTicket:
                    return "停";
                case CardVoucherType.BuyCoupons:
                    return "团";
                case CardVoucherType.EntranceVoucher:
                    return "入";
            }

            return string.Empty;
        }
        /// <summary>
        /// 根据券类型获取其要展示的类型描述2
        /// </summary>
        /// <param name="type">券类型枚举</param>
        /// <returns>券类型枚举对应的描述</returns>
        public static string GetTypeDesc2(CardVoucherType type)
        {
            switch (type)
            {
                case CardVoucherType.Vouchers:
                    return "代金券";
                case CardVoucherType.DiscountCoupon:
                    return "折扣券";
                case CardVoucherType.ExchangeVoucher:
                    return "兑换券";
                case CardVoucherType.Coupon:
                    return "优惠券";
                case CardVoucherType.ParkingTicket:
                    return "停车券";
                case CardVoucherType.BuyCoupons:
                    return "团购券";
                case CardVoucherType.EntranceVoucher:
                    return "入场券";
            }

            return string.Empty;
        }
        #endregion

        #region 格式化TimeSpan

        /// <summary>
        /// 格式化TimeSpan
        /// </summary>
        /// <param name="ts"></param>
        /// <returns></returns>
        private static string TimeSpanFormat(TimeSpan ts)
        {
            if (ts == null || ts == new TimeSpan(0, 0, 0))
            {
                return null;
            }

            var time = ts.ToString();
            return time.Substring(0, time.Length - 3);
        }

        #endregion

        #region 获取时段

        /// <summary>
        /// 获取时段
        /// </summary>
        /// <param name="PartTimeList">每周可用时段</param>
        /// <param name="DPTList">每日可用时段</param>
        /// <returns></returns>
        public static string GetPartTime(List<int> PartTimeList, List<Entity.DailyPartTime> DPTList)
        {
            string msg = string.Empty;

            if (PartTimeList == null) { PartTimeList = new List<int>(); }
            if (DPTList == null) { DPTList = new List<DailyPartTime>(); }

            if (PartTimeList.Count == 7 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6) && PartTimeList.Contains(7))
            {
                msg = "周一至周日";
            }

            if (PartTimeList.Count == 6 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6))
            {
                msg = "周一至周六";
            }

            if (PartTimeList.Count == 5 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5))
            {
                msg = "周一至周五";
            }

            if (PartTimeList.Count == 4 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4))
            {
                msg = "周一至周四";
            }


            if (PartTimeList.Count == 3 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3))
            {
                msg = "周一至周三";
            }

            if (DPTList.Count == 0 && !string.IsNullOrEmpty(msg))
            {
                return msg;
            }

            if (DPTList.Count > 0 && !string.IsNullOrEmpty(msg))
            {
                foreach (var item in DPTList.FindAll(x => x.Week == 1))
                {
                    msg += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes));
                }
                return msg.Substring(0, msg.Length - 1);
            }



            string PartTime = "";
            int week = 0;

            if (PartTimeList.Contains(1))
            {
                PartTime += PartTime == "" ? "周一" : "、周一";
                week = 1;
            }
            if (PartTimeList.Contains(2))
            {
                PartTime += PartTime == "" ? "周二" : "、周二";
                week = 2;
            }
            if (PartTimeList.Contains(3))
            {
                PartTime += PartTime == "" ? "周三" : "、周三";
                week = 3;
            }
            if (PartTimeList.Contains(4))
            {
                PartTime += PartTime == "" ? "周四" : "、周四";
                week = 4;
            }
            if (PartTimeList.Contains(5))
            {
                PartTime += PartTime == "" ? "周五" : "、周五";
                week = 5;
            }
            if (PartTimeList.Contains(6))
            {
                PartTime += PartTime == "" ? "周六" : "、周六";
                week = 6;
            }
            if (PartTimeList.Contains(7))
            {
                PartTime += PartTime == "" ? "周日" : "、周日";
                week = 7;
            }

            if (DPTList.Count > 0)
            {
                foreach (var item in DPTList.FindAll(x => x.Week == week))
                {
                    PartTime += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes));
                }
                PartTime = PartTime.Substring(0, PartTime.Length - 1);
            }

            return PartTime;
        }

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="tiem"></param>
        /// <returns></returns>
        private static string TimeConvertToZero(int tiem)
        {
            return tiem == 0 ? "00" : tiem.ToString().PadLeft(2, '0');
        }

        #endregion

        #region 投放ID加密解密处理

        /// <summary>
        /// 投放ID加密
        /// </summary>
        /// <param name="PicmIDList"></param>
        /// <returns></returns>
        public static List<string> PICMIDEncrypt(List<long> PicmIDList)
        {
            var picmIDList = new List<string>();
            foreach (var item in PicmIDList)
            {
                picmIDList.Add(Mc.Web.Util.EncryptHelper.DES3Encrypt(item.ToString()));
            }
            return picmIDList;
        }

        /// <summary>
        /// 投放ID加密
        /// </summary>
        /// <param name="PICMID"></param>
        /// <returns></returns>
        public static string PICMIDEncrypt(long PICMID)
        {
            return Mc.Web.Util.EncryptHelper.DES3Encrypt(PICMID.ToString());
        }

        /// <summary>
        /// 投放ID解密
        /// </summary>
        /// <param name="PicmIDList"></param>
        /// <returns></returns>
        public static List<long> PICMIDDecrypt(List<string> PicmIDList)
        {
            var picmIDList = new List<long>();
            foreach (var item in PicmIDList)
            {
                picmIDList.Add(Convert.ToInt64(Mc.Web.Util.EncryptHelper.DES3Decrypt(item.ToString())));
            }
            return picmIDList;
        }

        /// <summary>
        /// 投放ID解密
        /// </summary>
        /// <param name="PICMID"></param>
        /// <returns></returns>
        public static long PICMIDDecrypt(string PICMID)
        {
            return Convert.ToInt64(Mc.Web.Util.EncryptHelper.DES3Decrypt(PICMID.ToString()));
        }

        #endregion

        #region 合成新的VCode

        /// <summary>
        /// 合成新的VCode
        /// </summary>
        /// <param name="type">卡券类型</param>
        /// <param name="oldVCode">旧VCode</param>
        /// <param name="ShowType">展示类型</param>
        /// <returns></returns>
        public static string SynthetizeVCode(CardVoucherType type, string oldVCode, CouponShowType ShowType)
        {
            //if(ShowType == CouponShowType.ThirdPartyBarCode)
            //{
            //    return oldVCode;
            //}

            switch (type)
            {
                case CardVoucherType.Vouchers:
                    return "957" + "01" + oldVCode;
                case CardVoucherType.DiscountCoupon:
                    return "957" + "02" + oldVCode;
                case CardVoucherType.ExchangeVoucher:
                    return "957" + "03" + oldVCode;
                case CardVoucherType.Coupon:
                    return "957" + "04" + oldVCode;
                case CardVoucherType.ParkingTicket:
                    return "957" + "05" + oldVCode;
                case CardVoucherType.BuyCoupons:
                    return "957" + "06" + oldVCode;
                case CardVoucherType.EntranceVoucher:
                    return "957" + "07" + oldVCode;

            }
            return oldVCode;
        }

        #endregion

        #region 券中心的券码
        /// <summary>
        /// 券中心的券码
        /// </summary>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public static string GetCenterVCode(string vcode)
        {
            if (string.IsNullOrWhiteSpace(vcode)) { return vcode; }
            string platformTypeStr = (CouponBusiness.PLATFORMTYPE_VALUE).ToString().PadLeft(2, '0');
            return string.Format("91{0}{1}", platformTypeStr, vcode);
        }
        #endregion

        #region 对查询的字段进行控制

        const int MAXSELECTSIZE = 100;//系统控制最大显示长度为100

        /// <summary>
        /// 对查询的字段进行控制
        /// </summary>
        /// <returns></returns>
        public static bool CheckAutoCompleteField(string fieldName, string fieldValue, int maxSelectSize)
        {
            //此处做如下两个校验规则
            //校验1：目前支持fieldName为"RuleNo"和"Name"的字段，以后此处扩展
            List<string> fields = new List<string>();
            fields.Add(nameof(CardVoucherRule.RuleNo));
            fields.Add(nameof(CardVoucherRule.Name));
            if (!fields.Contains(fieldName))//传递参数不对
            {
                return false;
            }

            //校验2：对最大长度maxSelectSize进行校验，防止恶意改参数攻击
            return maxSelectSize < MAXSELECTSIZE && maxSelectSize > 0;


        }

        #endregion

        #region 有效期描述

        /// <summary>
        /// 有效期描述（券模板上的，用户未领券时）
        /// </summary>
        /// <param name="indateType">券模板有效期类别</param>
        /// <param name="fixedDateBegin">固定日期-开始时间</param>
        /// <param name="fixedDateEnd">固定日期-结束时间</param>
        /// <param name="delayEffectiveDays">领取多少天后生效</param>
        /// <param name="delayEffectiveTime">领取后多少天的几点几分几秒生效</param>
        /// <param name="effectiveDays">领取后多少天有效</param>
        /// <param name="effectiveTime">领取后多少天的几点几分几秒失效</param>
        /// <param name="dateCycleType">领取后生效的相对周期类别</param>
        /// <returns></returns>
        public static string GetUseSpanDsc(IndateType indateType, DateTime fixedDateBegin, DateTime fixedDateEnd, int delayEffectiveDays, TimeSpan delayEffectiveTime, int effectiveDays, TimeSpan effectiveTime, DateCycleType dateCycleType)
        {
            string useSpanDsc = string.Empty;

            switch (indateType)
            {
                case IndateType.None:
                    return string.Empty;
                case IndateType.Empty:
                    return "该券有效期在发券后生成";
                case IndateType.Fixed:
                    return GetUseSpanDsc_Fixed(fixedDateBegin, fixedDateEnd);
                case IndateType.RelativeDays:
                    return GetUseSpanDsc_RelativeDays(delayEffectiveDays, delayEffectiveTime, effectiveDays, effectiveTime);
                case IndateType.RelativeCycle:
                    return GetUseSpanDsc_RelativeCycle(dateCycleType);
                default:
                    return useSpanDsc;
            }
        }

        #region 2. 固定日期
        /// <summary>
        /// 2. 固定日期
        /// </summary>
        /// <param name="fixedDateBegin">固定日期-开始时间</param>
        /// <param name="fixedDateEnd">固定日期-结束时间</param>
        /// <returns></returns>
        private static string GetUseSpanDsc_Fixed(DateTime fixedDateBegin, DateTime fixedDateEnd)
        {
            TimeSpan startTime = fixedDateBegin.Subtract(DateTime.Parse(fixedDateBegin.ToString("yyyy-MM-dd 00:00:00")));
            TimeSpan endTime = fixedDateEnd.Subtract(DateTime.Parse(fixedDateEnd.ToString("yyyy-MM-dd 00:00:00")));
            string useSpanDsc = string.Format("{0} {1} 至 {2} {3}", fixedDateBegin.ToString("yyyy-MM-dd"), GetUseSpanTimeDsc(startTime, 1), fixedDateEnd.ToString("yyyy-MM-dd"), GetUseSpanTimeDsc(endTime, 2));
            return useSpanDsc;
        }
        #endregion

        #region 3. 相对有效期（天数）
        /// <summary>
        /// 3. 相对有效期（天数）
        /// </summary>
        /// <param name="delayEffectiveDays">领取多少天后生效</param>
        /// <param name="delayEffectiveTime">领取后多少天的几点几分几秒生效</param>
        /// <param name="effectiveDays">领取后多少天有效</param>
        /// <param name="effectiveTime">领取后多少天的几点几分几秒失效</param>
        /// <returns></returns>
        private static string GetUseSpanDsc_RelativeDays(int delayEffectiveDays, TimeSpan delayEffectiveTime, int effectiveDays, TimeSpan effectiveTime)
        {
            //生效天数描述
            string delayDesc = "当天";
            //失效天数描述
            string effectiveDesc = "当天";
            //天数描述模板
            string daysDescForamt = "第{0}天";
            if (delayEffectiveDays > 0) //延后生效天数从 0 开始
            {
                delayDesc = string.Format(daysDescForamt, (delayEffectiveDays + 1));
            }
            if (effectiveDays > 1) //有效天数从 1 开始，为了兼容老数据
            {
                effectiveDesc = string.Format(daysDescForamt, effectiveDays);
            }
            string useSpanDsc = string.Format("领券后{0}{1}生效，生效{2}{3}失效", delayDesc, GetUseSpanTimeDsc(delayEffectiveTime, 1), effectiveDesc, GetUseSpanTimeDsc(effectiveTime, 2));
            return useSpanDsc;
        }
        #endregion

        #region 4. 相对有效期（周期）
        /// <summary>
        /// 4. 相对有效期（周期）
        /// </summary>
        /// <param name="dateCycleType">领取后生效的相对周期类别</param>
        /// <returns></returns>
        private static string GetUseSpanDsc_RelativeCycle(DateCycleType dateCycleType)
        {
            if (dateCycleType == DateCycleType.None) { return string.Empty; }

            string dateCycleTypeDesc = string.Empty;
            switch (dateCycleType)
            {
                case DateCycleType.ThisWeek:
                    dateCycleTypeDesc = "当周";
                    break;
                case DateCycleType.ThisMonth:
                    dateCycleTypeDesc = "当月";
                    break;
                case DateCycleType.ThisYear:
                    dateCycleTypeDesc = "当年";
                    break;
            }

            string useSpanDsc = $"领券后立即生效，{dateCycleTypeDesc}有效";
            return useSpanDsc;
        }
        #endregion

        /// <summary>
        /// 有效期 获取其对应的时分秒描述
        /// </summary>
        /// <param name="time">时分秒</param>
        /// <param name="type">类别（1：起始时间，2：结束时间）</param>
        /// <returns>时分秒的描述</returns>
        private static string GetUseSpanTimeDsc(TimeSpan time, int type)
        {
            string timeDesc = string.Empty;

            if (time == null)
            {
                return timeDesc;
            }

            //起始时间是00:00:00 或 结束时间是23:59:59
            if ((type == 1 && time <= new TimeSpan(0, 0, 59)) || (type == 2 && time >= new TimeSpan(23, 59, 00)))
            {
                return timeDesc;
            }

            return TimeSpanFormat(time);
        }

        #region 生成券列表的有效期描述（用户已领券之后的描述）
        /// <summary>
        /// 生成券列表的有效期描述（用户已领券之后的描述）
        /// 效果：1. 明天 时:分 即将过期、2. 后天 时:分 即将过期、3. 7天内过期、……
        /// </summary>
        /// <param name="enableTime">券启用时间</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns>有效期描述</returns>
        public static string GetUseSpanDesc_List(DateTime enableTime, DateTime overdueTime, State state, UseCouponState useState = UseCouponState.Normal)
        {
            DateTime nowTime = DateTime.Now;

            #region 1. 处于“冻结”状态的券的有效期说明
            //只有处于 未使用 的券才可能会显示 不可用 的描述
            if (useState == UseCouponState.Normal)
            {
                if (state == State.Freezed)
                {
                    return "处于冻结状态暂不可用";
                }
                else if (state == State.Deleted)
                {
                    return "处于删除状态不可用";
                }
            }
            #endregion

            #region 2. 还未到生效时间的，直接展示具体的生效时间
            if (enableTime > nowTime)
            {
                //2.1. 非今年生效的有 年
                string enableTimeFormat = "yyyy.MM.dd HH:mm";
                //2.2. 今年生效的没有 年
                if (enableTime.Year == nowTime.Year)
                {
                    enableTimeFormat = "MM.dd HH:mm";
                }
                return string.Format("将于 {0} 生效", enableTime.ToString(enableTimeFormat));
            }
            #endregion

            //当前距离该券过期的天数
            int dimDays = (int)(overdueTime.Date - nowTime.Date).TotalDays;

            #region 3. 3天以外过期的 或 已经过期的，在列表中不展示过期时间
            if (dimDays >= 3 || dimDays < 0)
            {
                return string.Empty;
            }
            #endregion

            #region 4. 今天、明天、后天

            switch (dimDays)
            {
                case 0:
                    return string.Format("今天 {0} 即将过期", overdueTime.ToString("HH:mm"));
                case 1:
                    return string.Format("明天 {0} 即将过期", overdueTime.ToString("HH:mm"));
                case 2:
                    return string.Format("后天 {0} 即将过期", overdueTime.ToString("HH:mm"));
                default:
                    return string.Empty;
            }
            #endregion
        }

        /// <summary>
        /// 生成券列表的有效期描述（用户已领券之后的描述）【老_兼容小程序】
        /// </summary>
        /// <param name="enableTime">券启用时间</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns></returns>
        public static string GetUseSpanDesc_List_Old(DateTime enableTime, DateTime overdueTime)
        {
            DateTime nowTime = DateTime.Now;

            //有效期展示格式
            string useSpanDescFormat = "{0}至{1}";

            //当前年只需要月日
            string nowYearFormat = "MM-dd HH:mm";
            //其它年需要年月日
            string otherYearFormat = "yyyy-MM-dd HH:mm";

            //启用时间描述
            string enableTimeDesc = string.Empty;
            //过期时间描述
            string overdueTimeDesc = string.Empty;

            #region 启用/过期 时间
            if (enableTime.Year == nowTime.Year)
            {
                enableTimeDesc = enableTime.ToString(nowYearFormat);
            }
            else
            {
                enableTimeDesc = enableTime.ToString(otherYearFormat);
            }
            if (overdueTime.Year == nowTime.Year)
            {
                overdueTimeDesc = overdueTime.ToString(nowYearFormat);
            }
            else
            {
                overdueTimeDesc = overdueTime.ToString(otherYearFormat);
            }
            #endregion

            //拼接有效期描述并返回
            return string.Format(useSpanDescFormat, enableTimeDesc, overdueTimeDesc);
        }

        /// <summary>
        /// 生成券详情的有效期描述（用户已领券之后的描述）
        /// 效果：2019.1.1 12:00:00 -2019.4.1 23:59:59（一般用于详情页）
        /// </summary>
        /// <param name="enableTime">券启用时间</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns>有效期描述</returns>
        public static string GetUseSpanDesc_Info(DateTime enableTime, DateTime overdueTime)
        {
            string enableTimeFormat = "yyyy.MM.dd HH:mm";
            string overdueTimeFormat = enableTimeFormat;
            string useSpanDescFormat = "{0} - {1}";
            return string.Format(useSpanDescFormat, enableTime.ToString(enableTimeFormat), overdueTime.ToString(overdueTimeFormat));
        }
        #endregion

        #region 得到最后修改的时间和修改人的描述
        /// <summary>
        /// 得到最后修改的时间和修改人的描述
        /// </summary>
        /// <param name="createName"></param>
        /// <param name="updateName"></param>
        /// <param name="updateTime"></param>
        /// <returns></returns>
        public static string GetUserModifiedDsc(string createName, string updateName, DateTime updateTime)
        {
            string lastUsername = string.Empty;
            if (!string.IsNullOrEmpty(updateName))
            {
                lastUsername = updateName;
            }
            else
            {
                lastUsername = createName;
            }
            return updateTime.ToString("yyyy-MM-dd HH:mm:ss") + "," + lastUsername;
        }
        #endregion

        #endregion

        #region 验证每日可用时段

        /// <summary>
        /// 验证每日可用时段
        /// </summary>
        /// <param name="DPTList">每日可用时段集合</param>
        /// <param name="errorMsg">返回错误信息</param>
        /// <returns></returns>
        public static bool VerifyPartTime(List<DailyPartTime> DPTList, out string errorMsg)
        {
            errorMsg = string.Empty;
            if (DPTList == null || DPTList.Count == 0)
            {
                return true;
            }

            var isError = true;
            var time = DateTime.Now.TimeOfDay;
            int week = CouponBusiness.GetDayOfWeek();
            StringBuilder sb_ErrorMsg = new StringBuilder();
            foreach (var item1 in DPTList.FindAll(x => x.Week == week))
            {
                if (time > item1.TimeBegin && time < item1.TimeEnd)
                {
                    isError = false;
                }
                sb_ErrorMsg.Append(string.Format(" {0}:{1}:{2} - {3}:{4}:{5} ", (item1.TimeBegin.Hours == 0 ? "00" : item1.TimeBegin.Hours.ToString()), (item1.TimeBegin.Minutes == 0 ? "00" : item1.TimeBegin.Minutes.ToString()), (item1.TimeBegin.Seconds == 0 ? "00" : item1.TimeBegin.Seconds.ToString()), (item1.TimeEnd.Hours == 0 ? "00" : item1.TimeEnd.Hours.ToString()), (item1.TimeEnd.Minutes == 0 ? "00" : item1.TimeEnd.Minutes.ToString()), (item1.TimeEnd.Seconds == 0 ? "00" : item1.TimeEnd.Seconds.ToString())));
            }
            errorMsg = sb_ErrorMsg.ToString();
            return isError;
        }

        #endregion

        #region 将券核销方转换成券模板中对应的操作方
        /// <summary>
        /// 将券核销方转换成券模板中对应的操作方
        /// </summary>
        /// <param name="verifi">核销方</param>
        /// <returns></returns>
        public static OperationMethod GetOperaType(VerificationType verifi)
        {
            OperationMethod operaType = OperationMethod.None;
            if (verifi == VerificationType.MallVerification)
            {
                operaType = OperationMethod.Mall;
            }
            else if (verifi == VerificationType.ShopVerification)
            {
                operaType = OperationMethod.Shop;
            }
            return operaType;
        }
        #endregion

        #region 消息中心券种类转换成卡券实际的券种类枚举
        /// <summary>
        /// 获取选中的推送类型（int集合）
        /// </summary>
        /// <param name="ctypelst"></param>
        /// <returns></returns>
        public static List<int> GetTplst(int ctypelst)
        {
            List<int> tplst = new List<int>();
            foreach (var item in System.Enum.GetValues(typeof(CardVoucherType)))
            {
                int tp = Convert.ToInt32(item);
                if (tp > 0)
                {
                    if (((int)Math.Pow(2, tp - 1) & ctypelst) == Math.Pow(2, tp - 1))
                    {
                        tplst.Add(tp);
                    }

                }

            }
            return tplst;
        }

        /// <summary>
        /// 获取选中的推送类型（枚举集合）
        /// </summary>
        /// <param name="ctypelst"></param>
        /// <returns></returns>
        public static List<CardVoucherType> GetEnumTplst(int ctypelst)
        {
            var list = GetTplst(ctypelst);
            if (list == null || list.Count == 0)
            {
                return null;
            }
            List<CardVoucherType> typeList = new List<CardVoucherType>();
            foreach (var item in list)
            {
                typeList.Add((CardVoucherType)item);
            }
            return typeList;
        }
        #endregion

        #region 根据券发送渠道，来限制发券方相关信息的值
        /// <summary>
        /// 根据券发送渠道，来限制发券方相关信息的值
        /// </summary>
        /// <param name="sendType">发券方</param>
        /// <param name="sendShopID">发券商户ID</param>
        /// <param name="changeChannel">券发放渠道</param>
        /// <returns>item1：</returns>
        public static Tuple<OperationMethod, long> GetSendInfo(OperationMethod sendType, long sendShopID, CouponChangeChannelV2 changeChannel)
        {
            //非“后台发券”、“猫管家发券”、“盒子发券”时，不能传入“发券方”和“发券商户ID”
            if (changeChannel != CouponChangeChannelV2.MPSendCoupon
                && changeChannel != CouponChangeChannelV2.MallManager
                && changeChannel != CouponChangeChannelV2.MallcooShopBox)
            {
                sendType = OperationMethod.None;
                sendShopID = 0;
            }
            Tuple<OperationMethod, long> tup = new Tuple<OperationMethod, long>(sendType, sendShopID);
            return tup;
        }
        #endregion

        #region 如果是第三方条形码或二维码，则去掉以“957”开头的五位前缀
        /// <summary>
        /// 如果是第三方条形码或二维码，则去掉以“957”开头的五位前缀
        /// </summary>
        /// <param name="vCode">原始完整券码</param>
        /// <param name="showType">券码展示类型</param>
        /// <returns></returns>
        public static string GetVCodeByShowType(string vCode, CouponShowType showType)
        {
            if (string.IsNullOrWhiteSpace(vCode))
            {
                return vCode;
            }
            if (showType == CouponShowType.ThirdPartyBarCode || showType == CouponShowType.ThirdPartyQRCode)
            {
                if (vCode.StartsWith("957"))
                {
                    vCode = vCode.Substring(5);
                }
                else
                {
                    vCode = vCode.Substring(2);
                }
            }
            return vCode;
        }
        #endregion

        #region 券码生成对应的 条码 或 二维码 展示
        /// <summary>
        /// 券码生成对应的 条码 或 二维码 展示
        /// </summary>
        /// <param name="vCode">券码</param>
        /// <param name="urlEncodeVCode">用HttpUtility.UrlEncode(vCode)编码过的券码</param>
        /// <param name="showType">券码展示类型</param>
        /// <returns></returns>
        public static string GetCodeUrl(string vCode, string urlEncodeVCode, CouponShowType showType)
        {
            string codeUrl = string.Empty;
            //有可能卡券刚生成，但VCode还没有值
            if (string.IsNullOrWhiteSpace(vCode))
            {
                return codeUrl;
            }
            string barCodeUrl = string.Format("service/CreateBarCode?code={0}&w={1}&h={2}", vCode, 460, 152);
            if (vCode.Length > 29)
            {
                barCodeUrl = string.Format("service/CreateBarCode?code={0}&w={1}&h={2}", vCode, 540, 178);
            }
            string qrCodeUrl = string.Format("service/CreateQrCode?code={0}&w={1}&h={2}", urlEncodeVCode, 288, 288);
            codeUrl = (showType == CouponShowType.QRCode || showType == CouponShowType.ThirdPartyQRCode) ? qrCodeUrl : barCodeUrl;

            return codeUrl;
        }
        #endregion

        #region BI发券类型枚举转换
        /// <summary>
        /// 获取传输给BI接口的Source
        /// </summary>
        /// <param name="type">发券类型枚举</param>
        /// <returns></returns>
        public static int GetBISource(MpPutInCouponType type)
        {
            int source = 1;
            switch (type)
            {
                case MpPutInCouponType.BI:
                    source = 1;
                    break;
                case MpPutInCouponType.Marketing:
                    source = 2;
                    break;
            }
            return source;
        }
        #endregion

        #region 券码格式校验
        /// <summary>
        /// 券码格式校验
        /// </summary>
        /// <param name="vcode">券码</param>
        /// <returns></returns>
        public static bool VCodeFormatCheck(string vcode)
        {
            //if (Regex.IsMatch(vcode, "^[0-9a-zA-Z]{1,30}$"))
            //支持特殊字符：`~!@#$%^&*()_+-={}[]?|,.:/;
            if (Regex.IsMatch(vcode, @"^[0-9a-zA-Z`~!@#$%^&*()_+\-={}[\]?|,.:;/]{1,50}$"))
            {
                return true;
            }
            return false;
        }
        #endregion

        #region 券码的展示
        /// <summary>
        /// 对券码进行样式转换
        /// </summary>
        /// <param name="oldVCode"></param>
        /// <returns></returns>
        public static string GetPresentationVCode(string oldVCode)
        {
            if (string.IsNullOrEmpty(oldVCode)) return oldVCode;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < oldVCode.Length; i++)
            {
                if (i % 4 == 0 && i > 0)
                {
                    sb.Append(" ");
                }
                sb.Append(oldVCode[i]);
            }
            return sb.ToString();
        }
        #endregion

        #region 券有效期 天数描述
        /// <summary>
        /// 券有效期 天数描述
        /// </summary>
        /// <param name="day"></param>
        /// <param name="addDays">需要往上增加的天数</param>
        /// <returns></returns>
        public static string GetDayDesc(int day, int addDays = 0)
        {
            string dayDesc = string.Empty;
            if (day == 0)
            {
                dayDesc = "当天";
            }
            else
            {
                dayDesc = string.Format("第{0}天", (day + addDays));
            }
            return dayDesc;
        }
        #endregion

        #region 获取星期描述
        /// <summary>
        /// 获取星期描述
        /// </summary>
        /// <param name="week">星期数字</param>
        /// <returns></returns>
        public static string GetWeekDesc(int week)
        {
            string weekDesc = string.Empty;
            switch (week)
            {
                case 1:
                    weekDesc = "周一";
                    break;
                case 2:
                    weekDesc = "周二";
                    break;
                case 3:
                    weekDesc = "周三";
                    break;
                case 4:
                    weekDesc = "周四";
                    break;
                case 5:
                    weekDesc = "周五";
                    break;
                case 6:
                    weekDesc = "周六";
                    break;
                case 7:
                    weekDesc = "周日";
                    break;
            }

            return weekDesc;
        }
        #endregion

        #region 获取券模板可用业务描述
        /// <summary>
        /// 获取券模板可用业务描述
        /// </summary>
        /// <param name="isAllApplyBusiness">是否所有业务可用</param>
        /// <param name="applyChannelList">可用的业务集合</param>
        /// <returns></returns>
        public static string GetApplyChannelDesc(bool isAllApplyBusiness, List<CouponChangeChannelV2> applyChannelList)
        {
            if (isAllApplyBusiness)
            {
                return "全部业务";
            }
            else
            {
                if (applyChannelList == null)
                {
                    applyChannelList = new List<CouponChangeChannelV2>();
                }
                StringBuilder applyChannelDescBuilder = new StringBuilder();
                foreach (var applyChannel in applyChannelList)
                {
                    applyChannelDescBuilder.Append(applyChannel.Description() + "、");
                }
                return applyChannelDescBuilder.ToString().TrimEnd('、');
            }
        }
        #endregion

        #region 获取券模板适用商场描述
        /// <summary>
        /// 获取券模板适用商场描述
        /// </summary>
        /// <param name="mallName">券对应的当前商场名称</param>
        /// <param name="joinMallList">券适用商场集合</param>
        /// <returns></returns>
        public static string GetJoinMallDesc(string mallName, List<JoinMall> joinMallList)
        {
            if (joinMallList == null || joinMallList.Count == 0) { return mallName; }

            StringBuilder joinMallDescBuilder = new StringBuilder();
            foreach (var joinMall in joinMallList)
            {
                joinMallDescBuilder.Append(joinMall.Name + "、");
            }
            return joinMallDescBuilder.ToString().TrimEnd('、');
        }
        #endregion

        #region 获取券过期状态
        /// <summary>
        /// 获取券过期状态
        /// </summary>
        /// <param name="useState">券当前状态</param>
        /// <param name="overdueTime">券过期时间</param>
        /// <returns></returns>
        public static UseCouponState GetExpireState(UseCouponState useState, DateTime overdueTime)
        {
            //注：只有未使用且到了过期时间的券，状态才需要变更为已过期

            if (useState != UseCouponState.Normal)
            {
                return useState;
            }

            if (overdueTime == null || overdueTime == DateTime.MinValue)
            {
                return useState;
            }

            if (overdueTime <= DateTime.Now)
            {
                useState = UseCouponState.Expire;
            }

            return useState;
        }
        #endregion

        #region 根据相关ID获取当前进入层级
        /// <summary>
        /// 根据相关ID获取当前进入层级
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public static LevelType GetLevelByID(long? groupID, long? mallID, long? shopID)
        {
            if (shopID.HasValue && shopID.Value > 0)
            {
                return LevelType.Shop;
            }
            else if (groupID.HasValue && groupID.Value > 0)
            {
                return LevelType.Group;
            }

            return LevelType.Mall;
        }
        #endregion

        #region 生成导出定时时间
        /// <summary>
        /// 生成导出定时时间
        /// </summary>
        /// <returns></returns>
        public static DateTime GetExportTiming()
        {
            //可导出的时间范围
            TimeSpan startTime = new TimeSpan(1, 0, 0);
            TimeSpan endTime = new TimeSpan(6, 0, 0);

            //当前时间
            TimeSpan nowTime = DateTime.Now.TimeOfDay;

            //1. 如果当前已经在可导出时间范围内，则可以即时导出
            if (nowTime >= startTime && nowTime <= endTime)
            {
                return DateTime.Now;
            }

            //2. 否则就需要到第二天的可导出时间范围内随机一个时间来定时导出
            Random random = new Random();
            TimeSpan exportTimingTime = new TimeSpan(random.Next(1, 6), random.Next(1, 60), 0);

            return DateTime.Now.Date.AddDays(1).Add(exportTimingTime);
        }
        #endregion

        #region 生成定时导出描述
        /// <summary>
        /// 生成定时导出描述
        /// </summary>
        /// <param name="exportTiming">导出定时时间</param>
        /// <returns></returns>
        public static string GetExportTimingDesc(DateTime? exportTiming)
        {
            if (!exportTiming.HasValue || exportTiming <= DateTime.Now)
            {
                return string.Empty;
            }

            return $"因您导出的数据量过大，券系统预计在{exportTiming.Value:yyyy年MM月dd日}7点完成导出，请耐心等待";
        }
        #endregion

        #region 后台展示券码格式化
        /// <summary>
        /// 格式化后台展示的券码（券明细列表）
        /// </summary>
        /// <param name="vcode"></param>
        /// <param name="useState"></param>
        /// <param name="vcodeShow"></param>
        /// <returns></returns>
        public static string FormatMPVCode(string vcode, UseCouponState useState, bool vcodeShow)
        {
            if (string.IsNullOrEmpty(vcode)) { return ""; }

            if (useState == UseCouponState.Used || !vcodeShow)
            {
                return FormatVCode(vcode, ' ');
            }

            return vcode.Substring(0, 1) + "*******" + vcode.Substring(vcode.Length - 1, 1);
        }

        private static string FormatVCode(string oldVCode, char o)
        {
            if (string.IsNullOrEmpty(oldVCode)) return oldVCode;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < oldVCode.Length; i++)
            {
                if (i % 4 == 0 && i > 0)
                {
                    sb.Append(o);
                }
                sb.Append(oldVCode[i]);
            }
            return sb.ToString();
        }
        #endregion


        #region 根据券模板编号获取其对应的层级类型（集团券还是商场券还是商户券的编号）
        /// <summary>
        /// 根据券模板编号获取其对应的层级类型（集团券还是商场券还是商户券的编号）
        /// </summary>
        /// <param name="ruleNo">券模板编号</param>
        /// <returns></returns>
        public static LevelType GetLevelTypeForRuleNo(string ruleNo)
        {
            if (string.IsNullOrWhiteSpace(ruleNo))
            {
                return LevelType.None;
            }

            if (ruleNo.StartsWith(RULE_NO_PREFIX_GROUP))
            {
                return LevelType.Group;
            }
            else if (ruleNo.StartsWith(RULE_NO_PREFIX_SHOP))
            {
                return LevelType.Shop;
            }
            else if (ruleNo.StartsWith(RULE_NO_PREFIX_MALL))
            {
                return LevelType.Mall;
            }

            return LevelType.None;
        }
        #endregion

        /// <summary>
        /// 获取券附属模板信息表实体（不保存到数据库）
        /// </summary>
        /// <param name="cvr">猫酷券模板表</param>
        /// <param name="ccRule">券中心模板表</param>
        /// <param name="couponID">券ID</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public static CouponAffiliate GetCAEntityForSend(CardVoucherRule cvr, CouponRule ccRule, long couponID
            , DateTime nowTime)
        {
            CouponAffiliate couponAffiliate = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, CouponAffiliate>(cvr);
            couponAffiliate.ID = null;
            couponAffiliate.CouponID = couponAffiliate.PlatformCouponID = couponID;
            couponAffiliate.PlatformType = PLATFORMTYPE_VALUE;
            couponAffiliate.PlatformRuleID = cvr.ID;
            couponAffiliate.PlatformRuleNo = cvr.RuleNo;
            couponAffiliate.CouponCenterRuleID = ccRule.ID;
            couponAffiliate.CouponCenterRuleNo = ccRule.RuleNo;
            couponAffiliate.CreateTime = nowTime;
            couponAffiliate.UpdateTime = nowTime;

            return couponAffiliate;
        }

        #region 生成券附属实体V2
        /// <summary>
        /// 生成券附属实体V2（不包含couponID）
        /// </summary>
        /// <param name="cvr">卡券模板信息实体</param>
        /// <param name="ccRule">券中心模板表</param>
        /// <returns></returns>
        public static CouponAffiliateV2 GetCA2EntityForSend(CardVoucherRule cvr, CouponRule ccRule)
        {
            CouponAffiliateV2 couponAffiliate = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, CouponAffiliateV2>(cvr);
            couponAffiliate.PlatformType = PLATFORMTYPE_VALUE;
            couponAffiliate.PlatformRuleID = cvr.ID;
            couponAffiliate.PlatformRuleNo = cvr.RuleNo;
            couponAffiliate.CouponCenterRuleID = ccRule.ID;
            couponAffiliate.CouponCenterRuleNo = ccRule.RuleNo;
            couponAffiliate.CreateTime = DateTime.Now;
            couponAffiliate.UpdateTime = DateTime.Now;

            return couponAffiliate;
        }

        /// <summary>
        /// 将 CouponAffiliate 转为 CouponAffiliateV2（带 UniqueID）（在ts-coupon2.service中有相同逻辑）
        /// </summary>
        public static CouponAffiliateV2 ConvertV1ToV2(CouponAffiliate src, string uniqueId)
        {
            CouponAffiliateV2 affiliateV2 = Mc.Util.ModelConverter.ConvertObject<CouponAffiliate, CouponAffiliateV2>(src);
            affiliateV2.UniqueID = uniqueId;

            return affiliateV2;
        }

        /// <summary>
        /// 生成唯一标识（在ts-coupon2.service中有相同逻辑）
        /// </summary>
        public static string BuildUniqueId(CouponAffiliate entity)
        {
            //会造成数据不一致的字段都要设置成默认值，否则每一条数据都会不一样
            CouponAffiliate uniqueEntity = Mc.Util.ModelConverter.ConvertObject<CouponAffiliate, CouponAffiliate>(entity);

            DateTime defaultTime = DateTime.Parse("2026-01-12 12:12:12");
            uniqueEntity.ID = "1";
            uniqueEntity.CouponID = 0;
            uniqueEntity.PlatformCouponID = 0;
            uniqueEntity.CreateTime = defaultTime;
            uniqueEntity.UpdateID = 0;
            uniqueEntity.UpdateName = "V2Flush";
            uniqueEntity.UpdateTime = defaultTime;

            string affiliateJson = Newtonsoft.Json.JsonConvert.SerializeObject(uniqueEntity);

            return ComputeMD5(affiliateJson);
        }

        /// <summary>
        /// 计算字符串的MD5哈希值（小写十六进制）
        /// </summary>
        public static string ComputeMD5(string input)
        {
            using (var md5 = MD5.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = md5.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
        #endregion
    }
}
