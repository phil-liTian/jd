using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Common
{
    /// <summary>
    /// 券模板数据处理
    /// </summary>
    public static class RuleHandle
    {
        #region 将券模板数据转换为友好可展示的数据
        /// <summary>
        /// 将券模板数据转换为友好可展示的数据
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        public static RuleEditVerifyModel RuleInfoToShow(CardVoucherRule cvr)
        {
            cvr = FieldHandle.EntranceVoucherConvert(cvr);

            RuleEditVerifyModel reVerifyModel = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, RuleEditVerifyModel>(cvr);
            reVerifyModel.TypeDesc = cvr.Type.Description();

            #region 有效期描述
            switch (cvr.IndateType)
            {
                case IndateType.Fixed:
                    reVerifyModel.IndateDesc = string.Format("固定时间{0}的{1}生效，{2}的{3}失效", cvr.FixedDateBegin.ToString("yyyy-MM-dd"), cvr.FixedDateBegin.ToString("HH:mm:ss")
                        , cvr.FixedDateEnd.ToString("yyyy-MM-dd"), cvr.FixedDateEnd.ToString("HH:mm:ss"));
                    break;
                case IndateType.RelativeDays:
                    reVerifyModel.IndateDesc = string.Format("发放后{0}的{1}生效，生效后{2}的{3}失效", CouponBusiness.GetDayDesc(cvr.DelayEffectiveDays, 1)
                        , cvr.DelayEffectiveTime, CouponBusiness.GetDayDesc(cvr.EffectiveDays), cvr.EffectiveTime);
                    break;
                case IndateType.RelativeCycle:
                    reVerifyModel.IndateDesc = string.Format("发放后立即生效，生效后{0}有效", cvr.DateCycleType.Description());
                    break;
            }
            #endregion

            #region 库存总数描述
            reVerifyModel.StoreCountDesc = string.Format("{0}份", cvr.StoreCount);
            if (cvr.IsThirdVCode)
            {
                reVerifyModel.StoreCountDesc = "使用自定义券码（库存初始为0，建券后，请通过增加库存导入券码）";
                reVerifyModel.IsThirdVCodeDesc = "使用自定义券码";
            }
            #endregion

            #region 核销方描述
            reVerifyModel.VerificationDesc = cvr.Verification.Description();
            if (cvr.Verification == VerificationType.ShopVerification)
            {
                reVerifyModel.VerificationDesc += string.Format("    {0}家商户", cvr.JoinShopList.Count);
            }
            #endregion

            reVerifyModel.IsPwdForVerifyDesc = cvr.IsPwdForVerify ? "是" : "否";

            #region 停车券优惠描述
            if (cvr.InsteadMoney > 0)
            {
                reVerifyModel.InsteadDesc = string.Format("抵消停车费{0}元", cvr.InsteadMoney);
            }
            else if (cvr.InsteadTime > 0)
            {
                reVerifyModel.InsteadDesc = string.Format("抵消停车时长{0}分钟", cvr.InsteadTime);
            }
            #endregion

            reVerifyModel.ShowTypeDesc = cvr.ShowType.Description();

            #region 星期、可用时段描述
            //星期描述
            if (cvr.PartTimeList != null && cvr.PartTimeList.Count > 0)
            {
                foreach (var week in cvr.PartTimeList)
                {
                    reVerifyModel.WeekDesc += CouponBusiness.GetWeekDesc(week) + "、";
                }
            }
            if (!string.IsNullOrEmpty(reVerifyModel.WeekDesc)) { reVerifyModel.WeekDesc = reVerifyModel.WeekDesc.TrimEnd('、'); }
            //可用时段描述
            if (cvr.DPTList != null && cvr.DPTList.Count > 0)
            {
                reVerifyModel.DPTDescList = new HashSet<string>();
                foreach (var dpt in cvr.DPTList)
                {
                    reVerifyModel.DPTDescList.Add(string.Format("{0}-{1}", dpt.TimeBegin, dpt.TimeEnd));
                }
            }
            #endregion

            //券适用业务描述
            reVerifyModel.ApplyChannelDesc = CouponBusiness.GetApplyChannelDesc(cvr.IsAllApplyBusiness, cvr.ApplyChannelList);

            #region 适用商场描述
            if (cvr.JoinMallList != null && cvr.JoinMallList.Count > 0)
            {
                reVerifyModel.JoinMallDesc = string.Join("、", cvr.JoinMallList.Select(x => x.Name));
            }
            #endregion

            //券优惠金额补差
            reVerifyModel.IsCompensationDesc = cvr.IsCompensation ? "开启" : "关闭";

            #region 券转赠配置
            reVerifyModel.IsDonationDesc = cvr.IsDonation ? "开启" : "关闭";
            reVerifyModel.DonationCountDesc = cvr.IsDonation ? string.Format("可转赠{0}次", cvr.DonationCount) : "";
            #endregion

            #region 补贴比例配置
            if (cvr.IsCompensation && cvr.IsCompenScale)
            {
                reVerifyModel.CompenScaleDesc = "按商户独立配置项目补贴比例";
            }
            #endregion

            #region 券使用范围设置说明
            if (cvr.IsUseDist)
            {
                reVerifyModel.UseDistDesc = $"开启，当用户距离项目{cvr.DistKM}公里内时，才可在券详情中展示券码";
            }
            #endregion

            #region 券消息提醒设置说明
            reVerifyModel.MsgDesc = "关闭";
            if (cvr.IsExpireMsg)
            {
                reVerifyModel.MsgDesc = $"开启，券过期提醒";
            }
            #endregion

            #region 跳转按钮
            reVerifyModel.JumpButtonDesc = "不展示";
            if (cvr.JumpButton != null && cvr.JumpButton.Show)
            {
                reVerifyModel.JumpButtonDesc = cvr.JumpButton.Name;
            }
            #endregion

            return reVerifyModel;
        }
        #endregion

        #region 券模板 新增/编辑 XSS验证
        /// <summary>
        /// 券模板 新增/编辑 XSS验证
        /// </summary>
        /// <param name="cvr">券模板实体</param>
        /// <returns></returns>
        public static bool XSSValidate(CardVoucherRule cvr)
        {
            if (cvr == null)
            {
                return true;
            }

            PropertyInfo[] propertys = cvr.GetType().GetProperties();
            foreach (var item in propertys)
            {
                if (item.Name == nameof(cvr.UseDesc))
                {
                    cvr.UseDesc = FieldHandle.XSSReplace(cvr.UseDesc);
                    continue;
                }
                if (item.Name == nameof(cvr.YouHuiInfo))
                {
                    cvr.YouHuiInfo = FieldHandle.XSSReplace(cvr.YouHuiInfo);
                    continue;
                }
                if (item.Name == nameof(cvr.ExchangeInfo))
                {
                    cvr.ExchangeInfo = FieldHandle.XSSReplace(cvr.ExchangeInfo);
                    continue;
                }

                var a = item.GetValue(cvr, null);
                if (a is System.String)
                {
                    if (!Mc.Web.Util.XSSHelper.XSSValidate(a.ToString()))
                    {
                        item.SetValue(cvr, Mc.Web.Util.XSSHelper.XSSFilter(a.ToString()));
                    }
                }
            }

            return true;
        }
        #endregion

        #region 获取券规则是否投放
        /// <summary>
        /// 获取券规则是否投放
        /// </summary>
        /// <param name="rule">券规则实体</param>
        /// <returns></returns>
        public static bool IsPutIn(CardVoucherRule rule)
        {
            return rule.StoreCount != rule.StoreOverCount;
        }
        #endregion

        #region 获取投放控件查询条件的券类别
        /// <summary>
        /// 获取投放控件查询条件的券类别
        /// </summary>
        /// <param name="cvrType"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string SelViewGetType(CardVoucherType cvrType, string type)
        {
            if (cvrType > 0)
            {
                return ((int)cvrType).ToString();
            }
            else
            {
                List<int> typeList = new List<int>();
                if (!string.IsNullOrWhiteSpace(type))
                {
                    string[] strs = type.Split(',');
                    foreach (string item in strs)
                    {
                        if (Convert.ToInt32(item) > 0)
                        {
                            typeList.Add(Convert.ToInt32(item));
                        }
                    }
                }
                else
                {
                    typeList.Add((int)CardVoucherType.Vouchers);
                    typeList.Add((int)CardVoucherType.DiscountCoupon);
                    typeList.Add((int)CardVoucherType.ExchangeVoucher);
                    typeList.Add((int)CardVoucherType.Coupon);
                    typeList.Add((int)CardVoucherType.ParkingTicket);
                }
                return string.Join(",", typeList);
            }
        }
        #endregion
    }
}
