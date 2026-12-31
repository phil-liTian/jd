using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Enum;
using Mc.Mall.Entity;
using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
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
            List<CardVoucher.ContractModel.CouponRuleInfoModel> crmList = new List<CardVoucher.ContractModel.CouponRuleInfoModel>();
            if (rewardPlanVM != null && rewardPlanVM.Count() > 0)
            {
                rewardPlanVM.ForEach(t =>
                {
                    crmList.Add(new CardVoucher.ContractModel.CouponRuleInfoModel()
                    {
                        ID = t.CardVoucherID,
                        PutInID = t.RefID
                    });
                });
            }
          

            var cruleList = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList(crmList);
            if (cruleList.Code == CardVoucher.Enum.Code.Success)
            {
                if (cruleList.Data != null && cruleList.Data.Count() > 0)
                {
                    cruleList.Data.ForEach((t) =>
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
                            rpvm.CardVoucherStatus = t.WXCheckState.Description();
                            //rpvm.ProvideShopList = t.JoinShopList.Select(s => s.Name).ToList();
                            rpvm.PerLimit = t.EPMaxGet;
                            rpvm.PerDayLimite = t.EDMaxGet;
                            rpvm.BalancePerDayLimite = t.EDMaxGetOverplus;
                            if (t.JoinShopList != null)
                            {
                                rpvm.ProvideShopList.AddRange(t.JoinShopList.Select(m => m.Name).ToList());
                            }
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
        public static async Task<Dictionary<long, string>> CouponPutIn(List<VoucherBonusViewModel> rewardPlanVMList, long mallID, int putInChannelID, long updaterID, string updater)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            if (rewardPlanVMList != null && rewardPlanVMList.Count() > 0)
            {
                List<PutInCoupon> putinCouponList = new List<PutInCoupon>();

                rewardPlanVMList.ForEach((t) =>
                {
                    putinCouponList.Add(new PutInCoupon()
                    {
                        CardVoucherRuleID = t.CardVoucherID,
                        MallID = mallID,
                        PutInChannelID = putInChannelID,
                        StoreCount = (int)t.UseNumber,
                        ThirdPartyID = t.ID,
                        Type = (CardVoucherType)t.CardVoucherTypeID,
                        EPMaxGet = (int)t.PerLimit,
                        EDMaxGet = (int)t.PerDayLimite,
                        IsEDMaxGetInfinite = t.IsEDMaxGetInfinite,
                        IsEPMaxGetInfinite = t.IsEPMaxGetInfinite,
                        UpdateID = updaterID,
                        UpdateName = updater
                    });
                });

                var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.InitPutInV2(putinCouponList);
                rewardPlanVMList.ForEach((t) =>
                {
                    if (res.Code == Mc.CardVoucher.Enum.Code.Success && res.Data.ContainsKey(t.ID.ToString()))
                    {
                        var item = res.Data[t.ID.ToString()];
                        if (item.Code == Mc.CardVoucher.Enum.Code.Success)
                        {
                            dic.Add(t.ID, "");
                            t.RefID =long.Parse(item.Data);
                        }
                        else
                        {
                            dic.Add(t.ID, item.Message);
                        }
                    }
                    else
                    {
                        dic.Add(t.ID, "券异常");
                    }
                });

            }
            return dic;
        }
        /// <summary>
        /// 券投放
        /// </summary>
        /// <param name="putinCouponList"></param>
        /// <param name="isEndLoop">跳出嵌套调用，仅嵌套一次防止死循环</param>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> CouponPutIn(long promotionID,string promotionName, List<RewardPlan> rewardPlanList, long mallID, int putInChannelID, long updaterID, string updater,bool isEndLoop=false)
        {


            Dictionary<long, string> dic = new Dictionary<long, string>();
            if (rewardPlanList != null && rewardPlanList.Count() > 0)
            {
                List<PutInCoupon> putinCouponList = new List<PutInCoupon>();

                rewardPlanList.ForEach((t) =>
                {
                    putinCouponList.Add(new PutInCoupon()
                    {
                        CardVoucherRuleID = t.CardVoucherID,
                        MallID = mallID,
                        PutInChannelID = putInChannelID,
                        StoreCount = (int)t.UseNumber,
                        ThirdPartyID = promotionID, //第三方ID为优惠ID
                        ThirdPartyName = promotionName,
                        ThirdPartyItemID = t.ID,
                        Type = (CardVoucherType)t.CardVoucherTypeID,
                        EDMaxGet = (int)t.PerDayLimite,
                        EPMaxGet = (int)t.PerLimit,
                        IsEDMaxGetInfinite = t.IsEDMaxGetInfinite,
                        IsEPMaxGetInfinite = t.IsEPMaxGetInfinite,
                        UpdateID = updaterID,
                        UpdateName = updater,
                    });
                });

                /*
                新增投放InitPutIn的返回Dictionary<long, Response<long>>
                1. Dictionary的key = 优惠ID + 奖励ID
                2.code成功的value = 投放ID
                3.code失败的value = 奖励ID
                */
                var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.InitPutInV2(putinCouponList);
                //res返回的内容key=优惠ID+奖励计划ID
                foreach (var t in rewardPlanList)
                {
                    var key = (promotionID+ t.ID).ToString();
                    if (res.Code == Mc.CardVoucher.Enum.Code.Success && res.Data.ContainsKey(key))
                    {
                        var item = res.Data[key];
                        if (item.Code == Mc.CardVoucher.Enum.Code.Success)
                        {
                            dic.Add(t.ID, "");
                            t.RefID =long.Parse(item.Data);
                        }
                        else if (item.Code == Mc.CardVoucher.Enum.Code.PutInError && isEndLoop==false)
                        {
                            #region 已投放过的删除投放，再重新投放
                            var resDel = await DelPutIn(long.Parse(item.Data), mallID, updaterID, updater);
                            if(resDel!="")
                            {
                                dic.Add(t.ID, "投放失败，此券类型已经被投放过；删除投放异常");
                            }
                            else
                            {
                                var newList = new List<RewardPlan>() { t };
                                var dicNew = await CouponPutIn(promotionID, promotionName, newList, mallID, putInChannelID, updaterID, updater, true);
                                foreach(var d in dicNew)
                                {
                                    dic.Add(d.Key, d.Value);
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            dic.Add(t.ID, item.Message);
                        }
                    }
                    else
                    {
                        dic.Add(t.ID, "券异常");
                    }
                }

            }
            return dic;
        }
        /// <summary>
        /// 修改投放
        /// </summary>
        /// <returns></returns>
        public static async Task<Dictionary<long, string>> OpreatePutInStoreCount(List<PutInCoupon> opCList)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            if (opCList != null && opCList.Count() > 0)
            {
                var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.OperatingPutInStoreCount(opCList);
                opCList.ForEach((t) =>
                {
                    if (res.Code == Mc.CardVoucher.Enum.Code.Success && res.Data.ContainsKey(t.ID))
                    {
                        var item = res.Data[t.ID];
                        if (item.Code == Mc.CardVoucher.Enum.Code.Success)
                        {
                            dic.Add(t.ID, "");
                        }
                        else
                        {
                            dic.Add(t.ID, item.Message);
                        }
                    }
                    else
                    {
                        dic.Add(t.ID, "券异常");
                    }
                });

            }
            return dic;
        }


        /// <summary>
        /// 删除投放
        /// </summary>
        /// <param name="refID">投放ID</param>
        /// <param name="mallID"></param>
        /// <param name="updaterID"></param>
        /// <param name="updater"></param>
        /// <returns></returns>
        public static async Task<string> DelPutIn(long refID, long mallID, long updaterID, string updater)
        {
            var req = new ResettingPutInStockParam() {
                id = refID,
                mallID = mallID,
                userID = updaterID,
                userName = updater
            };
           

            var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.ResettingPutInStock(req);
            if(res==null)
            {
                return "返回null";
            }
            else if (res.Code == Mc.CardVoucher.Enum.Code.Success)
            {
                return "";
            }
            else
            {
                return res.Message;
            }
        }
    }
}
