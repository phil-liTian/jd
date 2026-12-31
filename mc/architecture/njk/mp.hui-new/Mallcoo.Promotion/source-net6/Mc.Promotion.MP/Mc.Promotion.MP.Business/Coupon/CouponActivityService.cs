using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Business
{
    /// <summary>
    /// 活动多场次 循环周期投放
    /// </summary>
    public class CouponActivityService
    {
        #region 实例化
        static readonly object locker = new object();
        private static CouponActivityService _instance = null;
        public static CouponActivityService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (locker)
                    {
                        if (_instance == null)
                            _instance = new CouponActivityService();
                    }
                }
                return _instance;
            }
        }
        #endregion


        /// <summary>
        /// 
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="newModel"></param>
        /// <param name="opType">操作类型【1、新增；2、修改；3、删除；4、删除新增】</param>
        /// <returns></returns>
        public async Task<CouponMsgRes> CouponCyclePutIn(long mallID, long userID, string userName, Mc.Mall.Entity.Promotion oldModel, Mc.Mall.Entity.Promotion newModel, RewardPlan rewardPlan, int opType = 1, int operateCount = 0)
        {
            CouponMsgRes res = new CouponMsgRes();
            res.code = 1;

            var putParams = new PutInCouponsParam()
            {
                MallID = mallID,
                UserID = userID,
                UserName = userName
            };
            List<PutInCouponEntity> putInCouponList = new List<PutInCouponEntity>();
            List<RewardPlan> putinCouponList = new List<RewardPlan>();
            var item = rewardPlan; //活动只有一张券，可以这样处理  -- 新数据
            var oldItem = (oldModel != null && oldModel.RewardPlanList != null && oldModel.RewardPlanList.Count > 0) ? oldModel.RewardPlanList.FirstOrDefault() : new RewardPlan();
            if (opType == 1)
            {
                var rewardPlanID = await AutoIncrementedBusiness.GetIncValue("Promotion", "RewardPlanID");
                //新投放的planlist
                putInCouponList.Add(new PutInCouponEntity()
                {
                    CardVoucherRuleID = item.CardVoucherID,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                    IsEPEDMaxGetInfinite = true,
                    PutInChannelID = 2,
                    ThirdPartyID = newModel.ID,
                    ThirdPartyName = newModel.Name,
                    ThirdPartyItemID = rewardPlanID,
                    Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                    StoreCount = operateCount
                });
                putParams.AddPutInCoupon = putInCouponList;
                var d = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(putParams);
                if (d.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    res.code = 1;
                    var planEn = new RewardPlan()
                    {
                        ID = rewardPlanID,
                        StartDay = 0,
                        EndDay = 0,
                        CardVoucherID = item.CardVoucherID,
                        UseNumber = operateCount,
                        RewardTitle = item.RewardTitle,
                        CardVoucherTypeID = item.CardVoucherTypeID,
                        IsEDMaxGetInfinite = true,
                        PerDayLimite = 0,
                        BalancePerDayLimite = 0,
                        IsEPMaxGetInfinite = true,
                        PerLimit = 0,
                        EPEDMaxGet = 0,
                        GetLimit = 0,
                        RewardType = Mc.Mall.Enum.RewardType.CardVoucher
                    };
                    var putCoupon = d.Data.ItemResult[newModel.ID.ToString() + rewardPlanID.ToString()];
                    if (putCoupon != null)
                    {
                        planEn.RefID = putCoupon.PutInID;
                    }
                    else
                    {
                        res.code = 55;
                        res.msg = "找不到投放数据";
                        return res;
                    }
                    putinCouponList.Add(planEn);
                }
                else
                {
                    res.code = (int)d.Code;
                    res.msg = d.Message;
                }
                res.newRewardPlan = putinCouponList;
                return res;
            }
            else if (opType == 2)
            {
                putInCouponList.Add(new PutInCouponEntity()
                {
                    ID = oldItem.RefID,
                    CardVoucherRuleID = item.CardVoucherID,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                    IsEPEDMaxGetInfinite = true,
                    PutInChannelID = 2,
                    ThirdPartyID = newModel.ID,
                    ThirdPartyName = newModel.Name,
                    ThirdPartyItemID = oldItem.ID,
                    Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                    StoreCount = operateCount
                });
                putParams.UpdatePutInCoupon = putInCouponList;
                // 修改仅修改名额
                var putResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(putParams);
                if (putResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var putCoupon = putResult.Data.ItemResult[newModel.ID.ToString() + oldItem.ID.ToString()];
                    if (putCoupon != null)
                    {
                        oldItem.UseNumber = oldItem.UseNumber + operateCount;
                        putinCouponList.Add(oldItem);
                    }
                    else
                    {
                        res.code = 55;
                        res.msg = "找不到投放数据";
                        return res;
                    }
                    res.newRewardPlan = putinCouponList;
                }
                else
                {
                    res.code = (int)putResult.Code;
                    res.msg = putResult.Message;
                    return res;
                }
            }
            else if (opType == 3)
            {
                putInCouponList.Add(new PutInCouponEntity()
                {
                    ID = oldItem.RefID,
                    CardVoucherRuleID = oldItem.CardVoucherID,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                    IsEPEDMaxGetInfinite = true,
                    PutInChannelID = 2,
                    ThirdPartyID = newModel.ID,
                    ThirdPartyName = newModel.Name,
                    ThirdPartyItemID = oldItem.ID,
                    Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                    //StoreCount = operateCount
                });
                putParams.DeletePutInCoupon = putInCouponList;
                var putResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(putParams);
                if (putResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var putCoupon = putResult.Data.ItemResult[newModel.ID.ToString() + oldItem.ID.ToString()];
                    if (putCoupon != null)
                    {
                        res.newRewardPlan = new List<RewardPlan>();
                    }
                    else
                    {
                        res.code = 55;
                        res.msg = "找不到投放数据";
                        return res;
                    }
                    res.newRewardPlan = new List<RewardPlan>();
                }
                else
                {
                    res.code = (int)putResult.Code;
                    res.msg = putResult.Message;
                    return res;
                }
            }
            else if (opType == 4)
            {
                #region 新增参数
                var rewardPlanID = await AutoIncrementedBusiness.GetIncValue("Promotion", "RewardPlanID");
                //新投放的planlist
                putInCouponList.Add(new PutInCouponEntity()
                {
                    CardVoucherRuleID = item.CardVoucherID,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                    IsEPEDMaxGetInfinite = true,
                    PutInChannelID = 2,
                    ThirdPartyID = newModel.ID,
                    ThirdPartyName = newModel.Name,
                    ThirdPartyItemID = rewardPlanID,
                    Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                    StoreCount = operateCount
                });
                putParams.AddPutInCoupon = putInCouponList;
                #endregion
                #region 删除
                var delPutInCouponList = new List<PutInCouponEntity>();
                delPutInCouponList.Add(new PutInCouponEntity()
                {
                    ID = oldItem.RefID,
                    CardVoucherRuleID = oldItem.CardVoucherID,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = true,
                    IsEPEDMaxGetInfinite = true,
                    PutInChannelID = 2,
                    ThirdPartyID = newModel.ID,
                    ThirdPartyName = newModel.Name,
                    ThirdPartyItemID = oldItem.ID,
                    Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                });
                putParams.DeletePutInCoupon = delPutInCouponList;
                #endregion
                var putResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(putParams);
                if (putResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    res.code = 1;
                    var planEn = new RewardPlan()
                    {
                        ID = rewardPlanID,
                        StartDay = 0,
                        EndDay = 0,
                        CardVoucherID = item.CardVoucherID,
                        UseNumber = operateCount,
                        RewardTitle = item.RewardTitle,
                        CardVoucherTypeID = item.CardVoucherTypeID,
                        IsEDMaxGetInfinite = true,
                        PerDayLimite = 0,
                        BalancePerDayLimite = 0,
                        IsEPMaxGetInfinite = true,
                        PerLimit = 0,
                        EPEDMaxGet = 0,
                        GetLimit = 0,
                        RewardType =Mc.Mall.Enum.RewardType.CardVoucher
                    };
                    var putCoupon = putResult.Data.ItemResult[newModel.ID.ToString() + rewardPlanID.ToString()];
                    if (putCoupon != null)
                    {
                        planEn.RefID = putCoupon.PutInID;
                    }
                    else
                    {
                        res.code = 55;
                        res.msg = "找不到投放数据";
                        return res;
                    }
                    putinCouponList.Add(planEn);
                }
            }

            return res;
        }

        private PutInCouponEntity GetChangeThirdCouponModel(RewardPlan model, long promotionID, string promotionName, int storeCount = 0)
        {
            PutInCouponEntity d = new PutInCouponEntity();
            d.CardVoucherRuleID = model.CardVoucherID;
            d.ID = model.RefID;
            d.IsEDMaxGetInfinite = true;
            d.IsEPMaxGetInfinite = true;
            d.IsEPEDMaxGetInfinite = true;
            d.PutInChannelID = 2;
            d.StoreCount = storeCount;
            d.ThirdPartyID = promotionID;
            d.ThirdPartyName = promotionName;
            d.ThirdPartyItemID = model.ID;
            d.Type = (Mc.CouponCenter.Enum.CardVoucherType)model.CardVoucherTypeID;
            return d;
        }

    }
}
