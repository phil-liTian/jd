
using Mc.Mall.Entity;
using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CouponThird.API.ContractModel.DTO;

using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using Mc.CouponThird.Enum;
using Mc.CouponThird.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.ClientUser.Service.ContractModel;

/****************************************************************

*   作者：景江涛
*   创建时间：2018/5/11 13:44:55
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.MP.Business
{
    public class MallcooCouponService : ICouponService
    {
        // 

        public long MallID { get; set; }
        public long UpdaterID { get; set; }
        public string Updater { get; set; }
        public List<RewardPlan> RewardPlanList { get; set; }

        public MallcooCouponService()
        {

        }
        public MallcooCouponService(List<RewardPlan> rewardPlanList) 
        {
            RewardPlanList = rewardPlanList;
        }

        public MallcooCouponService(long mallID, long updaterID, string updater)
        {
            MallID = mallID;
            Updater = updater;
            UpdaterID = updaterID;
        }
        public async Task<List<VoucherBonusViewModel>> GetDetails()
        {
            var PlanList = new List<VoucherBonusViewModel>();
            List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In> putInIDList = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();
            if (RewardPlanList != null && RewardPlanList.Count > 0)
            {
                foreach (var rpvm in RewardPlanList)
                {

                    var vm = new VoucherBonusViewModel();
                    vm.ID = rpvm.ID;
                    vm.CardVoucherID = rpvm.CardVoucherID;
                    vm.UseNumber = rpvm.UseNumber;
                    vm.PerDayLimite = rpvm.PerDayLimite;
                    vm.RefID = rpvm.RefID;
                    vm.PerLimit = rpvm.PerLimit;
                    vm.EPEDMaxGet = rpvm.EPEDMaxGet;
                    vm.IsEDMaxGetInfinite = rpvm.IsEDMaxGetInfinite;
                    vm.IsEPMaxGetInfinite = rpvm.IsEPMaxGetInfinite;
                    vm.CardVoucherTypeID = rpvm.CardVoucherTypeID;
                    vm.CardVoucherTypeName = "";
                    vm.RewardTitle = rpvm.RewardTitle;
                    PlanList.Add(vm);
                    putInIDList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In() {
                          CVRID=rpvm.CardVoucherID, PutInID= rpvm.RefID
                    });
                }
            }
            if (putInIDList.Count > 0)
            {
                var d = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam()
                {
                    GetCouponRuleInList = putInIDList
                });

                if (d.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var t in d.Data.GetCouponRuleOutList)
                    {
                        long id = Convert.ToInt64(t.ID);
                        var rpvm = PlanList.FirstOrDefault(s => s.CardVoucherID == id && s.RefID == t.PutInID);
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
                            rpvm.CardVoucherStatus = "审核通过";
                            rpvm.EPEDMaxGet = t.EPEDMaxGet;
                            rpvm.PerLimit = t.EPMaxGet;
                            rpvm.PerDayLimite = t.EDMaxGet;
                            rpvm.BalancePerDayLimite = t.EDMaxGetOverplus;
                            if (t.JoinShopList != null)
                            {
                                rpvm.ProvideShopList.AddRange(t.JoinShopList.Select(m => m.Name).ToList());
                            }
                        }
                    }

                    return PlanList;
                }
                else
                {
                    return PlanList;
                }
            }
            return PlanList;
        }


        /// <summary>
        /// 投放
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="newModel"></param>
        /// <returns></returns>
        public  async Task<CouponMsgRes> CouponPutIn(Promotion oldModel, Promotion newModel)
        {

            CouponMsgRes res = new CouponMsgRes();


            Func<Mc.Mall.Enum.PromotionUsedForType, long> getUsedForType = x => {
                if (x == Mc.Mall.Enum.PromotionUsedForType.Activity)
                {
                    return 2;
                }
                return 3;
            };


            List<RewardPlan> putinCouponList = new List<RewardPlan>();

            List<RewardPlan> newPutinCouponList = newModel == null ? null : newModel.RewardPlanList;
            List<RewardPlan> oldPutinCouponList = oldModel == null ? null : oldModel.RewardPlanList;

            #region 添加
            //添加 优惠/活动
            if (oldModel == null && newModel != null && newPutinCouponList != null && newPutinCouponList.Count > 0 && oldPutinCouponList == null)
            {
                List<PutInCouponEntity> add = new List<PutInCouponEntity>();//新投放的planlist
                try
                {
                    foreach (var item in newPutinCouponList)
                    {
                        item.ID = await AutoIncrementedBusiness.GetIncValue("Promotion", "RewardPlanID");
                        item.RefID = 0;
                        add.Add(GetPutInThirdCouponModel(item, getUsedForType(newModel.UsedForType), newModel.ID, newModel.Name, item.UseNumber));
                    }

                   var d=  Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
                    {
                        MallID = MallID,
                        UserID = UpdaterID,
                        UserName = Updater,
                        AddPutInCoupon = add,
                    });


                    if (d.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        res.code = 1;
                        putinCouponList.AddRange(GetputinCouponList(d.Data.ItemResult, add, newPutinCouponList));
                    }
                    else
                    {
                        res.code = (int)d.Code;
                        res.msg = d.Message;
                    }
                    res.newRewardPlan = putinCouponList;
                    return res;
                }
                catch (Exception ex)
                {
                    res.code = -1;
                    res.msg = "添加出现异常";
                    return res;
                }

            }
            #endregion

            #region 编辑
            // 如果没有新的投放，就把老的所有的删除了 不用处理新的
            if ((newPutinCouponList == null || newPutinCouponList.Count == 0) && newModel != null && oldModel != null && oldPutinCouponList != null && oldPutinCouponList.Count > 0)
            {
                List<PutInCouponEntity> del = new List<PutInCouponEntity>();//删除投放的planlist
                foreach (var item in oldPutinCouponList)
                {
                    del.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name));
                }

                try
                {
                    var d = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
                    {
                        MallID = MallID,
                        UserID = UpdaterID,
                        UserName = Updater,
                        DeletePutInCoupon = del
                    });
                    if (d.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        res.code = 1;
                    }
                    else
                    {
                        res.code = (int)d.Code;
                        res.msg = d.Message;
                    }
                    res.newRewardPlan = putinCouponList;
                    return res;
                }
                catch (Exception)
                {
                    res.code = -1;
                    res.msg = "删除老的出现异常";
                    return res;
                    throw;
                }

            }


            // 编辑 优惠/活动
            if (oldModel != null && newModel != null && newPutinCouponList != null && newPutinCouponList.Count > 0 )//&& oldPutinCouponList != null)// && oldPutinCouponList.Count > 0)
            {
                List<PutInCouponEntity> editAdd = new List<PutInCouponEntity>();//修改投放的planlist
                List<PutInCouponEntity> editEdit = new List<PutInCouponEntity>();//修改投放的planlist
                List<PutInCouponEntity> editDel = new List<PutInCouponEntity>();//修改投放的planlist

                List<PutInCouponEntity> deitAll = new List<PutInCouponEntity>();//修改投放的planlist 

                foreach (var item in newPutinCouponList)
                {

                    if (oldPutinCouponList != null && oldPutinCouponList.Count > 0)
                    {
                        var old = oldPutinCouponList.Where(x => x.ID == item.ID).FirstOrDefault();
                        if (old != null)// 查到说明是编辑券
                        {
                            item.RefID = old.RefID;
                            editEdit.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name, item.UseNumber - old.UseNumber));
                            oldPutinCouponList.Remove(old);  //移除 处理过的
                        }
                        else
                        {
                            item.ID = await AutoIncrementedBusiness.GetIncValue("Promotion", "RewardPlanID");
                            editAdd.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name, item.UseNumber));
                        }
                    }
                    else
                    {
                        item.ID = await AutoIncrementedBusiness.GetIncValue("Promotion", "RewardPlanID");
                        editAdd.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name, item.UseNumber));
                    }
                }

                if (oldPutinCouponList != null && oldPutinCouponList.Count > 0)// 处理没有移除完的 
                {
                    foreach (var item in oldPutinCouponList)
                    {
                        editDel.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name));
                    }
                }


                try
                {
                    var d = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatchSync(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
                    {
                        MallID = MallID,
                        UserID = UpdaterID,
                        UserName = Updater,
                        UpdatePutInCoupon = editEdit,
                        AddPutInCoupon = editAdd,
                        DeletePutInCoupon = editDel,

                    });
                    if (d.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        res.code = 1;

                        deitAll.AddRange(editAdd);
                        deitAll.AddRange(editEdit);
                        // deitAll.AddRange(editDel);

                        putinCouponList.AddRange(GetputinCouponList(d.Data.ItemResult, deitAll, newPutinCouponList));
                    }
                    else
                    {
                        res.code = (int)d.Code;
                        res.msg = d.Message;
                    }
                    res.newRewardPlan = putinCouponList;
                    return res;
                }
                catch (Exception ex)
                {
                    res.code = -1;
                    res.msg = "修改出现异常";
                    return res;
                }
            }
            res.code = -1;
            res.msg = "没有处理券";
            res.newRewardPlan = new List<RewardPlan>();
            return res;
            #endregion

        }

        #region 将活动对应的券发给用户  ------------2.0发券接口
        /// <summary>
        /// 发券
        /// </summary>
        /// <param name="promotion"></param>
        /// <param name="obj"></param>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public async Task<CouponMsgRes> SendCoupon(Promotion promotion,PromotionSign obj,  UserCModel userInfo)
        {
            CouponMsgRes res = new CouponMsgRes();
            var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
            coupReq.IsAllSuccess = true;
            coupReq.MallID = promotion.MallID;
            //coupReq.ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.Activity;
            coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
            //coupReq.ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web;  // Mc.CardVoucher.Enum.OPType.Web;
            coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
            //coupReq.ReceiveState = CardVoucher.Enum.ReceiveState.Receive;
            coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
            coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();

            coupReq.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
            {
               BussinessID = null,
                NickName = userInfo.NickName,// nickName,
                UserName = obj.UserName,
                CardNo = string.IsNullOrEmpty(obj.CardNo) ? "" : obj.CardNo,
                Mobile = obj.Mobile,
                PICMID = promotion.RewardPlanList[0].RefID,
                TraceID = obj.IdentityID,
                UserID = obj.UID
            });
            Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                    seedRes = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
            if (seedRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                res.code = -1;
                res.msg = "发券失败！";
                return res;
            }
            var resModel = seedRes.Data.FirstOrDefault();
            if (resModel.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
            {
                res.code =(int) Coupon.API.ClientCode.APIClientCode.CouponReceive;
                res.msg = Coupon.API.ClientCode.APIClientCode.CouponReceive.GetDesc();
                return res;
            }
            if (resModel.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                res.code = -1;
                res.msg = "发券失败！";
                return res;
            }
            if (resModel.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
            {
                res.code = (int)Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage;
                res.msg = "券已被领光！";
                return res;
            }
            res.msg = "";
            res.code = 1;
            res.CouponID= resModel.CVIID;
            return res;
        }
        #endregion


        private List<RewardPlan> GetputinCouponList(Dictionary<string, PutInEntity> ItemResult, List<PutInCouponEntity> add, List<RewardPlan> newCouponList)
        {
            List<RewardPlan> list = new List<RewardPlan>();
            List<PutInEntity> entityList = new List<PutInEntity>();

            foreach (var item in add)
            {
                var d = ItemResult[item.ThirdPartyID.ToString() + item.ThirdPartyItemID.ToString()];
                entityList.Add(d);
            }
            foreach (var item in newCouponList)
            {

                var d = entityList.Where(x => x.CardVoucherRuleID == item.CardVoucherID).FirstOrDefault();
                if (d != null)
                {
                    item.RefID = d.PutInID;
                    item.RewardTitle = System.Web.HttpUtility.UrlDecode(item.RewardTitle);
                    list.Add(item);
                }
            }
            return list;
        }

        private PutInCouponEntity GetPutInThirdCouponModel(RewardPlan model, long putInChannel, long promotionID, string promotionName, long storeCount = 0)
        {
            PutInCouponEntity d = new PutInCouponEntity();
            d.CardVoucherRuleID=model.CardVoucherID;
            d.EDMaxGet = (int)model.PerDayLimite;
            d.EPMaxGet = (int)model.PerLimit;
            d.ID = model.RefID;
            d.IsEDMaxGetInfinite = model.IsEDMaxGetInfinite;
            d.IsEPMaxGetInfinite = model.IsEPMaxGetInfinite;
            d.PutInChannelID = putInChannel;
            d.StoreCount = Convert.ToInt32(storeCount);
            d.ThirdPartyID = promotionID;
            d.ThirdPartyName = promotionName;
            d.ThirdPartyItemID = model.ID;
            d.EPEDMaxGet = Convert.ToInt32(model.EPEDMaxGet);
            d.IsEPEDMaxGetInfinite = true;
            if (model.EPEDMaxGet > 0)
            {
                d.IsEPEDMaxGetInfinite = false;
            }
            d.Type = (Mc.CouponCenter.Enum.CardVoucherType)model.CardVoucherTypeID;
            return d;
        }





    }
}
