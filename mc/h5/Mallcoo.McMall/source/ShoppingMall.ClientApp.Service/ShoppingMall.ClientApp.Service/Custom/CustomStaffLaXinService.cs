using MongoDB.Driver;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 拉新活动
    /// </summary>
    public class CustomStaffLaXinService
    {
        #region GetInstance

        private static Lazy<CustomStaffLaXinService> _instance = new Lazy<CustomStaffLaXinService>(() => new CustomStaffLaXinService());
        public static CustomStaffLaXinService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CustomStaffLaXinService() { }

        #endregion

        #region 仓储
        private StaffLaXinActivityRepository staffLaXinActivityRep => RepositoryContainer.Resolve<StaffLaXinActivityRepository>();
        private StaffLaXinActItemRepository staffLaXinActItemRep => RepositoryContainer.Resolve<StaffLaXinActItemRepository>();
        private StaffLaXinActConfigRepository staffLaXinActConfigRep => RepositoryContainer.Resolve<StaffLaXinActConfigRepository>();
        /// <summary>
        /// redis 仓储
        /// </summary>
        private OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        private StaffLaXinReceiveAwardTaskRepository staffLaXinReceiveAwardTaskRep => RepositoryContainer.Resolve<StaffLaXinReceiveAwardTaskRepository>();
        private CustomUserSourceRepository customUserSourceRep => RepositoryContainer.Resolve<CustomUserSourceRepository>();
        #endregion

        /// <summary>
        /// 获取员工开单活动
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetStaffLaXinActInfoModel> GetStaffAct(GetStaffLaXinActInfoRequest request, long uid)
        {

            var act = staffLaXinActivityRep.GetOne(request.MallID, uid);
            var data = new GetStaffLaXinActInfoModel();
            if (act == null)
            {
                var config = staffLaXinActConfigRep.Get(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                data.BtnDesc = "抱歉，您暂无活动参与资格";
                data.CanInvite = false;
                data.ShareCount = config?.ShareQty ?? 0;
                data.RemainCount = config?.ShareQty ?? 0;
                return ResponseModel<GetStaffLaXinActInfoModel>.Success(data);
            }

            if (act.NoCertifcate)
            {
                //分布式锁
                bool lockedForce = OrderRep_Redis.LockeTake(uid, "staff_share_act", 1);
                if (!lockedForce)
                {
                    return ResponseModel<GetStaffLaXinActInfoModel>.Error(Code.CodeEnum.RepeatSubmit, "请勿重复操作");
                }
                return GetCertifcate(request.MallID, act);
            }
            data.ShareCount = act.ShareTotalQty;
            data.RemainCount = act.RemainShareQty;
            data.CanInvite = true;
            return ResponseModel<GetStaffLaXinActInfoModel>.Success(data);
        }

        /// <summary>
        /// 没有资格获取资格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        private ResponseModel<GetStaffLaXinActInfoModel> GetCertifcate(long mallID, StaffLaXinActivity act)
        {
            //查看活动是否还有库存若有库存，则给该用户添加库存
            var config = staffLaXinActConfigRep.FindOneAndUpdate(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.RemainQty > 0
            , x => x.Inc(t => t.RemainQty, -1).Set(t => t.UpdateTime, DateTime.Now));
            var dataInfo = new GetStaffLaXinActInfoModel();
            if (config != null)
            {
                act = staffLaXinActivityRep.FindOneAndUpdate(x => x.ID == act.ID && x.NoCertifcate, x => x
                 .Set(t => t.NoCertifcate, false)
                 .Set(t => t.ActConfigID, config.ID)
                 .Set(t => t.RemainShareQty, config.ShareQty)
                 .Set(t => t.ShareTotalQty, config.ShareQty)
                 .Set(t => t.UpdateTime, DateTime.Now));
                if (act == null)
                {
                    staffLaXinActConfigRep.FindOneAndUpdate(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal
                        , x => x.Inc(t => t.RemainQty, 1).Set(t => t.UpdateTime, DateTime.Now));
                    dataInfo.BtnDesc = "活动名额不足";
                    dataInfo.CanInvite = false;
                    dataInfo.ShareCount = config.ShareQty;
                    dataInfo.RemainCount = config.ShareQty;
                    return ResponseModel<GetStaffLaXinActInfoModel>.Error(Code.CodeEnum.Error, "活动名额不足");
                }
                customUserSourceRep.Insert(new Entity.Custom.CustomUserSource(mallID, act.UID,0,Enum.Custom.CustomSourceType.StaffOrder));
                dataInfo.ShareCount = config.ShareQty;
                dataInfo.RemainCount = config.ShareQty;
                dataInfo.CanInvite = true;
                return ResponseModel<GetStaffLaXinActInfoModel>.Success(dataInfo);
            }
            config = staffLaXinActConfigRep.Get(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            dataInfo.BtnDesc = "活动名额不足";
            dataInfo.CanInvite = false;
            dataInfo.ShareCount = config?.ShareQty??0;
            dataInfo.RemainCount = config?.ShareQty ?? 0;
            return ResponseModel<GetStaffLaXinActInfoModel>.Success(dataInfo);
        }

        /// <summary>
        /// 员工分享页面详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<StaffActShareInfoModel>> GetStaffShereInfo(StaffActShareInfoRequest request, long uid)
        {

            if (string.IsNullOrWhiteSpace(request.StaffCode) || request.MallID < 1000)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
            }
            var staffUid = UserInfoBusiness.GetInstance.GetUserNo(request.StaffCode);
            if (staffUid == 0)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
            }
            //分布式锁
            bool lockedForce = OrderRep_Redis.LockeTake(uid, "staff_share_user_receive", 1);
            if (!lockedForce)
            {
                return ResponseModel<StaffActShareInfoModel>.Error(Code.CodeEnum.RepeatSubmit, "请勿重复操作");
            }
            var act = staffLaXinActivityRep.GetOne(request.MallID, staffUid);
            if (act == null)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
            }
            try
            {
                await CustomerBindService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.CustomerBindRequest()
                {
                    ProjectID = request.MallID,
                    CustomerID = uid,
                    UserId = staffUid,
                }, request.MallID, uid.ToString());
            }
            catch (Exception ex)
            {
                return ResponseModel<StaffActShareInfoModel>.Error(Code.CodeEnum.Error, "接口异常，请重试");
            }
            //如果5分钟内绑定成功，则创建员工分享官 发展客户记录，但无领取资格
            //添加活动id
            var item = staffLaXinActItemRep.GetItem(request.MallID, uid);
            if (item == null && uid != staffUid)
            {
                ResponseModel<StaffLaXinActItem> res = SaveStaffLaXinActItem(act, request.MallID, staffUid, uid);
                if (res.Code != Code.CodeEnum.Success)
                {
                    return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
                }
                item = res.Data;
            }
            if (uid == staffUid)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
            }
            //判断是否已领
            if (item == null)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
            }

            if (item.ActID != act.ID)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉，您暂无活动参与资格"));
            }
            if (item.IsReceived)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(!item.IsReceived, "", item.IsReceived));
            }
            if (act.StartTime > DateTime.Now)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "活动尚未开始,敬请期待"));
            }
            if (act.EndTime < DateTime.Now)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉,活动已结束"));
            }
            if (act.RemainShareQty <= 0)
            {
                return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(false, "抱歉来晚了，奖励已被领光"));
            }
            return ResponseModel<StaffActShareInfoModel>.Success(new StaffActShareInfoModel(!item.IsReceived, "", item.IsReceived));

        }

        /// <summary>
        /// 保存参与记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="staffUid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private ResponseModel<StaffLaXinActItem> SaveStaffLaXinActItem(StaffLaXinActivity act, long mallID, long staffUid, long uid)
        {
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var drpBind = work.DrpCustomerBindRep.Get(x => x.UserID == staffUid && x.CustomerID == uid);
                    //5分钟内绑定
                    if (drpBind == null || drpBind.BindTime < DateTime.Now.AddMinutes(-5))
                    {
                        return ResponseModel<StaffLaXinActItem>.Success(null);
                    }
                    var user = UserBusiness.GetInstance.GetByUID(uid, mallID);
                    var entity = new StaffLaXinActItem();
                    entity.ActID = act.ID;
                    entity.UID = uid;
                    entity.CreatorID = uid;
                    entity.MallID = act.MallID;
                    entity.ParticipationTime = DateTime.Now;
                    entity.NickName = user.NickName;
                    entity.Mobile = user.Mobile;
                    staffLaXinActItemRep.Insert(entity, writeConcern: WriteConcern.Acknowledged);
                    staffLaXinActivityRep.FindOneAndUpdate(x => x.ID == act.ID, x => x
                              .Inc(t => t.SharedQty, 1).Set(t => t.UpdateTime, DateTime.Now));
                    return ResponseModel<StaffLaXinActItem>.Success(entity);
                }
            }
            catch (Exception ex)
            {
                return ResponseModel<StaffLaXinActItem>.Error(Code.CodeEnum.Error, "获取信息异常，请重试");
            }

        }

        /// <summary>
        /// 领取
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel Receive(StaffActShareInfoRequest request, long uid)
        {
            if (string.IsNullOrWhiteSpace(request.StaffCode) || request.MallID < 1000)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var staffUid = UserInfoBusiness.GetInstance.GetUserNo(request.StaffCode);
            if (staffUid == 0)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误,未查询到对应数据");
            }
            var act = staffLaXinActivityRep.GetOne(request.MallID, staffUid);
            if (act == null)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            if (uid == staffUid)
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您暂无活动参与资格");
            }
            //分布式锁
            bool lockedForce = OrderRep_Redis.LockeTake(uid, "staff_share_receive", 3);
            if (!lockedForce)
            {
                return ResponseModel.Error(Code.CodeEnum.RepeatSubmit, "领取中，请勿重复提交");
            }
            //校验用户绑定资格
            var actItem = staffLaXinActItemRep.GetItem(request.MallID, uid);
            if (actItem == null)
            {
                OrderRep_Redis.LockRelease(uid, "staff_share_receive");
                return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您暂无活动参与资格");
            }
            if (actItem.ActID != act.ID)
            {
                OrderRep_Redis.LockRelease(uid, "staff_share_receive");
                return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您暂无活动参与资格");
            }
            if (actItem.IsReceived)
            {
                OrderRep_Redis.LockRelease(uid, "staff_share_receive");
                return ResponseModel.Error(Code.CodeEnum.RepeatSubmit, "已领取，请勿重复领取");
            }
            var staffLaXin = staffLaXinActivityRep.FindOneAndUpdate(x => x.ID == act.ID
            && x.RemainShareQty > 0, x => x
            .Inc(t => t.RemainShareQty, -1).Set(t => t.UpdateTime, DateTime.Now));
            if (staffLaXin == null)
            {
                OrderRep_Redis.LockRelease(uid, "staff_share_receive");
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "抱歉来晚了，奖励已被领光");
            }
            //更新领取状态
            staffLaXinActItemRep.UpdateOne(x => x.ID == actItem.ID, x => x.Set(t => t.IsReceived, true)
              .Set(t => t.ReceivedTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now));
            //判断任务是否结束
            staffLaXinActivityRep.UpdateOne(x => x.ID == act.ID && !x.IsCompleted && x.RemainShareQty <= 0
            , x => x.Set(t => t.CompletedTime, DateTime.Now).Set(t => t.IsCompleted, true).Set(t => t.UpdateTime, DateTime.Now));
            //添加消息推送任务
            staffLaXinReceiveAwardTaskRep.Insert(new StaffLaXinReceiveAwardTask(request.MallID, uid, actItem.NickName, actItem.Mobile));
            customUserSourceRep.Insert(new Entity.Custom.CustomUserSource(request.MallID, uid, 0, Enum.Custom.CustomSourceType.LaXinAct));
            OrderRep_Redis.LockRelease(uid, "staff_share_receive");
            return ResponseModel.Success("领取成功");
        }
    }
}
