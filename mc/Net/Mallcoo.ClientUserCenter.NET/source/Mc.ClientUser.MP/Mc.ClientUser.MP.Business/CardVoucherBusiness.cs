
using Mc.CouponCenter.Enum;
using Mc.ClientUser.ViewModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business
{
    /// <summary>
    /// 卡券Business
    /// </summary>
    public class CardVoucherBusiness
    {
        /// <summary>
        /// 查询卡券详情
        /// </summary>
        /// <param name="rewardPlanVM"></param>
        public static async Task GetCardVoucherDetail(List<VoucherBonusViewModel> rewardPlanVM)
        {
            //List<CouponRuleInfoModel> crmList = new List<CardVoucher.ContractModel.CouponRuleInfoModel>();
            //if (rewardPlanVM != null && rewardPlanVM.Count() > 0)
            //{
            //    rewardPlanVM.ForEach(t =>
            //    {
            //        crmList.Add(new CardVoucher.ContractModel.CouponRuleInfoModel()
            //        {
            //            ID = t.CardVoucherID,
            //            PutInID = t.RefID
            //        });
            //    });
            //}
            GetCouponRuleListParam param = new GetCouponRuleListParam();
            param.GetCouponRuleInList = new List<GetCouponRuleList_In>();
            if (rewardPlanVM != null && rewardPlanVM.Count() > 0)
            {
                rewardPlanVM.ForEach(t =>
                {
                    param.GetCouponRuleInList.Add(new GetCouponRuleList_In()
                    {
                        CVRID = t.CardVoucherID,
                        PutInID = t.RefID
                    });
                });
            }

            var cruleList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(param);
            //var cruleList = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList(crmList);
            if (cruleList.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (cruleList.Data != null && cruleList.Data.GetCouponRuleOutList.Count() > 0)
                {
                    cruleList.Data.GetCouponRuleOutList.ForEach((t) =>
                    {

                        var rpvm = rewardPlanVM.FirstOrDefault(s => s.CardVoucherID == t.ID && s.RefID == t.PutInID);
                        if (rpvm != null)
                        {
                            rpvm.CardVoucherTypeName = t.Type.Description();
                            rpvm.CardVoucherNo = t.RuleNo;
                            rpvm.RewardTitle = t.Name;
                            rpvm.CardVoucherImg = string.IsNullOrEmpty(t.CoverImage) ? "" : t.CoverImage.Substring(21);
                            rpvm.Inventory = t.StoreCount;
                            rpvm.Available = t.StoreOverGount;
                            rpvm.UseNumber = t.PutInStoreCount;
                            rpvm.BalanceUseNumber = t.PutInStoreOverGount;
                            rpvm.Provide = t.Verification.Description().Substring(0, 2);
                            rpvm.IsSupportPassword = t.IsPwdForVerify ? "是" : "否";
                            //rpvm.CardVoucherStatus = t.WXCheckState.Description();
                            rpvm.ProvideShopList = t.JoinShopList != null && t.JoinShopList.Count > 0 ? t.JoinShopList.Select(s => s.Name).ToList() : new List<string>();
                            rpvm.PerLimit = t.EPMaxGet;
                            rpvm.PerDayLimite = t.EDMaxGet;
                            rpvm.BalancePerDayLimite = t.EDMaxGetOverplus;

                        }
                    });
                }
            }
        }
        /// <summary>
        /// 券投放
        /// </summary>
        /// <param name="putinCouponList"></param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> CouponPutIn(long id, string name, List<VoucherBonusViewModel> rewardPlanVMList, long mallID, int putInChannelID, long updaterID, string updater)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            if (rewardPlanVMList != null && rewardPlanVMList.Count() > 0)
            {
                //List<PutInCoupon> putinCouponList = new List<PutInCoupon>();
                Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam putinCouponList = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                putinCouponList.MallID = mallID;
                putinCouponList.UserID = updaterID;
                putinCouponList.UserName = updater;
                putinCouponList.AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                rewardPlanVMList.ForEach((t) =>
                {
                    putinCouponList.AddPutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                    {
                        CardVoucherRuleID = t.CardVoucherID,
                        // MallID = mallID,
                        PutInChannelID = putInChannelID,
                        StoreCount = (int)t.UseNumber,
                        ThirdPartyID = id,
                        ThirdPartyName = name,
                        ThirdPartyItemID = t.ID,
                        Type = (CardVoucherType)t.CardVoucherTypeID,
                        EPMaxGet = 0,//(int)t.PerLimit,
                        EDMaxGet = 0,//(int)t.PerDayLimite,
                        IsEDMaxGetInfinite = true,
                        IsEPMaxGetInfinite = true,
                        // UpdateID = updaterID,
                        // UpdateName = updater
                    });
                });

                //var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.InitPutIn(putinCouponList);
                var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putinCouponList);
                if (res.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    rewardPlanVMList.ForEach((t) =>
                    {
                        var key = string.Format("{0}{1}", id, t.ID);
                        if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey) && res.Data.FailKey == key)
                        {
                            dic.Add(t.ID, res.Message);
                        }
                    });
                    //    if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey))
                    //{
                    //    dic.Add(Convert.ToInt32(res.Data.FailKey.Substring(res.Data.FailKey.IndexOf(id.ToString()), res.Data.FailKey.Length)), res.Message);
                    //}
                }
                else
                {
                    rewardPlanVMList.ForEach((t) =>
                    {
                        var key = string.Format("{0}{1}", id, t.ID);
                        if (res.Data.ItemResult != null && res.Data.ItemResult.ContainsKey(key))
                        {
                            var item = res.Data.ItemResult[key];
                            dic.Add(t.ID, "");
                            t.RefID = item.PutInID;
                        }
                    });
                }
                //rewardPlanVMList.ForEach((t) =>
                //{
                //var key = id + t.ID;
                //if (res.Code == Coupon.API.ClientCode.APIClientCode.Success && res.Data.ContainsKey(key))
                //{
                //    var item = res.Data[key];
                //    if (item.Code == Mc.CardVoucher.Enum.Code.Success)
                //    {
                //        dic.Add(t.ID, "");
                //        t.RefID = item.Data;
                //    }
                //    else
                //    {
                //        dic.Add(t.ID, item.Message);
                //    }
                //}
                //else
                //{
                //    dic.Add(t.ID, "券异常");
                //}
                //});

            }
            return dic;
        }
        /// <summary>
        /// 修改投放
        /// </summary>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> OpreatePutInStoreCount(long id, long mallID, long updaterID, string updater, List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> opCList)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            if (opCList != null && opCList.Count() > 0)
            {
                //var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingPutInStoreCount(opCList);
                Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam putinCouponList = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                putinCouponList.MallID = mallID;
                putinCouponList.UserID = updaterID;
                putinCouponList.UserName = updater;
                putinCouponList.UpdatePutInCoupon = opCList;
                var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putinCouponList);

                if (res.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    opCList.ForEach((t) =>
                    {
                        var key = string.Format("{0}{1}", id, t.ThirdPartyItemID);
                        if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey) && res.Data.FailKey == key)
                        {
                            dic.Add((long)t.ThirdPartyItemID, res.Message);
                        }
                    });
                    //if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey))
                    //{
                    //    dic.Add(Convert.ToInt32(res.Data.FailKey.Substring(res.Data.FailKey.IndexOf(id.ToString()), res.Data.FailKey.Length)), res.Message);
                    //}
                }
                else
                {
                    opCList.ForEach((t) =>
                    {
                        var key = string.Format("{0}{1}", id, t.ThirdPartyItemID);
                        if (res.Data.ItemResult != null && res.Data.ItemResult.ContainsKey(key))
                        {
                            dic.Add((long)t.ThirdPartyItemID, "");
                        }
                    });
                }
                //opCList.ForEach((t) =>
                //{
                //if (res.Code == Coupon.API.ClientCode.APIClientCode.Success && res.Data.ContainsKey(t.ID))
                //{
                //    var item = res.Data[t.ID];
                //    if (item.Code == Mc.CardVoucher.Enum.Code.Success)
                //    {
                //        dic.Add(t.ID, "");
                //    }
                //    else
                //    {
                //        dic.Add(t.ID, item.Message);
                //    }
                //}
                //else
                //{
                //    dic.Add(t.ID, "券异常");
                //}
                //});

            }
            return dic;
        }
    }
}
