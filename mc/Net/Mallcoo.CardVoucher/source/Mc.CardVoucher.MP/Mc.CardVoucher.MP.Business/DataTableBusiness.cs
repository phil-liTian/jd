using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Business
{
    /// <summary>
    /// 表格通用逻辑
    /// </summary>
    public class DataTableBusiness
    {
        #region 生成奖券详细记录表DataTable

        /// <summary>
        /// 生成奖券详细记录表DataTable
        /// </summary>
        /// <param name="isGroup">是否为集团层</param>
        /// <param name="haveSensitiveDataExport">是否拥有敏感数据导出权限</param>
        /// <param name="infoList">券信息集合</param>
        /// <param name="putInList">券附属信息集合</param>
        /// <param name="ruleList">投放渠道集合</param>
        /// <param name="vrList">券对应核销版本集合</param>
        /// <returns></returns>
        public static DataTable CouponToDataTable(bool isGroup, bool haveSensitiveDataExport, CMSUserSModel cmsUser, List<CardVoucherInfo> infoList, List<CouponAffiliateV2> ruleList
            , List<PutInChannel> putInList, List<UseChannel> useChannelList, List<VerificationRule> vrList)
        {
            infoList = infoList.OrderByDescending(x => x.CreateTime).ToList();
            DataTable table = new DataTable();

            //将券附属规则信息转换为 字典（注：因为目前CouponAffiliate没有唯一索引，所以可能会重复）
            var affiliateDic = ruleList.GroupBy(x => x.ID).ToDictionary(x => x.Key);

            //将券对应核销版本集合转换为字典
            var vrDic = vrList.ToDictionary(x => x.ID);

            table.Columns.Add("券渠道", typeof(string));
            if (!isGroup)
            {
                table.Columns.Add("券属性", typeof(string));
            }
            table.Columns.Add("券类型", typeof(string));
            table.Columns.Add("集团券模板编号", typeof(string));
            table.Columns.Add("商场券模板编号", typeof(string));
            if (!isGroup)
            {
                table.Columns.Add("商户券模板编号", typeof(string));
            }
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("单券成本(元)", typeof(string));
            table.Columns.Add("单张补贴(元)", typeof(string));
            table.Columns.Add("券码", typeof(string));
            table.Columns.Add("券有效期", typeof(string));
            table.Columns.Add("可用时段", typeof(string));
            table.Columns.Add("券适用业务", typeof(string));

            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("UID", typeof(long));

            table.Columns.Add("适用商场", typeof(string));
            table.Columns.Add("核销方", typeof(string));
            table.Columns.Add("券状态", typeof(string));

            table.Columns.Add("券投放主体类型", typeof(string));
            if (isGroup)
            {
                table.Columns.Add("发券商场", typeof(string));
            }
            table.Columns.Add("发券业务", typeof(string));
            table.Columns.Add("发券业务名称", typeof(string));
            table.Columns.Add("发券时间", typeof(string));

            table.Columns.Add("使用状态", typeof(string));
            table.Columns.Add("核销业务", typeof(string));
            table.Columns.Add("核销订单金额(元)", typeof(double));
            table.Columns.Add("核销订单号", typeof(string));
            table.Columns.Add("核销时间", typeof(string));
            table.Columns.Add("核销商场", typeof(string));
            table.Columns.Add("核销对象", typeof(string));
            table.Columns.Add("核销人账号", typeof(string));

            table.Columns.Add("一级渠道ID", typeof(string));
            table.Columns.Add("二级渠道ID", typeof(string));
            table.Columns.Add("三级渠道ID", typeof(string));
            table.Columns.Add("四级渠道ID", typeof(string));

            foreach (var item in infoList)
            {
                PutInChannel putInItem = putInList.FirstOrDefault(x => x.ID == item.PutInChannelID);
                UseChannel useChannelItem = useChannelList.FirstOrDefault(x => x.ChannelEnumValue == item.VerificationSource);

                DataRow row = table.NewRow();
                row["券渠道"] = ((Mc.CouponCenter.Enum.PlatformType)item.PlatformType).Description();
                if (!isGroup)
                {
                    row["券属性"] = item.LevelType.Description();
                }
                row["券类型"] = item.Type.Description();
                row["券名称"] = item.Name;
                row["券码"] = item.VCode;
                row["券有效期"] = string.Format("{0}至{1}", item.EnableTime.ToString("yyyy-MM-dd HH:mm:ss"), item.OverdueTime.ToString("yyyy-MM-dd HH:mm:ss"));

                #region 券附属模板表操作
                if (affiliateDic.ContainsKey(item.CAV2ID))
                {
                    CouponAffiliateV2 ruleItem = affiliateDic[item.CAV2ID].First();

                    #region 商场券模板编号在纯集团券中不展示
                    if (item.LevelType == LevelType.Group && item.CreateLevelType == CreateLevelType.OneSelf)
                    {
                        ruleItem.CouponCenterRuleNo = "";
                    }
                    #endregion

                    row["集团券模板编号"] = ruleItem.GroupRuleNo;

                    if (item.LevelType == LevelType.Shop && item.CreateLevelType == CreateLevelType.OneSelf)
                    {
                        row["商场券模板编号"] = "";
                        row["商户券模板编号"] = ruleItem.CouponCenterRuleNo;
                    }
                    else
                    {
                        row["商场券模板编号"] = ruleItem.CouponCenterRuleNo;
                    }
                    row["单券成本(元)"] = ruleItem.SingleCosts;
                    row["单张补贴(元)"] = ruleItem.Subsidy;

                    #region 可用时段
                    if (!CouponBusiness.IsPartTimeUse(ruleItem.PartTimeList, ruleItem.DPTList))
                    {
                        row["可用时段"] = "任意时段可用";
                    }
                    else
                    {
                        row["可用时段"] = CouponBusiness.GetPartTime(ruleItem.PartTimeList, ruleItem.DPTList);
                    }
                    #endregion

                    //券适用业务
                    row["券适用业务"] = CouponBusiness.GetApplyChannelDesc(ruleItem.IsAllApplyBusiness, ruleItem.ApplyChannelList);
                }
                #endregion

                row["手机号"] = PrivacyDataBusiness.ReplaceMobile(cmsUser, item.Mobile, haveSensitiveDataExport, DataPermissionType.Export);
                row["会员卡号"] = item.CardNo;
                row["UID"] = item.UserID;

                #region 获取适用商场
                List<JoinMall> joinMallList = null;
                if (item.VerifiRuleVersionID > 0 && vrDic.ContainsKey(item.VerifiRuleVersionID))
                {
                    joinMallList = vrDic[item.VerifiRuleVersionID].JoinMallList;
                }
                #endregion

                row["适用商场"] = CouponBusiness.GetJoinMallDesc(item.MallName, joinMallList);
                row["核销方"] = item.Verification.Description();
                row["券状态"] = item.State.Description();

                row["券投放主体类型"] = item.PutInLevelType.Description();
                if (isGroup)
                {
                    row["发券商场"] = item.MallName;
                }
                row["发券业务"] = putInItem?.Name;
                row["发券业务名称"] = item.ThirdPartyName;
                row["发券时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");

                row["使用状态"] = item.UseState.Description();
                row["核销业务"] = useChannelItem?.Name;
                row["核销订单金额(元)"] = item.OrderAmount ?? 0;
                row["核销订单号"] = item.OrderNo;
                row["核销时间"] = item.OperatorTime > new DateTime(1980, 1, 1) ? item.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["核销商场"] = item.OperatorMallName;
                row["核销对象"] = item.Verification == VerificationType.ShopVerification ? item.OperatorShopName : item.OperatorMallName;
                row["核销人账号"] = item.OperatorName;

                row["一级渠道ID"] = item.ThirdPartyID;
                row["二级渠道ID"] = item.ThirdPartyItemID;
                row["三级渠道ID"] = item.BussinessID;
                row["四级渠道ID"] = item.TraceID;

                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

        /// <summary>
        /// 猫管家 导出
        /// </summary>
        /// <param name="haveSensitiveDataExport"></param>
        /// <param name="infoList"></param>
        /// <returns></returns>
        public static DataTable CouponToDataTableForMc(List<CardVoucherInfo> infoList)
        {
            DataTable table = new DataTable();
            table.Columns.Add("券渠道", typeof(string));
            table.Columns.Add("券类型", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("券码", typeof(string));
            table.Columns.Add("发券业务名称", typeof(string));
            table.Columns.Add("发券时间", typeof(string));
            table.Columns.Add("使用状态", typeof(string));
            table.Columns.Add("核销时间", typeof(string));
            table.Columns.Add("核销对象", typeof(string));
            table.Columns.Add("核销人账号", typeof(string));
            foreach (var item in infoList)
            {
                DataRow row = table.NewRow();
                row["券渠道"] = ((Mc.CouponCenter.Enum.PlatformType)item.PlatformType).Description();
                row["券类型"] = item.Type.Description();
                row["券名称"] = item.Name;
                row["券码"] = item.VCode;
                row["发券业务名称"] = item.ThirdPartyName;
                row["发券时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["使用状态"] = item.UseState.Description();
                row["核销时间"] = item.OperatorTime > DateTime.MinValue ? item.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["核销对象"] = item.Verification == VerificationType.ShopVerification ? item.OperatorShopName : item.OperatorMallName;
                row["核销人账号"] = item.OperatorName;
                table.Rows.Add(row);
            }

            return table;
        }


        /// <summary>
        /// 券适用商户 导出
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        public static DataTable JoinShopToDataTableForMc(CardVoucherRule rule)
        {
            DataTable table = new DataTable();
            table.Columns.Add("所属商场ID", typeof(long));
            table.Columns.Add("所属商场名", typeof(string));
            table.Columns.Add("商户ID", typeof(long));
            table.Columns.Add("商户名", typeof(string));
            foreach (var item in rule.JoinShopList)
            {
                JoinMall joinMall = rule.JoinMallList.FirstOrDefault(x => x.ID == item.MallID);

                DataRow row = table.NewRow();
                row["所属商场ID"] = item.MallID;
                if (joinMall != null)
                {
                    row["所属商场名"] = joinMall.Name;
                }
                row["商户ID"] = item.ID;
                row["商户名"] = item.Name;
                table.Rows.Add(row);
            }

            return table;
        }
    }
}
