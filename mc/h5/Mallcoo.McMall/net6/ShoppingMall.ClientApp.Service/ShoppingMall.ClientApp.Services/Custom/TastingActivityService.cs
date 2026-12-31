using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.TastingAct;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct;
using ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Response;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 品鉴会三五好友service
    /// </summary>
    public class TastingActivityService
    {
        #region GetInstance
        private static Lazy<TastingActivityService> lazy = new Lazy<TastingActivityService>(() => { return new TastingActivityService(); });
        private TastingActivityService() { }
        public static TastingActivityService GetInstance => lazy.Value;
        #endregion

        #region 仓储
        /// <summary>
        /// redis锁 仓储实例
        /// </summary>
        private OrderRepository_Redis orderRedis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 酒局活动仓储实例
        /// </summary>
        private TastingActivityRepository tastingActivityRep => RepositoryContainer.Resolve<TastingActivityRepository>();

        /// <summary>
        /// 酒局活动参与人 仓储实例
        /// </summary>
        private WineActParticipantRepository wineActParticipantRep => RepositoryContainer.Resolve<WineActParticipantRepository>();

        /// <summary>
        /// 酒局活动合成后消息通知任务表 仓储实例
        /// </summary>
        private TastingActComposedInformTaskRepository tastingActComposedInformTaskRep => RepositoryContainer.Resolve<TastingActComposedInformTaskRepository>();

        /// <summary>
        /// 酒局配置 仓储实例
        /// </summary>
        private TastingActConfigRepository tastingActConfigRep => RepositoryContainer.Resolve<TastingActConfigRepository>();

        /// <summary>
        /// 用户创建酒局数量限制 仓储
        /// </summary>
        private TastingActUserLimitRepository tastingActivityUserLimitRep => RepositoryContainer.Resolve<TastingActUserLimitRepository>();

        /// <summary>
        /// 活动二维码绑定记录
        /// </summary>
        private TasteActQRBindRecordRepository tasteActQRBindRecordRep => RepositoryContainer.Resolve<TasteActQRBindRecordRepository>();
        #endregion

        #region 我来组局
        /// <summary>
        /// 我来组局
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel<TastingActivitySModel> WineSubmit(WineSubmitRequest request, long userID)
        {
            //基础参数校验
            if (request == null || string.IsNullOrWhiteSpace(request.TacID) || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.NickName) || request.ActivityTime == DateTime.MinValue
                 || request.ProvinceID <= 0 || string.IsNullOrWhiteSpace(request.Province) || request.CityID <= 0 || string.IsNullOrWhiteSpace(request.City))
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误[1]" };
            }

            #region 分布式锁
            bool locke = orderRedis.LockeTake_WineActivity(userID);
            if (!locke)
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.RepeatSubmit, Message = "正在提交数据，请勿重复操作" };
            }
            #endregion

            //验证是否可创建酒局
            ResponseModel<TastingActConfig> canCreateNewResponse = CanCreateAct(request.MallID, userID, request.TacID);
            if (canCreateNewResponse.Code != Code.CodeEnum.Success)
            {
                //解除分布式锁
                orderRedis.LockRelease_WineActivity(userID);
                return new ResponseModel<TastingActivitySModel>() { Code = canCreateNewResponse.Code, Message = canCreateNewResponse.Message };
            }

            //获取当前正在进行的酒局
            TastingActivity tastingAct = tastingActivityRep.GetProgress(userID, request.MallID, canCreateNewResponse.Data.ID);
            if (tastingAct != null)
            {
                //解除分布式锁
                orderRedis.LockRelease_WineActivity(userID);
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.RepeatSubmit, Message = "有正在进行中的酒局，无法再组局", Data = Mc.Util.ModelConverter.ConvertObject<TastingActivity, TastingActivitySModel>(tastingAct) };
            }

            #region 验证活动配置是否开启唯一码，如果开启了则验证该活动的唯一码是否被使用
            var checkUniqueCodeResponse = CheckUniqueCode(canCreateNewResponse.Data.IsUniqueCode, request);
            if (checkUniqueCodeResponse.Code != CodeEnum.Success)
            {
                //解除分布式锁
                orderRedis.LockRelease_WineActivity(userID);
                return checkUniqueCodeResponse;
            }
            #endregion

            //创建新酒局
            ResponseModel<TastingActivitySModel> createNewWineResponse = CreateNewWine(request, userID, canCreateNewResponse.Data);

            return createNewWineResponse;
        }

        /// <summary>
        /// 唯一码验证
        /// </summary>
        /// <param name="isUniqueCode"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel<TastingActivitySModel> CheckUniqueCode(bool isUniqueCode, WineSubmitRequest request)
        {
            if (!isUniqueCode)
            {
                return new ResponseModel<TastingActivitySModel>();
            }

            if (string.IsNullOrEmpty(request.Code))
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误[2]" };
            }
            try
            {
                request.Code = DesHelper.Decrypt(HttpUtility.UrlDecode(request.Code), YOSInstance.TASTING_CODE_DES_KEY);
            }
            catch (Exception ex)
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误[3]" };
            }
            if (request.Code.Length != 16 || request.Code != request.Code.ToLower())
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误[4]" };
            }

            TastingActivity tastingActCode = tastingActivityRep.GetByActAndCode(request.MallID, request.TacID, request.Code);
            if (tastingActCode != null)
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.WineActivity_UserLimit, Message = "抱歉，已达参与次数上限" };
            }

            return new ResponseModel<TastingActivitySModel>();
        }

        /// <summary>
        /// 创建新酒局
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="actConfig">品鉴会活动实体</param>
        /// <returns></returns>
        private ResponseModel<TastingActivitySModel> CreateNewWine(WineSubmitRequest request, long userID, TastingActConfig actConfig)
        {
            //获取当前用户对应的昵称和头像等基本信息
            var getUserResponse = GetUserInfo(request.MallID, userID);
            if (getUserResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel<TastingActivitySModel>() { Code = (Code.CodeEnum)getUserResponse.Code, Message = getUserResponse.Message };
            }
            if (getUserResponse.Data == null)
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.Error, Message = "未获取到对应用户信息" };
            }

            //更新用户昵称（放在查询用户下面是怕查询用户有问题，所以先查再更新）
            ResponseModel postUserResponse = UpdateUserNickName(request.MallID, request.NickName, getUserResponse.Data.NickName, userID);
            if (postUserResponse.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel<TastingActivitySModel>() { Code = postUserResponse.Code, Message = postUserResponse.Message };
            }

            TastingActivity tastingAct = GetTastingActivityEntity(request, userID, actConfig, getUserResponse);
            tastingActivityRep.Add(tastingAct);

            TastingActivitySModel model = Mc.Util.ModelConverter.ConvertObject<TastingActivity, TastingActivitySModel>(tastingAct);
            model.Name = "酒局";
            model.IsMyWine = true;

            return new ResponseModel<TastingActivitySModel>() { Data = model };
        }

        /// <summary>
        /// 获取组局实体
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="actConfig"></param>
        /// <param name="getUserResponse"></param>
        /// <returns></returns>
        private static TastingActivity GetTastingActivityEntity(WineSubmitRequest request, long userID, TastingActConfig actConfig, Mc.ClientUser.Service.ContractModel.UserGetResponse getUserResponse)
        {
            TastingActivity tastingAct = new TastingActivity()
            {
                TacID = actConfig.ID,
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
                Status = Mc.Mall.Enum.Status.Normal,
                OrganizerType = actConfig.OrganizerType,
                OrganizerName = actConfig.OrganizerName,
                OrganizerMobile = actConfig.Mobile,
                Code = actConfig.IsUniqueCode ? request.Code : null
            };
            tastingAct.CreatorID = tastingAct.UpdatorID = userID;
            tastingAct.Creator = tastingAct.Updator = tastingAct.NickName;
            tastingAct.CreateTime = tastingAct.UpdateTime = DateTime.Now;
            return tastingAct;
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
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel LightenWineGlass(LightenWineGlassRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID) || request.TaID <= 0 || string.IsNullOrWhiteSpace(request.NickName))
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            //验证酒局总数量是否达到上限
            ResponseModel<TastingActConfig> canLightenResponse = CanLighten(request.MallID, request.TacID);
            if (canLightenResponse.Code != Code.CodeEnum.Success)
            {
                return new ResponseModel() { Code = canLightenResponse.Code, Message = canLightenResponse.Message };
            }

            //对应酒局校验
            TastingActivity tastingActivity = tastingActivityRep.GetByID(request.TaID, request.MallID, canLightenResponse.Data.ID);
            if (tastingActivity == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.SomeIsNull, Message = "未找到对应酒局" };
            }
            if (tastingActivity.UID == userID)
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
            WineActParticipant tastingActParticipant = wineActParticipantRep.GetByUser(request.MallID, userID);
            if (tastingActParticipant != null)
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
            Composed(tastingActivity);

            return lightenSumitResponse;
        }

        /// <summary>
        /// 提交点亮数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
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
            WineActParticipant tastingActParticipant = new WineActParticipant()
            {
                WaID = request.TaID,
                MallID = request.MallID,
                UID = userID,
                NickName = request.NickName,
                HeadImg = getUserResponse.Data.Avatar,
                Mobile = getUserResponse.Data.Mobile
            };
            tastingActParticipant.CreatorID = tastingActParticipant.UpdatorID = userID;
            tastingActParticipant.Creator = tastingActParticipant.Updator = tastingActParticipant.NickName;
            tastingActParticipant.CreateTime = tastingActParticipant.UpdateTime = DateTime.Now;

            try
            {
                wineActParticipantRep.Add(tastingActParticipant);
            }
            catch
            {
                //一般是触发 mongodb 唯一索引导致报错
                return new ResponseModel() { Code = Code.CodeEnum.Already_LightenWineGlass, Message = "您已经点亮过酒杯，无法再次点亮" };
            }

            return new ResponseModel();
        }

        /// <summary>
        /// 合成酒瓶
        /// </summary>
        /// <param name="wineActivity">参与酒局实体</param>
        private void Composed(TastingActivity tastingActivity)
        {
            //往对应活动中添加参与数量
            TastingActivity incTastingAct = tastingActivityRep.IncCount(tastingActivity.ID);
            if (incTastingAct.ActStatus != Enum.Custom.WineActivityStatus.InProgress || incTastingAct.ParticipantCount < YOSInstance.TASTING_PARTICIPANT_COMPOSED_COUNT)
            {
                return;
            }

            //合成酒瓶前需要做剩余库存校验
            TastingActConfig tastingActConfig = tastingActConfigRep.DeductStore(tastingActivity.MallID, tastingActivity.TacID);
            if (tastingActConfig == null)
            {
                //表示当前已经没有剩余库存了
                return;
            }

            //新增用户已完成的酒局数量
            TastingActUserLimit userLimit = tastingActivityUserLimitRep.AddGetCount(tastingActivity.MallID, tastingActivity.UID, tastingActivity.Mobile, tastingActivity.TacID);

            //合成酒瓶
            TastingActivity composedTastingAct = tastingActivityRep.Composed(tastingActivity.ID);
            if (composedTastingAct == null)
            {
                //未成功合成，则退还占用库存
                tastingActConfigRep.RestoreStore(tastingActConfig.ID);
                //退还酒局数量
                tastingActivityUserLimitRep.ReduceGetCount(userLimit.ID);
            }
        }

        /// <summary>
        /// 添加发券任务
        /// </summary>
        /// <param name="tastingAct">酒局活动</param>
        private void AddSendCouponTask(TastingActivity tastingAct)
        {
            //推送消息，给组局人发送奖励
            TastingActComposedInformTask task = new TastingActComposedInformTask()
            {
                MallID = tastingAct.MallID,
                UID = tastingAct.UID,
                TaID = tastingAct.ID,
                Count = 0,
                IsSuccess = false,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            tastingActComposedInformTaskRep.Add(task);
        }
        #endregion

        #region 获取组局首页配置
        /// <summary>
        /// 获获取组局首页配置
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">当前用户ID</param>
        /// <returns></returns>
        public async Task<ResponseModel<TastingActConfigSModel>> GetWineActConfig(GetWineActConfigRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new ResponseModel<TastingActConfigSModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            TastingActConfigSModel model = new TastingActConfigSModel()
            {
                NowTime = DateTime.Now,
                ParticipantComposedCount = YOSInstance.TASTING_PARTICIPANT_COMPOSED_COUNT,
                ActStatus = 1 //默认没有活动
            };

            //当前用户是否可创建酒局
            ResponseModel<TastingActConfig> canCreateNewResponse = CanCreateAct(request.MallID, userID, request.TacID);
            model.CanCreateAct = canCreateNewResponse.Code == Code.CodeEnum.Success;

            TastingActConfig tastingActConfig = canCreateNewResponse.Data;

            if (tastingActConfig != null)
            {
                model.StoreCount = tastingActConfig.StoreCount;
                model.StoreOverCount = tastingActConfig.StoreOverCount;
                model.UserLimitCount = tastingActConfig.UserLimitCount;
                model.ActStartTime = tastingActConfig.ActStartTime;
                model.ActEndTime = tastingActConfig.ActEndTime;
                model.EnChatCodeID = tastingActConfig.EnChatCodeID;
                //有库存且上线，活动就可用
                model.IsEnable = tastingActConfig.StoreOverCount > 0 && tastingActConfig.OnlineState == Enum.Custom.TastingActOnlineState.Online;
                //已下线则活动终结
                model.IsActFinaly = tastingActConfig.OnlineState == Enum.Custom.TastingActOnlineState.Offline;
                //处理活动状态
                HandleActStatus(model);
            }

            if (userID > 0)
            {
                //获取当前用户的昵称，用于前端业务逻辑处理
                model.NickName = GetNickName(request.MallID, userID);

                //获取用户是否关注过企微
                var checkResponse = await CustomBusiness.GetInstance.CheckCorpCustomer(request.MallID, userID, Convert.ToInt64(tastingActConfig?.EnChatCodeID));
                model.IsFollowEnChat = checkResponse.Code == CodeEnum.Success;

                //绑定YOD经销商
                await YODBindUser(request, userID, tastingActConfig);
            }
            model.ActType = GetActType(tastingActConfig);
            return new ResponseModel<TastingActConfigSModel>() { Data = model };
        }

        /// <summary>
        /// 获取活动类型 1 经销商活动 2 平台活动  3 平台开盒有礼
        /// </summary>
        /// <param name="tastingActConfig"></param>
        /// <returns></returns>
        private int GetActType(TastingActConfig tastingActConfig)
        {
            if (tastingActConfig.OrganizerType == Enum.Custom.TastingActOrganizerType.Agency)
            {
                return 1;
            }
            if (tastingActConfig.OrganizerType == Enum.Custom.TastingActOrganizerType.Platform && tastingActConfig.IsUniqueCode)
            {
                return 3;
            }
            if (tastingActConfig.OrganizerType == Enum.Custom.TastingActOrganizerType.Platform)
            {
                return 2;
            }
            return 0;
        }

        /// <summary>
        /// 绑定YOD经销商
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <param name="tastingActConfig"></param>
        /// <returns></returns>
        private async Task YODBindUser(GetWineActConfigRequest request, long userID, TastingActConfig tastingActConfig)
        {
            //将当前用户与经销商绑定
            if (tastingActConfig.OrganizerType != Enum.Custom.TastingActOrganizerType.Agency)
            {
                return;
            }

            var bindRequest = new ThirdParty.Service.Impl.ShoppingDistribute.Request.CustomerBindRequest()
            {
                ProjectID = request.MallID,
                CustomerID = userID,
                UserId = tastingActConfig.OrganizerUserID
            };
            await CustomerBindService.GetInstance.Execute(bindRequest, request.MallID, userID.ToString());
        }

        /// <summary>
        /// 处理活动状态
        /// </summary>
        /// <param name="model"></param>
        private static void HandleActStatus(TastingActConfigSModel model)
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
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">当前用户ID</param>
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
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="tacID">品鉴会活动ID</param>
        /// <returns></returns>
        private ResponseModel<TastingActConfig> CanCreateAct(long mallID, long userID, string tacID)
        {
            TastingActConfig tastingActConfig = tastingActConfigRep.GetByID(mallID, tacID);
            if (tastingActConfig == null || tastingActConfig.StoreOverCount <= 0)
            {
                return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "已达到最大酒局数量，无法再创建新的酒局" };
            }

            if (tastingActConfig.OnlineState == Enum.Custom.TastingActOnlineState.Offline)
            {
                return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "酒局活动已下线，无法组局" };
            }
            if (tastingActConfig.ActStartTime >= DateTime.Now)
            {
                return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "酒局活动还未开始，无法组局" };
            }
            if (tastingActConfig.ActEndTime <= DateTime.Now)
            {
                return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "酒局活动已结束，无法组局" };
            }

            //判断用户是否达到最大酒局数量限制
            if (userID > 0)
            {
                TastingActUserLimit userLimit = tastingActivityUserLimitRep.GetByUser(mallID, userID, tacID);
                if (userLimit != null && userLimit.Count >= tastingActConfig.UserLimitCount)
                {
                    return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_UserLimit, Message = $"每位用户最多只能发起 {tastingActConfig.UserLimitCount} 个酒局" };
                }

                //根据手机号来判断
                string mobile = GetMobile(mallID, userID);
                TastingActUserLimit userMobileLimit = tastingActivityUserLimitRep.GetByUser(mallID, mobile, tacID);
                if (userMobileLimit != null && userMobileLimit.Count >= tastingActConfig.UserLimitCount)
                {
                    return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_UserLimit, Message = $"每位用户最多只能发起 {tastingActConfig.UserLimitCount} 个酒局" };
                }
            }

            return new ResponseModel<TastingActConfig>(tastingActConfig);
        }

        /// <summary>
        /// 是否可点亮
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="tacID">品鉴会活动ID</param>
        /// <returns></returns>
        private ResponseModel<TastingActConfig> CanLighten(long mallID, string tacID)
        {
            TastingActConfig tastingActConfig = tastingActConfigRep.GetByID(mallID, tacID);
            if (tastingActConfig == null || tastingActConfig.StoreOverCount <= 0)
            {
                return new ResponseModel<TastingActConfig>() { Data = tastingActConfig, Code = Code.CodeEnum.WineActivity_IsUnEnable, Message = "活动已结束，无法再点亮酒杯" };
            }
            return new ResponseModel<TastingActConfig>(tastingActConfig);
        }
        #endregion

        #region 我的酒局列表
        /// <summary>
        /// 我的酒局列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel<List<TastingActivitySModel>> GetMyWineList(GetMyWineListRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new ResponseModel<List<TastingActivitySModel>>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            //获取我的酒局列表
            List<TastingActivity> tastingActList = tastingActivityRep.GetListByMy(request.MallID, userID, request.TacID);
            if (tastingActList.Count == 0)
            {
                return new ResponseModel<List<TastingActivitySModel>>();
            }
            //获取其对应的参与人记录集合
            List<WineActParticipant> tastingActPartList = wineActParticipantRep.GetListByWAs(tastingActList.Select(x => x.ID));

            //组合结果
            int index = tastingActList.Count;
            List<TastingActivitySModel> tastingActModelList = new List<TastingActivitySModel>(tastingActList.Count);
            foreach (TastingActivity tastingAct in tastingActList)
            {
                TastingActivitySModel tastingActModel = Mc.Util.ModelConverter.ConvertObject<TastingActivity, TastingActivitySModel>(tastingAct);
                tastingActModel.Name = $"酒局{NumberHelper.ToChinese(index)}";
                tastingActModel.IsMyWine = true;

                //参与人（只需要最开始参与的完成合成的人）
                List<WineActParticipant> tastingActParatListForTa = tastingActPartList.Where(x => x.WaID == tastingAct.ID).Take(YOSInstance.TASTING_PARTICIPANT_COMPOSED_COUNT).ToList();
                tastingActModel.ParticipantList = Mc.Util.ModelConverter.ConvertObject<List<WineActParticipant>, List<TastingActParticipantSModel>>(tastingActParatListForTa);

                //永远在前端显示去领酒（因为用户在下单时手动不用优惠券再下单后，可以取消订单，会导致酒局上永远都显示已领酒，就没办法再跳转过去了）
                tastingActModel.IsOrder = false;

                tastingActModelList.Add(tastingActModel);

                index--;
            }

            return new ResponseModel<List<TastingActivitySModel>>() { Data = tastingActModelList };
        }
        #endregion

        #region 获取分享的酒局
        /// <summary>
        /// 获取分享的酒局
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel<TastingActivitySModel> GetShareWine(GetShareWineRequest request, long userID)
        {
            //基础参数校验
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new ResponseModel<TastingActivitySModel>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }
            //当既没有酒局ID，也未登录时，则给空Data的成功
            if (request.TaID <= 0 && userID <= 0)
            {
                return new ResponseModel<TastingActivitySModel>();
            }

            //获取对应酒局
            TastingActivity tastingAct = GetTastingActByCalling(request, userID);
            if (tastingAct == null)
            {
                return new ResponseModel<TastingActivitySModel>();
            }

            //获取对应参与人信息
            List<WineActParticipant> tastingActPartList = wineActParticipantRep.GetListByWA(tastingAct.ID);
            //获取分享酒局的Model对象
            TastingActivitySModel tastingActModel = GetShareWineActModel(request, userID, tastingAct, tastingActPartList);

            tastingActModel.ParticipantList = Mc.Util.ModelConverter.ConvertObject<List<WineActParticipant>, List<TastingActParticipantSModel>>(tastingActPartList);

            return new ResponseModel<TastingActivitySModel>() { Data = tastingActModel };
        }

        /// <summary>
        /// 获取分享酒局的Model对象
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <param name="tastingAct">参与酒局实体</param>
        /// <param name="tastingActPartList">酒局参与人实体</param>
        /// <returns></returns>
        private TastingActivitySModel GetShareWineActModel(GetShareWineRequest request, long userID, TastingActivity tastingAct, List<WineActParticipant> tastingActPartList)
        {
            //拼接结果集
            TastingActivitySModel tastingActModel = Mc.Util.ModelConverter.ConvertObject<TastingActivity, TastingActivitySModel>(tastingAct);
            tastingActModel.Name = "酒局";
            tastingActModel.IsMyWine = tastingAct.UID == userID;

            if (!tastingActModel.IsMyWine)
            {
                tastingActModel.IsLighten = wineActParticipantRep.GetByUser(request.MallID, userID) != null;
                //将当前用户在参与人中置顶
                if (tastingActModel.IsLighten)
                {
                    WineActParticipant wineActPart = tastingActPartList.FirstOrDefault(x => x.UID == userID);
                    if (wineActPart != null)
                    {
                        tastingActPartList.Remove(wineActPart);
                        tastingActPartList.Insert(0, wineActPart);
                    }
                }
            }

            return tastingActModel;
        }

        /// <summary>
        /// 获取指定调用方的酒局
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        private TastingActivity GetTastingActByCalling(GetShareWineRequest request, long userID)
        {
            //获取对应酒局活动
            TastingActivity tastingAct;
            if (request.TaID > 0)
            {
                //获取指定酒局
                tastingAct = tastingActivityRep.GetByID(request.TaID, request.MallID, request.TacID);
            }
            else
            {
                //获取当前用户的最新酒局
                tastingAct = tastingActivityRep.GetNewByUser(request.MallID, userID, request.TacID);
            }

            return tastingAct;
        }
        #endregion


        #region 合成酒瓶动画
        /// <summary>
        /// 合成酒瓶动画
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel ComposedAnimation(ComposedAnimationRequest request, long userID)
        {
            //基础入参校验
            if (request == null || request.MallID <= 0 || request.TaID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new ResponseModel() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            TastingActConfig config = tastingActConfigRep.GetByID(request.MallID, request.TacID);
            if (config == null)
            {
                return new ResponseModel() { Code = Code.CodeEnum.SomeIsNull, Message = "未找到对应活动配置" };
            }

            tastingActivityRep.ComposedAnimation(request.MallID, userID, request.TaID);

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
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID))
            {
                return new ResponseModel<bool>() { Code = Code.CodeEnum.ParameterError, Message = "参数错误" };
            }

            //确认领券
            TastingActivity acvitity = tastingActivityRep.ConfirmGetCoupon(userID, request.MallID, request.TacID);
            if (acvitity == null)
            {
                return new ResponseModel<bool>() { Code = Code.CodeEnum.Success, Message = "未找到对应酒局，或对应酒局已经领过券" };
            }

            //添加发券任务
            AddSendCouponTask(acvitity);

            return new ResponseModel<bool>() { Data = true, Message = $"waID：{acvitity.ID}" };
        }

        #endregion

        /// <summary>
        /// 分销-用户绑定
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel> CustomerBind(TacCustomerBindRequest request, long uid)
        {
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TacID) || string.IsNullOrWhiteSpace(request.Code))
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "参数错误");
            }
            var tastingActConfig = tastingActConfigRep.Get(x => x.MallID == request.MallID && x.ID == request.TacID);
            if (tastingActConfig == null)
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "参数错误，未查询到指定配置");
            }
            if (GetActType(tastingActConfig) != 3)
            {
                return ResponseModel.Success("无需绑定");
            }
            request.Code = DesHelper.Decrypt(HttpUtility.UrlDecode(request.Code), YOSInstance.TASTING_CODE_DES_KEY);
            var record = tasteActQRBindRecordRep.Get(x => x.MallID == request.MallID && x.Code == request.Code);
            if (record == null)
            {
                return ResponseModel.Error(CodeEnum.ParameterError, "参数错误，未查询到二维码记录");
            }
            //绑定关系 并且查找上级
            var bindRequest = new ThirdParty.Service.Impl.ShoppingDistribute.Request.CustomerBindRequest()
            {
                ProjectID = request.MallID,
                CustomerID = uid,
                UserId = record.UID,
                BindParent = true
            };
            await CustomerBindService.GetInstance.Execute(bindRequest, request.MallID, uid.ToString());
            return ResponseModel.Success("成功");
        }

    }
}
