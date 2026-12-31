using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineAct;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Response;
using ShoppingMall.Code;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 三五好友组局service
    /// </summary>
    public class WineActivityService
    {
        #region GetInstance

        private static Lazy<WineActivityService> _instance = new Lazy<WineActivityService>(() => new WineActivityService());
        public static WineActivityService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private WineActivityService() { }

        #endregion

        #region 仓储
        /// <summary>
        /// redis锁 仓储实例
        /// </summary>
        private OrderRepository_Redis orderRedis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 酒局活动仓储实例
        /// </summary>
        private WineActivityRepository wineActivityRep => RepositoryContainer.Resolve<WineActivityRepository>();

        /// <summary>
        /// 酒局活动参与人 仓储实例
        /// </summary>
        private WineActParticipantRepository wineActParticipantRep => RepositoryContainer.Resolve<WineActParticipantRepository>();

        /// <summary>
        /// 酒局活动合成后消息通知任务表 仓储实例
        /// </summary>
        private WineActComposedInformTaskRepository wineActComposedInformTaskRep => RepositoryContainer.Resolve<WineActComposedInformTaskRepository>();

        /// <summary>
        /// 酒局配置 仓储实例
        /// </summary>
        private WineActConfigRepository wineActConfigRep => RepositoryContainer.Resolve<WineActConfigRepository>();

        /// <summary>
        /// 用户创建酒局数量限制 仓储
        /// </summary>
        private WineActivityUserLimitRepository wineActivityUserLimitRep => RepositoryContainer.Resolve<WineActivityUserLimitRepository>();
        #endregion

        #region 我来组局
        /// <summary>
        /// 我来组局
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel<WineActivitySModel> WineSubmit(WineSubmitRequest request, long userID)
        {
            //基础参数校验
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.NickName) || request.ActivityTime == DateTime.MinValue
                 || request.ProvinceID <= 0 || string.IsNullOrWhiteSpace(request.Province) || request.CityID <= 0 || string.IsNullOrWhiteSpace(request.City))
            {
                return new ResponseModel<WineActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            #region 分布式锁
            bool locke = orderRedis.LockeTake_WineActivity(userID);
            if (!locke)
            {
                return new ResponseModel<WineActivitySModel>() { Code = Code.CodeEnum.RepeatSubmit, Message = "正在提交数据，请勿重复操作" };
            }
            #endregion

            //验证是否可创建酒局
            ResponseModel<WineActConfig> canCreateNewResponse = CanCreateAct(request.MallID, userID);
            if (canCreateNewResponse.Code != Code.CodeEnum.Success)
            {
                //解除分布式锁
                orderRedis.LockRelease_WineActivity(userID);
                return new ResponseModel<WineActivitySModel>() { Code = canCreateNewResponse.Code, Message = canCreateNewResponse.Message };
            }

            //获取当前正在进行的酒局
            WineActivity wineAct = wineActivityRep.GetProgress(userID, request.MallID, canCreateNewResponse.Data.RoundNo);
            if (wineAct != null)
            {
                return new ResponseModel<WineActivitySModel>() { Code = Code.CodeEnum.RepeatSubmit, Message = "有正在进行中的酒局，无法再组局", Data = Mc.Util.ModelConverter.ConvertObject<WineActivity, WineActivitySModel>(wineAct) };
            }

            //创建新酒局
            ResponseModel<WineActivitySModel> createNewWineResponse = CreateNewWine(request, userID, canCreateNewResponse.Data);

            return createNewWineResponse;
        }

        /// <summary>
        /// 创建新酒局
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="actConfig"></param>
        /// <returns></returns>
        private ResponseModel<WineActivitySModel> CreateNewWine(WineSubmitRequest request, long userID, WineActConfig actConfig)
        {
            //获取当前用户对应的昵称和头像等基本信息
            var getUserResponse = GetUserInfo(request.MallID, userID);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel<WineActivitySModel>() { Code = (Code.CodeEnum)getUserResponse.Code, Message = getUserResponse.Message };
            }
            if (getUserResponse.Data == null)
            {
                return new ResponseModel<WineActivitySModel>() { Code = Code.CodeEnum.Error, Message = "未获取到对应用户信息" };
            }

            //更新用户昵称（放在查询用户下面是怕查询用户有问题，所以先查再更新）
            ResponseModel postUserResponse = UpdateUserNickName(request.MallID, request.NickName, getUserResponse.Data.NickName, userID);
            if (postUserResponse.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<WineActivitySModel>() { Code = postUserResponse.Code, Message = postUserResponse.Message };
            }

            WineActivity wineAct = new WineActivity()
            {
                ActivityTime = request.ActivityTime,
                ParticipantCount = 0,
                ActStatus = Enum.Custom.WineActivityStatus.InProgress,
                MallID = request.MallID,
                UID = userID,
                NickName = request.NickName,
                HeadImg = getUserResponse.Data.Avatar,
                Mobile = getUserResponse.Data.Mobile,
                ProvinceID = request.ProvinceID,
                Province = request.Province,
                CityID = request.CityID,
                City = request.City,
                ComposedAnimate = false,
                ActNo = actConfig.RoundNo,
                Status = Mc.Mall.Enum.Status.Normal,
            };
            wineAct.CreatorID = wineAct.UpdatorID = userID;
            wineAct.Creator = wineAct.Updator = wineAct.NickName;
            wineAct.CreateTime = wineAct.UpdateTime = DateTime.Now;

            wineActivityRep.Add(wineAct);

            WineActivitySModel model = Mc.Util.ModelConverter.ConvertObject<WineActivity, WineActivitySModel>(wineAct);
            model.Name = "酒局";
            model.IsMyWine = true;



            return new ResponseModel<WineActivitySModel>() { Data = model };
        }


        /// <summary>
        /// 修改用户昵称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="nickName">用户昵称</param>
        /// <param name="oldNickName">老的用户昵称</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private ResponseModel UpdateUserNickName(long mallID, string nickName, string oldNickName, long userID)
        {
            //如果新老名字一样，则无需修改
            if (nickName == oldNickName)
            {
                return new ResponseModel();
            }

            var postUserRequest = new Mc.ClientUser.Service.ContractModel.UserPostRequestV2()
            {
                UserPostCModel = new Mc.ClientUser.Service.ContractModel.UserPostCModel()
                {
                    ID = userID,
                    MallID = mallID,
                    NickName = nickName
                }
            };
            var postUserResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserV2(postUserRequest);
            return new ResponseModel() { Code = (Code.CodeEnum)postUserResponse.Code, Message = postUserResponse.Message };
        }
        #endregion

        #region 点亮酒杯
        /// <summary>
        /// 点亮酒杯
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel LightenWineGlass(LightenWineGlassRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || request.WaID <= 0 || string.IsNullOrWhiteSpace(request.NickName))
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            //验证酒局总数量是否达到上限
            ResponseModel<WineActConfig> canLightenResponse = CanLighten(request.MallID);
            if (canLightenResponse.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel() { Code = canLightenResponse.Code, Message = canLightenResponse.Message };
            }

            //对应酒局校验
            WineActivity wineActivity = wineActivityRep.GetByID(request.WaID, request.MallID, canLightenResponse.Data.RoundNo);
            if (wineActivity == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.SomeIsNull, Message = "未找到对应酒局" };
            }
            if (wineActivity.UID == userID)
            {
                return new ResponseModel() { Code = Code.CodeEnum.Error, Message = "您不能点亮自己组的酒局" };
            }

            #region 分布式锁
            bool locke = orderRedis.LockeTake_LightenWineGlass(userID);
            if (!locke)
            {
                return new ResponseModel() { Code = Code.CodeEnum.RepeatSubmit, Message = "正在提交数据，请勿重复操作" };
            }
            #endregion

            //校验当前用户是否已经参与过点亮酒杯活动
            WineActParticipant wineActParticipant = wineActParticipantRep.GetByUser(request.MallID, userID);
            if (wineActParticipant != null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.Already_LightenWineGlass, Message = "您已经点亮过酒杯，无法再次点亮" };
            }

            //提交点亮数据
            ResponseModel lightenSumitResponse = LightenSumit(request, userID);
            if (lightenSumitResponse.Code != Code.CodeEnum.Success)
            {
                return lightenSumitResponse;
            }

            //合成酒瓶
            Composed(wineActivity);

            return lightenSumitResponse;
        }

        /// <summary>
        /// 提交点亮数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private ResponseModel LightenSumit(LightenWineGlassRequest request, long userID)
        {
            //获取当前用户对应的昵称和头像等基本信息
            var getUserResponse = GetUserInfo(request.MallID, userID);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel() { Code = (Code.CodeEnum)getUserResponse.Code, Message = getUserResponse.Message };
            }
            if (getUserResponse.Data == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.Error, Message = "未获取到对应用户信息" };
            }

            //更新用户昵称（放在查询用户下面是怕查询用户有问题，所以先查再更新）
            ResponseModel postUserResponse = UpdateUserNickName(request.MallID, request.NickName, getUserResponse.Data.NickName, userID);
            if (postUserResponse.Code != Code.CodeEnum.Success)
            {
                return postUserResponse;
            }

            //记录点亮数据
            WineActParticipant wineActParticipant = new WineActParticipant()
            {
                WaID = request.WaID,
                MallID = request.MallID,
                UID = userID,
                NickName = request.NickName,
                HeadImg = getUserResponse.Data.Avatar,
                Mobile = getUserResponse.Data.Mobile
            };
            wineActParticipant.CreatorID = wineActParticipant.UpdatorID = userID;
            wineActParticipant.Creator = wineActParticipant.Updator = wineActParticipant.NickName;
            wineActParticipant.CreateTime = wineActParticipant.UpdateTime = DateTime.Now;

            try
            {
                wineActParticipantRep.Add(wineActParticipant);
            }
            catch
            {
                return new ResponseModel() { Code = Code.CodeEnum.Already_LightenWineGlass, Message = "您已经点亮过酒杯，无法再次点亮" };
            }

            return new ResponseModel();
        }

        /// <summary>
        /// 合成酒瓶
        /// </summary>
        /// <param name="wineActivity"></param>
        private void Composed(WineActivity wineActivity)
        {
            //往对应活动中添加参与数量
            WineActivity incWineAct = wineActivityRep.IncCount(wineActivity.ID);
            if (incWineAct.ActStatus != Enum.Custom.WineActivityStatus.InProgress || incWineAct.ParticipantCount < YOSInstance.PARTICIPANT_COMPOSED_COUNT)
            {
                return;
            }

            //合成酒瓶前需要做剩余库存校验
            WineActConfig wineActConfig = wineActConfigRep.DeductStore(wineActivity.MallID);
            if (wineActConfig == null)
            {
                //表示当前已经没有剩余库存了
                return;
            }

            //新增用户已完成的酒局数量
            WineActivityUserLimit userLimit = wineActivityUserLimitRep.AddGetCount(wineActivity.MallID, wineActivity.UID, wineActivity.Mobile);

            //合成酒瓶
            WineActivity composedWineAct = wineActivityRep.Composed(wineActivity.ID);
            if (composedWineAct == null)
            {
                //未成功合成，则退还占用库存
                wineActConfigRep.RestoreStore(wineActConfig.ID);
                //退还酒局数量
                wineActivityUserLimitRep.ReduceGetCount(userLimit.ID);
            }
        }

        /// <summary>
        /// 添加发券任务
        /// </summary>
        /// <param name="wineAct">酒局活动</param>
        private void AddSendCouponTask(WineActivity wineAct)
        {
            //推送消息，给组局人发送奖励
            WineActComposedInformTask task = new WineActComposedInformTask()
            {
                MallID = wineAct.MallID,
                UID = wineAct.UID,
                WaID = wineAct.ID,
                Count = 0,
                IsSuccess = false,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            wineActComposedInformTaskRep.Add(task);
        }
        #endregion

        #region 获取组局首页配置
        /// <summary>
        /// 获获取组局首页配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID">当前用户ID</param>
        /// <returns></returns>
        public ResponseModel<WineActConfigSModel> GetWineActConfig(GetWineActConfigRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<WineActConfigSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineActConfigSModel model = new WineActConfigSModel()
            {
                NowTime = DateTime.Now,
                ParticipantComposedCount = YOSInstance.PARTICIPANT_COMPOSED_COUNT,
                ActStatus = 1 //默认没有活动
            };

            //当前用户是否可创建酒局
            ResponseModel<WineActConfig> canCreateNewResponse = CanCreateAct(request.MallID, userID);
            model.CanCreateAct = canCreateNewResponse.Code == Code.CodeEnum.Success;

            WineActConfig wineActConfig = canCreateNewResponse.Data;

            if (wineActConfig != null)
            {
                model.StoreCount = wineActConfig.StoreCount;
                model.StoreOverCount = wineActConfig.StoreOverCount;
                model.UserLimitCount = wineActConfig.UserLimitCount;
                model.ActStartTime = wineActConfig.ActStartTime;
                model.ActEndTime = wineActConfig.ActEndTime;
                //有库存，活动就可用
                model.IsEnable = wineActConfig.StoreOverCount > 0;
                //处理活动状态
                HandleActStatus(model);
            }

            //获取当前用户的昵称，用于前端业务逻辑处理
            if (userID > 0)
            {
                model.NickName = GetNickName(request.MallID, userID);
            }

            return new ResponseModel<WineActConfigSModel>() { Data = model };
        }

        /// <summary>
        /// 处理活动状态
        /// </summary>
        /// <param name="model"></param>
        private static void HandleActStatus(WineActConfigSModel model)
        {
            if (model.ActStartTime <= DateTime.Now && model.ActEndTime > DateTime.Now)
            {
                if (model.StoreOverCount <= 0)
                {
                    model.ActStatus = 4;
                }
                else
                {
                    model.ActStatus = 3;
                }
            }
            else if (model.ActEndTime > DateTime.Now)
            {
                model.ActStatus = 2;
            }
            else
            {
                model.ActStatus = 4;
            }
        }

        /// <summary>
        /// 获取指定用户昵称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private string GetNickName(long mallID, long userID)
        {
            //获取当前用户对应的昵称和头像等基本信息
            Mc.ClientUser.Service.ContractModel.UserGetResponse getUserResponse = GetUserInfo(mallID, userID);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return null;
            }
            if (getUserResponse.Data == null)
            {
                return null;
            }

            return getUserResponse.Data.NickName;
        }

        /// <summary>
        /// 获取指定用户手机号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private string GetMobile(long mallID, long userID)
        {
            Mc.ClientUser.Service.ContractModel.UserGetResponse getUserResponse = GetUserInfo(mallID, userID);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return null;
            }
            if (getUserResponse.Data == null)
            {
                return null;
            }

            return getUserResponse.Data.Mobile;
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

        /// <summary>
        /// 是否可创建酒局
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private ResponseModel<WineActConfig> CanCreateAct(long mallID, long userID)
        {
            WineActConfig wineActConfig = wineActConfigRep.GetByMall(mallID);
            if (wineActConfig == null || wineActConfig.StoreOverCount <= 0)
            {
                return new ResponseModel<WineActConfig>() { Data = wineActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "已达到最大酒局数量，无法再创建新的酒局" };
            }

            if (wineActConfig.ActStartTime >= DateTime.Now)
            {
                return new ResponseModel<WineActConfig>() { Data = wineActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "酒局活动还未开始，无法组局" };
            }
            if (wineActConfig.ActEndTime <= DateTime.Now)
            {
                return new ResponseModel<WineActConfig>() { Data = wineActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "酒局活动已结束，无法组局" };
            }

            //判断用户是否达到最大酒局数量限制
            if (userID > 0)
            {
                WineActivityUserLimit userLimit = wineActivityUserLimitRep.GetByUser(mallID, userID);
                if (userLimit != null && userLimit.Count >= wineActConfig.UserLimitCount)
                {
                    return new ResponseModel<WineActConfig>() { Data = wineActConfig, Code = Code.CodeEnum.WineActivity_UserLimit, Message = $"每位用户最多只能发起 {wineActConfig.UserLimitCount} 个酒局" };
                }

                //根据手机号来判断
                string mobile = GetMobile(mallID, userID);
                WineActivityUserLimit userMobileLimit = wineActivityUserLimitRep.GetByUser(mallID, mobile);
                if (userMobileLimit != null && userMobileLimit.Count >= wineActConfig.UserLimitCount)
                {
                    return new ResponseModel<WineActConfig>() { Data = wineActConfig, Code = Code.CodeEnum.WineActivity_UserLimit, Message = $"每位用户最多只能发起 {wineActConfig.UserLimitCount} 个酒局" };
                }
            }


            return new ResponseModel<WineActConfig>(wineActConfig);
        }

        /// <summary>
        /// 是否可点亮
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private ResponseModel<WineActConfig> CanLighten(long mallID)
        {
            WineActConfig wineActConfig = wineActConfigRep.GetByMall(mallID);
            if (wineActConfig == null || wineActConfig.StoreOverCount <= 0)
            {
                return new ResponseModel<WineActConfig>() { Data = wineActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "活动已结束，无法再点亮酒杯" };
            }
            return new ResponseModel<WineActConfig>(wineActConfig);
        }
        #endregion

        #region 我的酒局列表
        /// <summary>
        /// 我的酒局列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel<List<WineActivitySModel>> GetMyWineList(GetMyWineListRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<List<WineActivitySModel>>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineActConfig actConfig = wineActConfigRep.GetByMall(request.MallID);
            if (actConfig == null)
            {
                return new ResponseModel<List<WineActivitySModel>>();
            }

            //获取我的酒局列表
            List<WineActivity> wineActList = wineActivityRep.GetListByMy(request.MallID, userID, actConfig.RoundNo);
            if (wineActList.Count == 0)
            {
                return new ResponseModel<List<WineActivitySModel>>();
            }
            //获取其对应的参与人记录集合
            List<WineActParticipant> wineActPartList = wineActParticipantRep.GetListByWAs(wineActList.Select(x => x.ID));

            //组合结果
            int index = wineActList.Count;
            List<WineActivitySModel> wineActModelList = new List<WineActivitySModel>(wineActList.Count);
            foreach (WineActivity wineAct in wineActList)
            {
                WineActivitySModel wineActModel = Mc.Util.ModelConverter.ConvertObject<WineActivity, WineActivitySModel>(wineAct);
                wineActModel.Name = $"酒局{NumberHelper.ToChinese(index)}";
                wineActModel.IsMyWine = true;

                //参与人（只需要最开始参与的完成合成的人）
                List<WineActParticipant> wineActParatListForWa = wineActPartList.Where(x => x.WaID == wineAct.ID).Take(YOSInstance.PARTICIPANT_COMPOSED_COUNT).ToList();
                wineActModel.ParticipantList = Mc.Util.ModelConverter.ConvertObject<List<WineActParticipant>, List<WineActParticipantSModel>>(wineActParatListForWa);

                wineActModelList.Add(wineActModel);

                index--;
            }

            return new ResponseModel<List<WineActivitySModel>>() { Data = wineActModelList };
        }
        #endregion

        #region 获取分享的酒局
        /// <summary>
        /// 获取分享的酒局
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel<WineActivitySModel> GetShareWine(GetShareWineRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<WineActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }
            //当既没有酒局ID，也未登录时，则给空Data的成功
            if (request.WaID <= 0 && userID <= 0)
            {
                return new ResponseModel<WineActivitySModel>();
            }

            WineActConfig actConfig = wineActConfigRep.GetByMall(request.MallID);
            if (actConfig == null)
            {
                return new ResponseModel<WineActivitySModel>();
            }

            //获取对应酒局
            WineActivity wineAct = GetWineActByCalling(request, userID, actConfig);
            if (wineAct == null)
            {
                return new ResponseModel<WineActivitySModel>();
            }

            //获取对应参与人信息
            List<WineActParticipant> wineActPartList = wineActParticipantRep.GetListByWA(wineAct.ID);
            //获取分享酒局的Model对象
            WineActivitySModel wineActModel = GetShareWineActModel(request, userID, wineAct, wineActPartList);

            wineActModel.ParticipantList = Mc.Util.ModelConverter.ConvertObject<List<WineActParticipant>, List<WineActParticipantSModel>>(wineActPartList);

            return new ResponseModel<WineActivitySModel>() { Data = wineActModel };
        }

        /// <summary>
        /// 获取分享酒局的Model对象
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="wineAct"></param>
        /// <param name="wineActPartList"></param>
        /// <returns></returns>
        private WineActivitySModel GetShareWineActModel(GetShareWineRequest request, long userID, WineActivity wineAct, List<WineActParticipant> wineActPartList)
        {
            //拼接结果集
            WineActivitySModel wineActModel = Mc.Util.ModelConverter.ConvertObject<WineActivity, WineActivitySModel>(wineAct);
            wineActModel.Name = "酒局";
            wineActModel.IsMyWine = wineAct.UID == userID;

            if (!wineActModel.IsMyWine)
            {
                wineActModel.IsLighten = wineActParticipantRep.GetByUser(request.MallID, userID) != null;
                //将当前用户在参与人中置顶
                if (wineActModel.IsLighten)
                {
                    WineActParticipant wineActPart = wineActPartList.FirstOrDefault(x => x.UID == userID);
                    if (wineActPart != null)
                    {
                        wineActPartList.Remove(wineActPart);
                        wineActPartList.Insert(0, wineActPart);
                    }
                }
            }

            return wineActModel;
        }

        /// <summary>
        /// 获取指定调用方的酒局
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="actConfig"></param>
        /// <returns></returns>
        private WineActivity GetWineActByCalling(GetShareWineRequest request, long userID, WineActConfig actConfig)
        {
            //获取对应酒局活动
            WineActivity wineAct;
            if (request.WaID > 0)
            {
                //获取指定酒局
                wineAct = wineActivityRep.GetByID(request.WaID, request.MallID, actConfig.RoundNo);
            }
            else
            {
                //获取当前用户的最新酒局
                wineAct = wineActivityRep.GetNewByUser(request.MallID, userID, actConfig.RoundNo);
            }

            return wineAct;
        }
        #endregion


        #region 合成酒瓶动画
        /// <summary>
        /// 合成酒瓶动画
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ResponseModel ComposedAnimation(ComposedAnimationRequest request, long userID)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || request.WaID <= 0)
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            wineActivityRep.ComposedAnimation(request.MallID, userID, request.WaID);

            return new ResponseModel();
        }
        #endregion

        #region 确认领券
        /// <summary>
        /// 确认领券
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">当前用户ID</param>
        /// <returns></returns>
        public ResponseModel<bool> ConfirmGetCoupon(ConfirmGetCouponRequest request, long userID)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0)
            {
                return new ResponseModel<bool>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            WineActConfig wineActConfig = wineActConfigRep.GetByMall(request.MallID);
            //确认领券
            WineActivity acvitity = wineActivityRep.ConfirmGetCoupon(userID, request.MallID, wineActConfig?.RoundNo);
            if (acvitity == null)
            {
                return new ResponseModel<bool>() { Code = Code.CodeEnum.Success, Message = "未找到对应酒局，或对应酒局已经领过券" };
            }

            //添加发券任务
            AddSendCouponTask(acvitity);

            return new ResponseModel<bool>() { Data = true, Message = $"waID：{acvitity.ID}" };
        }
        #endregion
    }
}
