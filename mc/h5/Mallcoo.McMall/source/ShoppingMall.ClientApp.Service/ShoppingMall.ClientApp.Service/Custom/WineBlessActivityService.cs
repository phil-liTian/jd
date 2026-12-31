using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Repository;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.EF.YOD;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response;
using ShoppingMall.Code;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 酉无忌送祝福活动service
    /// </summary>
    public partial class WineBlessActivityService
    {
        #region GetInstance

        private static Lazy<WineBlessActivityService> _instance = new Lazy<WineBlessActivityService>(() => new WineBlessActivityService());
        public static WineBlessActivityService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private WineBlessActivityService() { }

        #endregion

        #region 仓储
        /// <summary>
        /// redis锁 仓储实例
        /// </summary>
        private OrderRepository_Redis orderRedis => RepositoryContainer.Resolve<OrderRepository_Redis>();
        private WineBlessActivityRepository wineBlessActRep => RepositoryContainer.Resolve<WineBlessActivityRepository>();
        private WineBlessActConfigRepository wineBlessActConfigRep => RepositoryContainer.Resolve<WineBlessActConfigRepository>();
        private WineBlessActivityDetailsRepository wineBlessActDetailsRep => RepositoryContainer.Resolve<WineBlessActivityDetailsRepository>();
        private WineBlessContentTempRepository wineBlessContentTempRep => RepositoryContainer.Resolve<WineBlessContentTempRepository>();
        /// <summary>
        /// 送祝福活动被接受任务表仓储
        /// </summary>
        private WineBlessAcceptTaskRepository wineBlessAcceptTaskRep => RepositoryContainer.Resolve<WineBlessAcceptTaskRepository>();
        /// <summary>
        /// 送祝福活动送券任务表仓储
        /// </summary>
        private WineBlessCouponTaskRepository wineBlessCouponTaskRep => RepositoryContainer.Resolve<WineBlessCouponTaskRepository>();
        private WineBlessActUserLimitRepository wineBlessActUserLimitRep => RepositoryContainer.Resolve<WineBlessActUserLimitRepository>();
        private WineBlessRepository_Redis wineBlessRedis => RepositoryContainer.Resolve<WineBlessRepository_Redis>();
        #endregion


        #region 查询送祝福活动配置
        /// <summary>
        /// 送祝福活动配置查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetBlessActConfigSModel> GetBlessActConfig(GetBlessActConfigRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<GetBlessActConfigSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            //查询活动配置
            var configRes = GetCurrentRecentlyActConfig(request.MallID);
            if (configRes.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<GetBlessActConfigSModel>() { Code = configRes.Code, Message = configRes.Message };
            }

            WineBlessActConfig config = configRes.Data;

            ResponseModel<GetBlessActConfigSModel> res = new ResponseModel<GetBlessActConfigSModel>();
            GetBlessActConfigSModel model = new GetBlessActConfigSModel();
            res.Data = model;

            model.RoundNo = config.RoundNo;
            model.UserLimitCount = config.UserLimitCount;
            model.ActStartTime = config.ActStartTime;
            model.ActEndTime = config.ActEndTime;

            //查询祝福模板
            List<WineBlessContentTemp> contentTempList = wineBlessContentTempRep.GetList(request.MallID, config.RoundNo);
            if (contentTempList != null && contentTempList.Count > 0)
            {
                model.BlessMsgLit = contentTempList.Select(t => t.BlessMsg).ToList();
            }

            return res;
        }


        /// <summary>
        /// 查询最接近当前时间的活动配置，优先返回当前时间以后的配置。
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private ResponseModel<WineBlessActConfig> GetCurrentRecentlyActConfig(long mallID)
        {
            ResponseModel<WineBlessActConfig> res = new ResponseModel<WineBlessActConfig>();
            WineBlessActConfig config = wineBlessActConfigRep.GetEffectActConfig(mallID);
            if (config != null)
            {
                res.Data = config;
                return res;
            }

            List<WineBlessActConfig> list = wineBlessActConfigRep.GetListByMallID(mallID);
            if (list == null || list.Count == 0)
            {
                res.Code = Code.CodeEnum.ActConfig_NotExist;
                res.Message = "暂无活动";
                return res;
            }

            if (list.Exists(t => t.ActStartTime > DateTime.Now))
            {
                res.Code = Code.CodeEnum.ActConfig_NotStart;
                res.Message = "活动未开始";
                return res;
            }

            if (list.Exists(t => t.ActEndTime < DateTime.Now))
            {
                res.Code = Code.CodeEnum.ActConfig_Finished;
                res.Message = "活动已结束";
                return res;
            }

            return res;
        }
        #endregion

        #region 送出祝福
        /// <summary>
        /// 送出祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<SendBlessSModel> SendBless(SendBlessRequest request, long uid)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.NickName)
                || string.IsNullOrWhiteSpace(request.BlessMsg) || string.IsNullOrWhiteSpace(request.AcceptNickName))
            {
                return new ResponseModel<SendBlessSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineBlessActConfig config = wineBlessActConfigRep.GetEffectActConfig(request.MallID);
            if (config == null)
            {
                return new ResponseModel<SendBlessSModel>() { Code = Code.CodeEnum.ActConfig_NotExist, Message = "当前没有生效的活动" };
            }

            //获取当前用户对应的昵称和头像等基本信息
            var getUserResponse = GetUserInfo(request.MallID, uid);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel<SendBlessSModel>() { Code = (Code.CodeEnum)getUserResponse.Code, Message = getUserResponse.Message };
            }
            if (getUserResponse.Data == null)
            {
                return new ResponseModel<SendBlessSModel>() { Code = Code.CodeEnum.Error, Message = "未获取到对应用户信息" };
            }

            #region 分布式锁
            bool locke = orderRedis.LockeTake_SendBless(uid);
            if (!locke)
            {
                return new ResponseModel<SendBlessSModel>() { Code = Code.CodeEnum.RepeatSubmit, Message = "正在提交数据，请勿重复操作" };
            }
            #endregion

            //提交祝福送出记录
            var res = SendCore(request, config, uid, getUserResponse.Data);

            return res;
        }

        /// <summary>
        /// 确认送出祝福
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel SendBlessConfirm(SendBlessConfirmRequest request, long uid)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.BlessCode))
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineBlessActivityDetails detail = wineBlessActDetailsRep.GetByBlessCode(request.MallID, request.BlessCode);
            if (detail == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ActDetail_NotExist, Message = "祝福不存在，请查检参数" };
            }
            //无需重复确认送出祝福
            if (detail.Status == Status.Normal)
            {
                return new ResponseModel();
            }

            //查询活动配置
            var configRes = GetActConfig(request.MallID, detail.ActConfigRoundNo);
            if (configRes.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel() { Code = configRes.Code, Message = configRes.Message };
            }
            WineBlessActConfig config = configRes.Data;

            //获取当前用户对应的昵称和头像等基本信息
            var getUserResponse = GetUserInfo(request.MallID, uid);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel() { Code = (Code.CodeEnum)getUserResponse.Code, Message = getUserResponse.Message };
            }
            if (getUserResponse.Data == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.Error, Message = "未获取到对应用户信息" };
            }

            //更新状态，启用祝福送出记录
            detail = wineBlessActDetailsRep.Enable(detail.ID);
            if (detail == null)
            {
                return new ResponseModel();
            }
            //更新最后发出祝福时间
            wineBlessActRep.UpdateLastTime(request.MallID, detail.ActConfigRoundNo, uid, DateTime.Now);

            ResponseModel res = new ResponseModel();
            return res;
        }

        /// <summary>
        /// 送祝福核心逻辑
        /// </summary>
        /// <param name="request"></param>
        /// <param name="config"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private ResponseModel<SendBlessSModel> SendCore(SendBlessRequest request, WineBlessActConfig config, long uid, Mc.ClientUser.Service.ContractModel.UserCModel userModel)
        {
            DrpUser user = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                user = work.DrpUserRep.Get(t => t.UID == uid && t.Status == 1);
            }

            bool isDistributor = user != null && user.Type == Enum.Custom.DrpUserType.Distributor;

            var wineBlessAct = wineBlessActRep.GetByUID(request.MallID, config.RoundNo, uid);
            if (wineBlessAct == null)
            {
                WineBlessActivity entity = new WineBlessActivity();
                entity.MallID = request.MallID;
                entity.UID = uid;
                entity.NickName = request.NickName;
                entity.HeadImg = userModel.Avatar;
                entity.FirstTime = DateTime.Now;
                entity.LastTime = DateTime.Now;
                entity.ActConfigID = config.ID;
                entity.ActConfigRoundNo = config.RoundNo;
                entity.IsDistributor = isDistributor;
                entity.Mobile = userModel.Mobile;

                //查询当前用户获得券数量（有可能该用户先领取别人的祝福，再发送自己的祝福）
                var couponLimit = wineBlessActUserLimitRep.GetByUser(entity.MallID, entity.ActConfigRoundNo, entity.Mobile);
                entity.GetCouponSum = couponLimit == null ? 0 : couponLimit.Count;

                wineBlessActRep.Insert(entity);
            }
            else
            {
                wineBlessActRep.UpdateSendUserInfo(wineBlessAct.ID, request.NickName, userModel.Avatar, isDistributor);
            }

            WineBlessActivityDetails detail = new WineBlessActivityDetails();
            detail.MallID = request.MallID;
            detail.UID = uid;
            detail.NickName = request.NickName;
            detail.UserName = userModel.UserName;
            detail.HeadImg = userModel.Avatar;
            detail.Mobile = userModel.Mobile;
            detail.IsDistributor = isDistributor;
            detail.FirstTime = DateTime.Now;
            detail.BlessMsg = request.BlessMsg;
            detail.ActConfigID = config.ID;
            detail.ActConfigRoundNo = config.RoundNo;
            detail.IsGetCoupon = false;
            detail.AcceptNickName = request.AcceptNickName;
            detail.Status = Status.Freezed;
            wineBlessActDetailsRep.Insert(detail);

            return new ResponseModel<SendBlessSModel>() { Data = new SendBlessSModel() { BlessCode = detail.BlessCode } };
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private static Mc.ClientUser.Service.ContractModel.UserGetResponse GetUserInfo(long mallID, long userID)
        {
            var getUserRequest = new Mc.ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = mallID,
                UID = userID
            };
            return Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(getUserRequest);
        }
        #endregion
        #region 查询祝福
        /// <summary>
        /// 查询祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetBlessSModel> GetBless(GetBlessRequest request, long uid)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.BlessCode))
            {
                return new ResponseModel<GetBlessSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            ResponseModel<GetBlessSModel> res = new ResponseModel<GetBlessSModel>();
            GetBlessSModel model = new GetBlessSModel();
            res.Data = model;

            WineBlessActivityDetails detail = wineBlessActDetailsRep.GetByBlessCode(request.MallID, request.BlessCode);
            if (detail == null)
            {
                return new ResponseModel<GetBlessSModel>() { Code = Code.CodeEnum.ActDetail_NotExist, Message = "祝福不存在，请查检参数" };
            }

            model.BlessCode = detail.BlessCode;
            model.MallID = detail.MallID;
            model.UID = detail.UID;
            model.NickName = detail.NickName;
            model.HeadImg = detail.HeadImg;
            model.AcceptNickName = detail.AcceptNickName;
            model.BlessMsg = detail.BlessMsg;
            model.IsAccetpBless = detail.IsAccetpBless;
            model.IsMyselfAceepted = detail.IsAccetpBless && detail.AcceptUID == uid;

            return res;
        }
        #endregion

        #region 收下祝福
        /// <summary>
        /// 收下祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<AcceptdBlessSModel> AcceptdBless(AcceptdBlessRequest request, long uid)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.BlessCode))
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineBlessActivityDetails detail = wineBlessActDetailsRep.GetByBlessCode(request.MallID, request.BlessCode);
            if (detail == null)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.ActDetail_NotExist, Message = "祝福不存在，请查检参数" };
            }
            if (detail.UID == uid)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.ActDetail_UID_NOT_SAME, Message = "不能收下自己发出的祝福" };
            }

            //查询活动配置
            var configRes = GetActConfig(request.MallID, detail.ActConfigRoundNo);
            if (configRes.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = configRes.Code, Message = configRes.Message };
            }
            WineBlessActConfig config = configRes.Data;

            //获取当前用户对应的昵称和头像等基本信息
            var getUserResponse = GetUserInfo(request.MallID, uid);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = (Code.CodeEnum)getUserResponse.Code, Message = getUserResponse.Message };
            }
            if (getUserResponse.Data == null)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.Error, Message = "未获取到对应用户信息" };
            }

            #region 分布式锁
            bool locke = orderRedis.LockeTake_AcceptdBless(request.BlessCode);
            if (!locke)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.RepeatSubmit, Message = "正在提交数据，请勿重复操作" };
            }
            #endregion

            //重新查询祝福信息，防止已被其他人收下，导致重复领取。
            detail = wineBlessActDetailsRep.GetByBlessCode(request.MallID, request.BlessCode);
            if (detail.IsAccetpBless)
            {
                AcceptdBlessSModel smodel = new AcceptdBlessSModel();
                smodel.IsMyselfAceepted = detail.AcceptUID == uid;
                return new ResponseModel<AcceptdBlessSModel>() { Data = smodel, Code = Code.CodeEnum.ActDetail_ALREADY_Accept, Message = "当前祝福已被其他人领走了" };
            }

            //是否已经收过该发起人发出的祝福
            bool isAccepted = wineBlessActDetailsRep.Exists(request.MallID, detail.ActConfigRoundNo, detail.UID, uid);
            if (isAccepted)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.ActDetail_Repeat_Accept, Message = "你已经接收过TA的祝福啦" };
            }

            #region 祝福接收人：更新祝福收下时间，是否获得券
            var actUserLimit = wineBlessActUserLimitRep.AddGetCount(request.MallID, config.RoundNo, getUserResponse.Data.Mobile, config.UserLimitCount);
            //是否获得券
            bool isGetCoupon = actUserLimit != null;

            //更新祝福详情表收祝福人信息
            detail = wineBlessActDetailsRep.UpdateAcceptInfo(detail.ID, uid, getUserResponse.Data.NickName, getUserResponse.Data.Avatar, getUserResponse.Data.Mobile, isGetCoupon);
            if (detail == null)
            {
                return new ResponseModel<AcceptdBlessSModel>() { Code = Code.CodeEnum.ActDetail_ALREADY_Accept, Message = "当前祝福已被其他人领走了" };
            }

            if (isGetCoupon)
            {
                wineBlessActRep.UpdateCouponCount(request.MallID, detail.ActConfigRoundNo, uid, actUserLimit.Count);
                //插入送券任务
                InsertCouponTask(request.MallID, detail.ID, DateTime.Now, uid);
            }
            #endregion

            #region 祝福发起人：更新发出的祝福被收下的时间，是否获得券
            //更新祝福最后收下时间
            wineBlessActRep.UpdateAcceptInfo(request.MallID, detail.ActConfigRoundNo, detail.UID);

            var actUserLimitSend = wineBlessActUserLimitRep.AddGetCount(request.MallID, config.RoundNo, detail.Mobile, config.UserLimitCount);
            //是否获得券
            bool isGetCouponSend = actUserLimitSend != null;
            if (isGetCouponSend)
            {
                wineBlessActDetailsRep.UpdateGetCoupon(detail.ID);
                //更新券数量
                wineBlessActRep.UpdateCouponCount(request.MallID, detail.ActConfigRoundNo, detail.UID, actUserLimitSend.Count);
                //插入送券任务
                InsertCouponTask(request.MallID, detail.ID, DateTime.Now, detail.UID);
            }
            #endregion

            //插入排名任务
            InsertAcceptTask(request.MallID, config.ID, detail.UID);

            ResponseModel<AcceptdBlessSModel> res = new ResponseModel<AcceptdBlessSModel>();
            AcceptdBlessSModel model = new AcceptdBlessSModel();
            model.IsLimit = !isGetCoupon;
            res.Data = model;

            return res;
        }

        /// <summary>
        /// 插入送券任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actDetailID"></param>
        /// <param name="acceptTime"></param>
        /// <param name="uid"></param>
        private void InsertCouponTask(long mallID, string actDetailID, DateTime acceptTime, long uid)
        {
            WineBlessCouponTask task = new WineBlessCouponTask();
            task.MallID = mallID;
            task.WaBlessActDetailID = actDetailID;
            task.FirstAcceptTime = acceptTime;
            task.UID = uid;
            task.CreateTime = DateTime.Now;
            wineBlessCouponTaskRep.Insert(task);
        }

        /// <summary>
        /// 插入排名任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actConfigID"></param>
        /// <param name="uid"></param>
        private void InsertAcceptTask(long mallID, long actConfigID, long uid)
        {
            WineBlessAcceptTask acceptTask = new WineBlessAcceptTask();
            acceptTask.MallID = mallID;
            acceptTask.UID = uid;
            acceptTask.ActConfigID = actConfigID;
            acceptTask.CreateTime = DateTime.Now;
            wineBlessAcceptTaskRep.Insert(acceptTask);
        }

        /// <summary>
        /// 查询有效的活动期数配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="roundNo"></param>
        /// <returns></returns>
        private ResponseModel<WineBlessActConfig> GetActConfig(long mallID, string roundNo)
        {
            WineBlessActConfig config = wineBlessActConfigRep.GetByRoundNo(mallID, roundNo);
            if (config == null)
            {
                return new ResponseModel<WineBlessActConfig>() { Code = Code.CodeEnum.ActConfig_NotExist, Message = "当前活动不存在" };
            }
            if (config.ActStartTime > DateTime.Now)
            {
                return new ResponseModel<WineBlessActConfig>() { Code = Code.CodeEnum.ActConfig_NotExist, Message = "活动未开始" };
            }
            if (config.ActEndTime < DateTime.Now)
            {
                return new ResponseModel<WineBlessActConfig>() { Code = Code.CodeEnum.ActConfig_NotExist, Message = "活动已结束" };
            }

            return new ResponseModel<WineBlessActConfig>() { Data = config };
        }
        #endregion
        #region 我的祝福
        /// <summary>
        /// 我的祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<MyBlessSModel>> MyBless(MyBlessRequest request, long uid)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<List<MyBlessSModel>>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            //查询活动期数
            WineBlessActConfig config = wineBlessActConfigRep.GetEffectOrLastActConfig(request.MallID);
            if (config == null)
            {
                return new ResponseModel<List<MyBlessSModel>>();
            }

            //查询列表
            List<WineBlessActivityDetails> list = wineBlessActDetailsRep.GetPageList(request.MallID, config.RoundNo, uid, request.MyBlessType, request.PI, request.PS);

            //组装
            List<MyBlessSModel> models = new List<MyBlessSModel>();
            foreach (WineBlessActivityDetails item in list)
            {
                MyBlessSModel model = new MyBlessSModel();
                model.BlessCode = item.BlessCode;
                model.MallID = item.MallID;
                model.UID = request.MyBlessType == MyBlessType.Send ? item.AcceptUID : item.UID;
                model.NickName = request.MyBlessType == MyBlessType.Send ? item.AcceptNickName : item.NickName;
                model.HeadImg = request.MyBlessType == MyBlessType.Send ? item.AcceptHeadImg : item.HeadImg;
                model.BlessMsg = item.BlessMsg;
                model.IsAcceptBless = item.IsAccetpBless;
                model.AcceptTime = item.FirstAcceptTime;
                model.IsGetCoupon = request.MyBlessType == MyBlessType.Send ? item.IsGetCoupon : item.IsAcceptBless;
                model.IsActFinished = config.ActEndTime < DateTime.Now;

                models.Add(model);
            }

            ResponseModel<List<MyBlessSModel>> res = new ResponseModel<List<MyBlessSModel>>();
            res.Data = models;
            return res;
        }
        #endregion
        #region 祝福榜单
        /// <summary>
        /// 祝福榜单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<BlessRankSModel>> BlessRank(BlessRankRequest request)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<List<BlessRankSModel>>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineBlessActConfig config = wineBlessActConfigRep.GetEffectOrLastActConfig(request.MallID);
            if (config == null)
            {
                return new ResponseModel<List<BlessRankSModel>>();
            }

            //查询榜单前50的UID
            List<long> uids = wineBlessRedis.GetBlessSortedSetRankDesc(config.ID);

            //查询列表
            List<WineBlessActivity> list = wineBlessActRep.GetInUIDList(request.MallID, config.RoundNo, uids);

            //组装
            List<BlessRankSModel> models = new List<BlessRankSModel>();
            foreach (var item in list)
            {
                BlessRankSModel model = new BlessRankSModel();
                model.MallID = item.MallID;
                model.LastAcceptTime = item.LastAcceptTime;
                model.AcceptSum = item.AcceptSum;
                model.BlessSortNum = uids.FindIndex(id => id == item.UID) + 1;
                model.NickName = item.NickName;
                model.HeadImg = item.HeadImg;
                models.Add(model);
            }
            models.Sort((x, y) => x.BlessSortNum.CompareTo(y.BlessSortNum));

            ResponseModel<List<BlessRankSModel>> res = new ResponseModel<List<BlessRankSModel>>();
            res.Data = models;
            return res;
        }
        #endregion

        #region 我的榜单排名
        /// <summary>
        /// 我的榜单排名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<MyBlessRankSModel> MyBlessRank(MyBlessRankRequest request, long uid)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<MyBlessRankSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineBlessActConfig config = wineBlessActConfigRep.GetEffectOrLastActConfig(request.MallID);
            if (config == null)
            {
                return new ResponseModel<MyBlessRankSModel>();
            }

            ResponseModel<MyBlessRankSModel> res = new ResponseModel<MyBlessRankSModel>();
            res.Data = new MyBlessRankSModel();

            WineBlessActivity activity = wineBlessActRep.GetByUID(request.MallID, config.RoundNo, uid);
            if (activity == null)
            {
                DrpUser user = null;
                using (UnitOfWork work = new UnitOfWork())
                {
                    user = work.DrpUserRep.Get(t => t.UID == uid && t.Status == 1);
                }

                bool isDistributor = user != null && user.Type == DrpUserType.Distributor;
                res.Data.MallID = request.MallID;
                res.Data.IsDistributor = isDistributor;
                return res;
            }

            try
            {
                long blessSortNum = wineBlessRedis.GetBlessSortedSetRank(activity.ActConfigID, activity.UID);
                activity.BlessSortNum = blessSortNum.TryInt();
            }
            catch (Exception)
            {
            }

            res.Data = ModelConverter.ConvertObject<WineBlessActivity, MyBlessRankSModel>(activity);
            return res;
        }
        #endregion
    }
}
