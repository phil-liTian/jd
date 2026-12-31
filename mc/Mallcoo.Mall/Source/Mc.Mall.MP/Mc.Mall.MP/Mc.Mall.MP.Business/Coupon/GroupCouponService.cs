using Mc.CardVoucher.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CouponThird.API.ContractModel.DTO;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using Mc.CouponThird.Enum;
using Mc.CouponThird.ClientCode;
using Mc.ClientUser.Service.ContractModel;



/****************************************************************

*   作者：景江涛
*   创建时间：2018/5/10 18:00:43
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.MP.Business
{
    public class GroupCouponService : ICouponService
    {

        public GroupCouponService()
        {

        }

        public long MallID { get; set; }
        public long UpdaterID { get; set; }
        public string Updater { get; set; }

        public List<RewardPlan> RewardPlanList { get; set; }

        public GroupCouponService(List<RewardPlan> rewardPlanList)
        {
            RewardPlanList = rewardPlanList;
        }

        public GroupCouponService(long mallID, List<RewardPlan> rewardPlanList, long updaterID, string updater)
        {
            MallID = mallID;
            Updater = updater;
            UpdaterID = updaterID;
            RewardPlanList = rewardPlanList;
        }

        public GroupCouponService(long mallID,  long updaterID, string updater)
        {
            MallID = mallID;
            Updater = updater;
            UpdaterID = updaterID;
        }


        #region 券操作

        /// <summary>
        /// 获取详细
        /// </summary>
        /// <param name="plan"></param>
        /// <returns></returns>
        public async Task< List<VoucherBonusViewModel>> GetDetails()
        {
            var PlanList = new List<VoucherBonusViewModel>();
            List<long> putInIDList = new List<long> ();
            if (RewardPlanList != null && RewardPlanList.Count > 0)
            {
                foreach (var rpvm in RewardPlanList)
                {

                    var vm = new VoucherBonusViewModel();
                    vm.ID = rpvm.ID;
                    vm.CardVoucherID = rpvm.CardVoucherID;
                    vm.UseNumber = rpvm.UseNumber;
                    vm.PerDayLimite = rpvm.PerDayLimite;
                   // vm.RewardType = rpvm.RewardType;
                    vm.RefID = rpvm.RefID;
                    vm.PerLimit = rpvm.PerLimit;
                    vm.IsEDMaxGetInfinite = rpvm.IsEDMaxGetInfinite;
                    vm.IsEPMaxGetInfinite = rpvm.IsEPMaxGetInfinite;
                    vm.CardVoucherTypeID = rpvm.CardVoucherTypeID;
                    vm.CardVoucherTypeName = "";
                    vm.RewardTitle = rpvm.RewardTitle;


                    PlanList.Add(vm);
                    putInIDList.Add(rpvm.RefID);
                }
            }
            if (putInIDList.Count > 0)
            {
                var d = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.GetCouponRuleListAsync (new ThirdCouponRuleParam()
                {
                    MallID = MallID,
                    ThirdType = ThirdType.YinLi,
                    PutInIDList = putInIDList
                });

                if (d.Code == APIClientCode.Success)
                {
                    foreach (var t in d.Data)
                    {
                        long id = Convert.ToInt64(t.ID);
                        var rpvm = PlanList.FirstOrDefault(s => s.CardVoucherID == id && s.RefID == t.PutInID);
                        if (rpvm != null)
                        {
                            rpvm.UseNumber = t.StoreCount;
                            rpvm.BalanceUseNumber = t.StoreOverCount;
                            rpvm.PerLimit = t.EPMaxGet;
                            rpvm.PerDayLimite = t.EDMaxGet;
                            rpvm.BalancePerDayLimite = t.EDMaxGetOverplus;
                            rpvm.CardVoucherTypeName = t.TypeName;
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
        /// <param name="putinCouponList"></param>
        /// <returns></returns>
        public  async Task<CouponMsgRes> CouponPutIn(Promotion oldModel, Promotion newModel)
        {
            CouponMsgRes res = new CouponMsgRes();
            

            Func<PromotionUsedForType, CouponPutInChannel> getUsedForType = x => {
                if (x == PromotionUsedForType.Activity)
                {
                    return CouponPutInChannel.Activity;
                }
                return CouponPutInChannel.Promotion;
            };
         

            List<RewardPlan> putinCouponList = new List<RewardPlan>();

            List<RewardPlan> newPutinCouponList = newModel==null?null: newModel.RewardPlanList;
            List<RewardPlan> oldPutinCouponList = oldModel==null?null: oldModel.RewardPlanList;

            #region 添加
            //添加 优惠/活动
            if (oldModel == null && newModel != null && newPutinCouponList != null && newPutinCouponList.Count > 0 && oldPutinCouponList == null)
            {
                List<PutInThirdCouponEntity> add = new List<PutInThirdCouponEntity>();//新投放的planlist
                try
                {
                    foreach (var item in newPutinCouponList)
                    {
                        item.ID = await AutoIncrementedBusiness.GetIncValue("Promotion", "RewardPlanID");
                        item.RefID = 0;
                        add.Add(GetPutInThirdCouponModel(item, getUsedForType(newModel.UsedForType), newModel.ID, newModel.Name, item.UseNumber));
                    }
                    var d = Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.PutInCouponBatch(new PutInThirdCouponParam()
                    {
                        MallID = MallID,
                        UserID = UpdaterID,
                        UserName = Updater,
                        AddPutInCoupon = add,
                    });
                    if (d.Code == APIClientCode.Success)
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
           // if(oldModel == null && newModel != null && newPutinCouponList != null && newPutinCouponList.Count > 0 && oldPutinCouponList == null)



            #endregion

            #region 编辑
            // 如果没有新的投放，就把老的所有的删除了 不用处理新的
            if ((newPutinCouponList == null || newPutinCouponList.Count == 0) && newModel != null && oldModel != null && oldPutinCouponList != null && oldPutinCouponList.Count > 0)
            {
                List<PutInThirdCouponEntity> del = new List<PutInThirdCouponEntity>();//删除投放的planlist
                foreach (var item in oldPutinCouponList)
                {
                    del.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name));
                }

                try
                {
                    var d = Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.PutInCouponBatch(new PutInThirdCouponParam()
                    {
                        MallID = MallID,
                        UserID = UpdaterID,
                        UserName = Updater,
                        DeletePutInCoupon = del
                    });
                    if (d.Code == APIClientCode.Success)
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
            if (oldModel != null && newModel != null && newPutinCouponList != null && newPutinCouponList.Count > 0)// && oldPutinCouponList != null)// && oldPutinCouponList.Count > 0)
            {
                List<PutInThirdCouponEntity> editAdd = new List<PutInThirdCouponEntity>();//修改投放的planlist
                List<PutInThirdCouponEntity> editEdit = new List<PutInThirdCouponEntity>();//修改投放的planlist
                List<PutInThirdCouponEntity> editDel = new List<PutInThirdCouponEntity>();//修改投放的planlist

                List<PutInThirdCouponEntity> deitAll = new List<PutInThirdCouponEntity>();//修改投放的planlist 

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

                if (oldPutinCouponList!=null && oldPutinCouponList.Count > 0)// 处理没有移除完的 
                {
                    foreach (var item in oldPutinCouponList)
                    {
                        editDel.Add(GetPutInThirdCouponModel(item, getUsedForType(oldModel.UsedForType), oldModel.ID, oldModel.Name));
                    }
                }


                try
                {
                    var d = Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.PutInCouponBatch(new PutInThirdCouponParam()
                    {
                        MallID = MallID,
                        UserID = UpdaterID,
                        UserName = Updater,
                        UpdatePutInCoupon = editEdit,
                        AddPutInCoupon = editAdd,
                        DeletePutInCoupon = editDel,

                    });
                    if (d.Code == APIClientCode.Success)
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
            res.newRewardPlan = new List<RewardPlan> ();
            return res;
            #endregion

        }

        #region 发券
        public async Task<CouponMsgRes> SendCoupon(Promotion promotion, PromotionSign obj, UserCModel userInfo)
        {
            CouponMsgRes res = new CouponMsgRes();
            var parmes = new Mc.CouponThird.API.ContractModel.DTO.SendThirdCouponParam();
            parmes.ChangeChannel = Mc.CouponThird.Enum.CouponPutInChannel.Activity;
            parmes.ChangePeople = Updater;
            parmes.ChangePeopleID =UpdaterID;

            parmes.MallID = promotion.MallID;
            parmes.ThirdType = Mc.CouponThird.Enum.ThirdType.YinLi;
            parmes.TraceID = obj.IdentityID;
            parmes.UserList = new List<Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo>();

            parmes.UserList.Add(new Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo()
            {
                BussinessID = null,
                NickName = userInfo.NickName,// nickName,
                UserName = obj.UserName,
                CardNo = obj.CardNo == null ? "" : obj.CardNo,
                Mobile = obj.Mobile,
                PICMID = promotion.RewardPlanList[0].RefID,
                TraceID = obj.IdentityID,
                UserID = obj.UID

            });

            var d = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.BatchSendCouponAsync(parmes);
            if (d.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
            {
                res.code = -1;
                res.msg = "发券失败！";
                return res;
            }
            Mc.CouponThird.API.ContractModel.DTO.SendThirdCouponModel resModel = d.Data.FirstOrDefault();
            if (resModel.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
            {
                res.code = -1;
                res.msg = "发券失败！";
                return res;
            }
            if (resModel.Code == Mc.CouponThird.ClientCode.APIClientCode.StockNotEnough)
            {
                res.code = (int)Mc.CouponThird.ClientCode.APIClientCode.StockNotEnough;
                res.msg = "券已被领光！";
                return res;
            }

            res.code = 1;
            res.msg = "";
            res.CouponID= Convert.ToInt64(resModel.CVRID);
            return res;
        }

        #endregion

        private List<RewardPlan> GetputinCouponList(Dictionary<string, PutInThirdEntity> ItemResult, List<PutInThirdCouponEntity> add, List<RewardPlan> newCouponList)
        {
            List<RewardPlan> list = new List<RewardPlan>();
            List<PutInThirdEntity> entityList = new List<PutInThirdEntity>();

            foreach (var item in add)
            {
               var d=  ItemResult[item.ThirdPartyID.ToString()+ item.ThirdPartyItemID.ToString()];
                entityList.Add(d);
            }
            foreach (var item in newCouponList)
            {
                string carId = item.CardVoucherID.ToString();
                var d = entityList.Where(x => x.ThirdCouponID == carId).FirstOrDefault() ;
                if (d != null)
                {
                    item.RefID = d.PutInID;
                    list.Add(item);
                }
            }
            return list;
        }

        private PutInThirdCouponEntity GetPutInThirdCouponModel(RewardPlan model, CouponPutInChannel putInChannel, long promotionID,string promotionName,long storeCount=0)
        {
            PutInThirdCouponEntity d = new PutInThirdCouponEntity();
            d.ID = model.RefID;
            d.EDMaxGet =(int) model.PerDayLimite;
            d.EPMaxGet = (int)model.PerLimit;
            d.IsEDMaxGetInfinite = model.IsEDMaxGetInfinite;
            d.IsEPMaxGetInfinite = model.IsEPMaxGetInfinite;
            d.PutInChannel = putInChannel;
            d.StoreCount = Convert.ToInt32(storeCount);
            d.ThirdCouponID =model.CardVoucherID.ToString();//
            d.ThirdCouponName =model.RewardTitle;
            d.ThirdPartyID = promotionID;
            d.ThirdPartyItemID = model.ID;
            d.ThirdPartyName = promotionName;
            d.Type =(CouponType) model.CardVoucherTypeID;
            return d;
        }

     



        #endregion

    }
}
