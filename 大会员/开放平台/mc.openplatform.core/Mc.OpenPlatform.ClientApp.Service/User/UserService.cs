using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Service.Code;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service
{
    /// <summary>
    /// 用户服务 访问量非常大
    /// </summary>
    public class UserService
    {
        #region 初始化

        /// <summary>
        /// 用户积分操作记录表--异步仓储
        /// </summary>
        private UserScoreOperationRepositoryAsync usoRepAsync
        {
            get { return RepositoryContainer.Resolve<UserScoreOperationRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        private SMSVCodeRepositoryAsync smsRepository => RepositoryContainer.Resolve<SMSVCodeRepositoryAsync>();
        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        #endregion

        #region 操作积分

        /// <summary>
        /// 操作积分
        /// </summary>
        /// <param name="AppID">应用ID</param>
        /// <param name="TransID">事物ID（当前应用下不得重复，保证提交的唯一性）</param>
        /// <param name="OpenUserID">用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)</param>
        /// <param name="UserID">用户ID</param>
        /// <param name="MallID">商场ID</param>
        /// <param name="Score">积分</param>
        /// <param name="APIName">接口名称</param>
        /// <param name="scoreEvent">积分事件</param>
        /// <returns></returns>
        public async Task<APIResponse> OperationScore(string AppID, string TransID, string OpenUserID, long UserID, long MallID, double Score, string APIName, ScoreEvent scoreEvent, ScoreOperationType type, string reason = "")
        {
            var result = new APIResponse();

            var app = await appRepAsync.GetByAppID(AppID);

            //查询是否已经请求过
            var uso = await usoRepAsync.GetUserScoreOperation(TransID, AppID);
            //判断是否已经请求过且请求结果是否为成功
            if (uso != null && uso.IsSuccess)
            {
                result.Code = (int)ClientCode.RepeatSubmitToSuccess;
                result.Message = ClientCode.RepeatSubmitToSuccess.Description();
                return result;
            }

            var entity = new UserScoreOperation();
            entity.AppID = AppID;
            entity.TransID = TransID;
            entity.OpenUserID = OpenUserID;
            entity.IsSuccess = false;
            entity.Type = type;
            entity.APIName = APIName;
            entity.ID = Mc.Util.EncryptHelper.MD5EncryptTo16(TransID + AppID);
            entity.UserID = UserID;
            entity.Score = (int)Score;

            try
            {
                #region 调用用户中心接口修改积分

                var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = MallID,
                    UserID = UserID,
                    BonusAction = (ClientUser.Enum.BonusAction)scoreEvent,
                    Bonus = Score,
                    BonusTime = DateTime.Now,
                    RefID = entity.ID,
                    Reason = string.IsNullOrEmpty(reason) ? string.Empty : HttpUtility.UrlDecode(reason, System.Text.Encoding.UTF8),
                    AppChannelID = AppID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    BusinessSourceID = 1,
                    BusinessSourceData = AppID
                });

                #endregion

                if (res.Code != 1 || res.Data == null)
                {
                    entity.ErrorDesc = res.Message;
                    if (uso != null)
                    {
                        await usoRepAsync.UpdateUserScoreOperationState(uso.ID, res.Message);
                    }
                    else
                    {
                        //新增【用户积分操作】记录
                        await usoRepAsync.InsertAsync(entity);
                    }

                    switch (res.Code)
                    {
                        case 311:
                            result.Code = (int)ClientCode.UserIsNull;
                            result.Message = ClientCode.UserIsNull.Description();
                            break;
                        case 403:
                            result.Code = (int)ClientCode.NotMember;
                            result.Message = ClientCode.NotMember.Description();
                            break;
                        default:
                            result.Code = (int)ClientCode.Fail;
                            result.Message = res.Message;
                            break;
                    }
                    return result;
                }

                if (uso != null)
                {
                    await usoRepAsync.UpdateUserScoreOperationState(uso.ID);
                }
                else
                {
                    entity.IsSuccess = true;
                    entity.SuccessTime = DateTime.Now;
                    //新增【用户积分操作】记录
                    await usoRepAsync.InsertAsync(entity);
                }

                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                return result;
            }
            catch (Exception ex)
            {
                if (uso != null)
                {
                    await usoRepAsync.UpdateUserScoreOperationState(uso.ID, ex.ToString());
                }
                else
                {
                    //新增【用户积分操作】记录
                    await usoRepAsync.InsertAsync(entity);
                }

                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
        }

        /// <summary>
        /// 回滚积分
        /// </summary>
        /// <param name="AppID"></param>
        /// <param name="TransID"></param>
        /// <param name="ReturnTransID"></param>
        /// <param name="UserID"></param>
        /// <param name="MallID"></param>
        /// <param name="Score"></param>
        /// <param name="scoreEvent"></param>
        /// <param name="reason"></param>
        /// <param name="other"></param>
        /// <returns></returns>
        public async Task<APIResponse> RevokeScore(string AppID, string TransID,string ReturnTransID,long UserID, long MallID, double Score, ScoreEvent scoreEvent, string reason = "",string other="")
        {
            var result = new APIResponse();

            var app = await appRepAsync.GetByAppID(AppID);

            //查询原始请求
            var uso = await usoRepAsync.GetUserScoreOperation(TransID, AppID);
            if (uso == null)
                return ResponseBuilder.Create(ClientCode.DataIsNull);
            if(!uso.IsSuccess)
                return ResponseBuilder.Create(ClientCode.Fail,"原始请求未成功");

            try
            {
                #region 调用用户中心接口 - 回滚积分

                var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
                {
                    MallID = MallID,
                    UserID = UserID,
                    BonusAction = (ClientUser.Enum.BonusAction)scoreEvent,
                    Bonus = Score,
                    RefID = uso.ID,//原始订单积分的RefID
                    RollBackRefID= Mc.Util.EncryptHelper.MD5EncryptTo16(ReturnTransID + AppID),
                    Reason = string.IsNullOrEmpty(reason) ? string.Empty : HttpUtility.UrlDecode(reason, System.Text.Encoding.UTF8),
                    AppChannelID = AppID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    BusinessSourceID = 1,
                    BusinessSourceData = AppID,
                    Other=other
                });

                #endregion

                if (res.Code != 1 || res.Data == null)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }

                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                return result;
            }
            catch (Exception ex)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
        }

        #endregion

        #region 消费增加积分
        /// <summary>
        /// 根据手机号增加消费积分
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeScoreByMobileModel>> ConsumePlusByMobile(long mallID, PlusConsumeScoreParam param, string APIName, string appID)
        {
            UserScoreOperation uso = null;
            long uid = 0;

            try
            {
                var app = await appRepAsync.GetByAppID(appID);

                //查询是否已经请求过
                uso = await usoRepAsync.GetUserScoreOperation(param.TransID, appID);
                //判断是否已经请求过且请求结果是否为成功
                if (uso != null && uso.IsSuccess)
                    return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.RepeatSubmitToSuccess);

                var user = await GetUser(mallID, 2, param.Mobile);
                if (user == null)
                    return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.UserIsNull);

                uid = user.UserID;
                var cbRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Mc.Consume.Service.ContractModel.ConsumeRequest
                {
                    MallID = mallID,
                    //TradeNO = param.TransID,
                    TradeNO = param.TradeNO,
                    Amount = param.Amount,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    TradeTime = param.TradeTime,
                    UserID = uid,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo,
                    IsComplate = true,
                    Channel = 2,//Pos
                    BonusChannel = param.BonusChannel,
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    PayType = param.PayType.HasValue ? param.PayType.Value : 0,
                    BusinessSourceID = 1,
                    BusinessSourceData = appID
                });
                if (cbRes.Code == 403)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message);
                    return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.NotMember);
                }
                if (cbRes.Code == 2101)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message);
                    return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.ConsumeHasBonus, data: cbRes.Data == null ? null : new ConsumeScoreByMobileModel { OperateTime = cbRes.Data.CreateTime });
                }
                if (cbRes.Code != (int)ClientCode.Success || cbRes.Data == null)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message);
                    return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.Fail, msg: cbRes.Message);
                }

                var result = ResponseBuilder.Create(ClientCode.Success, new ConsumeScoreByMobileModel
                {
                    Score = cbRes.Data.Bonus,
                    CurScore = cbRes.Data.CurBonus,
                    OperateTime = DateTime.Now,
                });

                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, result.Code, result.Message, cbRes.Data.Bonus, tradeID: cbRes.Data.TradeID);
                return result;
            }
            catch (Exception ex)
            {
                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, (int)ClientCode.Error, ex.Message);
                return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 根据卡号增加消费积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeScoreByCardNoModel>> ConsumePlusByCardNo(long mallID, PlusConsumeScoreParam param, string APIName, string appID)
        {
            UserScoreOperation uso = null;
            long uid = 0;
            try
            {
                var app = await appRepAsync.GetByAppID(appID);

                //查询是否已经请求过
                uso = await usoRepAsync.GetUserScoreOperation(param.TransID, appID);
                //判断是否已经请求过且请求结果是否为成功
                if (uso != null && uso.IsSuccess)
                {
                    return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.RepeatSubmitToSuccess);
                }

                var user = await GetUser(mallID, 3, param.MallCardNo);
                if (user == null)
                    return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.UserIsNull);

                uid = user.UserID;
                //var cbRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonusAsync(new ClientUser.Service.ContractModel.GetConsumeBonusRequest
                var cbRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Mc.Consume.Service.ContractModel.ConsumeRequest
                {
                    MallID = mallID,
                    TradeNO = param.TransID,
                    Amount = param.Amount,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    TradeTime = param.TradeTime,
                    UserID = uid,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo,
                    IsComplate = true,
                    Channel = 2,//Pos
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    PayType = param.PayType.HasValue ? param.PayType.Value : 0,
                    BusinessSourceID = 1,
                    BusinessSourceData = appID
                });
                if (cbRes.Code == 403)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message);
                    return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.NotMember);
                }
                if (cbRes.Code == 2101)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message);
                    return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.ConsumeHasBonus, data: cbRes.Data == null ? null : new ConsumeScoreByCardNoModel { OperateTime = cbRes.Data.CreateTime });
                }
                if (cbRes.Code != (int)ClientCode.Success || cbRes.Data == null)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message);
                    return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.Fail, msg: cbRes.Message);
                }

                var result = ResponseBuilder.Create(ClientCode.Success, new ConsumeScoreByCardNoModel
                {
                    Score = cbRes.Data.Bonus,
                    CurScore = cbRes.Data.CurBonus,
                    OperateTime = DateTime.Now,
                });
                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, result.Code, result.Message, cbRes.Data.Bonus, tradeID: cbRes.Data.TradeID);
                return result;
            }
            catch (Exception ex)
            {
                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, (int)ClientCode.Error, ex.Message);
                return ResponseBuilder.Create<ConsumeScoreByCardNoModel>(ClientCode.Error);
            }
        }

        #endregion

        #region 积分明细

        /// <summary>
        /// 获取积分明细列表
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetScoreRecordModel>> GetScoreRecords(string appID, long mallID, GetScoreRecordByMobileParam param)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.ParamsError);

            try
            {
                if (param.CheckVCode)
                {
                    var entity = await smsRepository.CheckSMSCode(new SMSVCode { AppID = appID, MallID = mallID, Mobile = param.Mobile, VCode = param.VCode, SMSType = SMSType.CheckScoreRecord });
                    if (entity == null)
                    {
                        return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.VCodeIsNullOrExpried);
                    }
                }

                var user = await GetUser(mallID, 2, param.Mobile);
                if (user == null)
                    return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.UserIsNull);

                //var gmcRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                //{
                //    MallID = mallID,
                //    Mobile = param.Mobile,
                //});
                //if (gmcRes.Code != (int)ClientCode.Success || gmcRes.Data == null)
                //    return ResponseBuilder.Create<List<GetScoreRecordModel>>(ClientCode.NotMember);

                var scoreListRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new ClientUser.Service.ContractModel.BonusHistoryCModelRequest
                {
                    MallID = mallID,
                    UserID = user.UserID,
                    PageIndex = param.PageIndex,
                    PageSize = param.PageSize,
                });
                if (scoreListRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.Fail, msg: scoreListRes.Message);
                if (scoreListRes.Data == null)
                    return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.Success);
                result.Data = new GetScoreRecordModel { CurScore = scoreListRes.Data.Bonus, ScoreDetailModel = new List<ScoreDetailModel>() };
                if (scoreListRes.Data.BonusHistoryList != null || scoreListRes.Data.BonusHistoryList.Count > 0)
                {
                    foreach (var x in scoreListRes.Data.BonusHistoryList)
                    {
                        var model = new ScoreDetailModel();
                        model.ScoreRecordID = x.BonusHistoryID;
                        model.ScoreType = x.BonusType;
                        model.Score = x.Bonus;
                        model.ScoreTime = x.BonusTime;
                        model.Desc = x.Desc;
                        result.Data.ScoreDetailModel.Add(model);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.Error);
            }
        }

        #endregion

        #region 积分抵线下消费-查询扣减是否成功
        public async Task<APIResponse> GetDeductScoreCheck(string transID, string appID)
        {
            try
            {
                var uso = await usoRepAsync.GetUserScoreOperation(transID, appID);
                if (uso == null)
                    return ResponseBuilder.Create(ClientCode.DataIsNull);

                return ResponseBuilder.Create(uso.IsSuccess ? ClientCode.Success : ClientCode.Fail);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
        #endregion

        #region 积分抵线下消费-查询该应用下扣减积分记录
        public async Task<APIResponse<List<GetDeductScoreRecordModel>>> GetDeductScoreRecord(GetDeductScoreRecordParam param, string appID)
        {
            try
            {
                var record = await usoRepAsync.GetList(appID, param.McShopID, true, ScoreEvent.Cost, param.PageIndex, param.PageSize);
                if (!record.Any())
                    return ResponseBuilder.Create<List<GetDeductScoreRecordModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<GetDeductScoreRecordModel>>(ClientCode.Success);
                result.Data = record.Select(x => new GetDeductScoreRecordModel
                {
                    TransID = x.TransID,
                    Mobile = x.Mobile,
                    MallCardNo = x.CardNo,
                    TradeTime = x.SuccessTime,
                    Score = x.Score
                }).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<GetDeductScoreRecordModel>>(ClientCode.Error);
            }
        }
        #endregion

        #region 用户积分操作记录
        /// <summary>
        /// 用户积分操作记录
        /// </summary>
        /// <param name="appID"></param>
        /// <param name="transID"></param>
        /// <param name="openUserID"></param>
        /// <param name="uid"></param>
        /// <param name="APIName"></param>
        /// <param name="uso"></param>
        /// <param name="code"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public async Task<bool> AddOrEditUserScoreOperation(string appID, string transID, string openUserID, long uid, string APIName, UserScoreOperation uso, int code, string err, double score = 0, string cardNo = "", string mobile = "", long? shopId = null, ScoreEvent? scoreEvent = null, string tradeID = "")
        {
            if (uso == null)
            {
                var entity = new UserScoreOperation();
                entity.AppID = appID;
                entity.TransID = transID;
                entity.OpenUserID = openUserID;
                entity.UserID = uid;
                entity.IsSuccess = false;
                entity.Type = ScoreOperationType.Plus;
                entity.APIName = APIName;
                entity.ID = Mc.Util.EncryptHelper.MD5EncryptTo16(transID + appID);
                entity.Score = (int)score;
                entity.ErrorDesc = err;
                //
                entity.CardNo = cardNo;
                entity.Mobile = mobile;
                entity.ShopID = shopId;
                entity.ScoreEvent = scoreEvent;
                entity.TradeID = tradeID;

                if (code == 1)
                {

                    entity.IsSuccess = true;
                    entity.SuccessTime = DateTime.Now;
                }
                //新增【用户积分操作】记录
                await usoRepAsync.InsertAsync(entity);
            }
            else
            {
                if (code == 1)
                    await usoRepAsync.UpdateUserScoreOperationState(uso.ID);
                else
                    await usoRepAsync.UpdateUserScoreOperationState(uso.ID, err);
            }
            return true;
        }

        #endregion

        #region 获取用户
        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paraType">1：用户ID，2：手机号，3：会员卡号,6:微信OpenID</param>
        /// <param name="paraValue"></param>
        /// <returns></returns>
        public async Task<UserBatchCModel> GetUser(long mallID, int paraType, string paraValue)
        {
            var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<GetUserBatchModel>() };
            userReq.GetList.Add(new GetUserBatchModel { MallID = mallID, ParaType = paraType, ParaValue = paraValue, RefID = paraType.ToString() });
            var gmcRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);
            if (gmcRes.Code != (int)ClientCode.Success || gmcRes.Data == null || gmcRes.Data.UserBatchDic == null ||
                gmcRes.Data.UserBatchDic.ContainsKey(paraType.ToString()) ==false || gmcRes.Data.UserBatchDic[paraType.ToString()] == null)
            {
                return null;
            }
            return gmcRes.Data.UserBatchDic[paraType.ToString()];
        }

        /// <summary>
        /// 获取用户ID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="Mobile"></param>
        /// <param name="MallCardNo"></param>
        /// <param name="OpenUserID"></param>
        /// <returns></returns>
        public async Task<APIResponse<long>> GetUserID(long mallID, string Mobile, string MallCardNo, string OpenUserID)
        {
            var result = new APIResponse<long>();
            #region 通过条件换取猫酷系统下的用户ID
            long userID = 0;
            var userParam = new MallCardGetRequest();
            userParam.MallID = mallID;
            userParam.IsCardDegree = false;
            userParam.ISRealBonus = false;
            if (!string.IsNullOrEmpty(Mobile))
            {
                userParam.Mobile = Mobile;
                userParam.CardNO = "";

                #region 通过手机号查询
                try
                {
                    var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                    if (mallCardResult.Code == 1)
                    {
                        userID = mallCardResult.Data.UID;
                    }
                    else if (mallCardResult.Code == 403)
                    {
                        result.Code = (int)ClientCode.NotMember;
                    }
                }
                catch (Exception ex)
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ex.Message;
                    return result;
                }
                #endregion
            }

            #region 通过会员卡号查询
            if (userID < 1)
            {
                if (!string.IsNullOrEmpty(MallCardNo))
                {
                    userParam.Mobile = "";
                    userParam.CardNO = MallCardNo;
                    try
                    {
                        var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                        if (mallCardResult.Code == 1)
                        {
                            userID = mallCardResult.Data.UID;
                        }
                        else
                        {
                            result.Code = (int)ClientCode.UserIsNull;
                            result.Message = mallCardResult.Message;
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ex.Message;
                        return result;
                    }
                }

            }
            #endregion

            #region 通过openUserID查询
            if (userID < 1)
            {
                if (!string.IsNullOrEmpty(OpenUserID))
                {
                    try
                    {
                        //查询用户是否存在
                        var ou = await oauthService.GetOpenUserByOpenUserID(OpenUserID);
                        if (ou == null)
                        {
                            result.Code = (int)ClientCode.DataIsNull;
                            result.Message = ClientCode.DataIsNull.Description() + "，用户数据不存在";
                            result.Data = 0;
                            return result;
                        }
                        //获取用户信息
                        var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, UID = ou.UserID });
                        if (resUser.Code == 1)
                        {
                            userID = resUser.Data.UID;
                        }
                        else
                        {
                            result.Code = resUser.Code;
                            result.Message = resUser.Message;
                            result.Data = 0;
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ex.Message;
                        return result;
                    }
                }
                else
                {
                    if (result.Code == 30016)
                    {
                        result.Code = (int)ClientCode.NotMember;
                        result.Message = ClientCode.NotMember.Description();
                    }
                    else
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ClientCode.UserIsNull.Description();
                    }

                    return result;
                }

            }
            #endregion

            result.Code = 1;
            result.Data = userID;
            return result;

            #endregion

        }

        /// <summary>
        /// 验证会员
        /// </summary>
        /// <returns></returns>
        public APIResponse<TData> CheckedUserForOpen<TData>(int code, UserCModelForOpen data)
        {
            if (code != 1 || data == null)
            {
                switch (code)
                {
                    case 311:
                        return ResponseBuilder.Create<TData>(ClientCode.UserIsNull);
                    case 403:
                        return ResponseBuilder.Create<TData>(ClientCode.NotMember);
                    default:
                        return ResponseBuilder.Create<TData>(ClientCode.Fail);
                }
            }

            switch (data.SyncState)
            {
                case ClientUser.Enum.SyncState.Fail:
                    return ResponseBuilder.Create<TData>(ClientCode.UserUpgradeFail);
                case ClientUser.Enum.SyncState.NotExis:
                    return ResponseBuilder.Create<TData>(ClientCode.NotMember);
                case ClientUser.Enum.SyncState.Processing:
                    return ResponseBuilder.Create<TData>(ClientCode.UserInTheUpgrade);
            }
            var result = ResponseBuilder.Create<TData>(ClientCode.Success);
            return result;
        }

        #endregion


        #region 消费扣减积分by手机号

        /// <summary>
        /// 根据手机号消费扣减积分
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> ConsumeSubtractByMobile(long mallID, SubtractConsumeScoreParam param, string APIName, string appID)
        {
            var result = new APIResponse();

            UserScoreOperation uso = null;
            long uid = 0;

            try
            {
                var app = await appRepAsync.GetByAppID(appID);

                //查询是否已经请求过
                uso = await usoRepAsync.GetUserScoreOperation(param.TransID, appID);

                //判断是否已经请求过且请求结果是否为成功
                if (uso != null && uso.IsSuccess)
                    return ResponseBuilder.Create(ClientCode.RepeatSubmitToSuccess);

                var user = await GetUser(mallID, 2, param.Mobile);
                if (user == null)
                    return ResponseBuilder.Create(ClientCode.UserIsNull);

                uid = user.UserID;
                var cbRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
                {
                    MallID = mallID,
                    RefID = param.TransID,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    Bonus = -param.Score,
                    BonusTime = param.SubtractTime,
                    UserID = uid,
                    BonusAction = Mc.ClientUser.Enum.BonusAction.Cost_Rede,
                    Reason = string.IsNullOrEmpty(param.Reason) ? string.Empty : HttpUtility.UrlDecode(param.Reason, System.Text.Encoding.UTF8),
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    BusinessSourceID = 1,
                    BusinessSourceData = appID
                });

                if (cbRes.Code == 403)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message, -param.Score, user.CardNo, user.Mobile, param.McShopID, ScoreEvent.Cost_Rede);
                    return ResponseBuilder.Create(ClientCode.NotMember);
                }

                if (cbRes.Code != (int)ClientCode.Success || cbRes.Data == null)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message, -param.Score, user.CardNo, user.Mobile, param.McShopID, ScoreEvent.Cost_Rede);

                    result.Code = cbRes.Code;
                    result.Message = cbRes.Message;
                    return result;
                }

                result.Code = (int)ClientCode.Success;

                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, result.Code, result.Message, -param.Score, user.CardNo, user.Mobile, param.McShopID, ScoreEvent.Cost_Rede);

                return result;
            }
            catch (Exception ex)
            {
                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, (int)ClientCode.Error, ex.Message);
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion

        #region 消费扣减积分by会员卡号

        /// <summary>
        /// 根据手机号消费扣减积分
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse> ConsumeSubtractByMallCardNo(long mallID, SubtractConsumeScoreParam param, string APIName, string appID)
        {
            var result = new APIResponse();

            UserScoreOperation uso = null;
            long uid = 0;

            try
            {
                var app = await appRepAsync.GetByAppID(appID);

                //查询是否已经请求过
                uso = await usoRepAsync.GetUserScoreOperation(param.TransID, appID);

                //判断是否已经请求过且请求结果是否为成功
                if (uso != null && uso.IsSuccess)
                    return ResponseBuilder.Create(ClientCode.RepeatSubmitToSuccess);

                var user = await GetUser(mallID, 3, param.MallCardNo);
                if (user == null)
                    return ResponseBuilder.Create(ClientCode.UserIsNull);

                uid = user.UserID;
                var cbRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest
                {
                    MallID = mallID,
                    RefID = param.TransID,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    Bonus = -param.Score,
                    BonusTime = param.SubtractTime,
                    UserID = uid,
                    BonusAction = Mc.ClientUser.Enum.BonusAction.Cost_Rede,
                    Reason = string.IsNullOrEmpty(param.Reason) ? string.Empty : HttpUtility.UrlDecode(param.Reason, System.Text.Encoding.UTF8),
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    BusinessSourceID = 1,
                    BusinessSourceData = appID
                });

                if (cbRes.Code == 403)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message, -param.Score, user.CardNo, user.Mobile, param.McShopID, ScoreEvent.Cost_Rede);
                    return ResponseBuilder.Create(ClientCode.NotMember);
                }

                if (cbRes.Code != (int)ClientCode.Success || cbRes.Data == null)
                {
                    await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, cbRes.Code, cbRes.Message, -param.Score, user.CardNo, user.Mobile, param.McShopID, ScoreEvent.Cost_Rede);

                    result.Code = cbRes.Code;
                    result.Message = cbRes.Message;
                    return result;
                }

                result.Code = (int)ClientCode.Success;

                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, result.Code, result.Message, -param.Score, user.CardNo, user.Mobile, param.McShopID, ScoreEvent.Cost_Rede);

                return result;
            }
            catch (Exception ex)
            {
                await AddOrEditUserScoreOperation(appID, param.TransID, "", uid, APIName, uso, (int)ClientCode.Error, ex.Message);
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }

        #endregion


        #region  手机号增减积分
        /// <summary>
        /// 手机号增减积分
        /// </summary>
        /// <param name="appID">应用ID</param>
        /// <param name="transID">事物ID（当前应用下不得重复，保证提交的唯一性）</param>
        /// <param name="mobile">手机号</param>
        /// <param name="cardNO">会员卡号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="score">积分</param>
        /// <param name="aPIName">接口名称</param>
        /// <param name="scoreEvent">积分事件</param>
        /// <param name="type">操作类型</param>
        /// <param name="reason">描述</param>
        /// <returns></returns>
        public async Task<APIResponse> OperationScoreByMobile(string appID, string transID, string mobile, string cardNO, long mallID, double score,
            string aPIName, ScoreEvent scoreEvent, ScoreOperationType type, string reason = "")
        {
            var result = new APIResponse();

            #region 通过手机号与商场查询用户信息
            var param = new MallCardGetRequest();
            param.IsCardDegree = false;
            param.ISRealBonus = false;
            param.MallID = mallID;
            if (!string.IsNullOrEmpty(mobile))
            {
                param.Mobile = mobile;
            }
            if (!string.IsNullOrEmpty(cardNO))
            {
                param.CardNO = cardNO;
            }
            long userID = 0;
            try
            {
                var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: param);
                if (mallCardResult.Code == 1)
                {
                    userID = mallCardResult.Data.UID;
                }
                else
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull.Description();
                    return result;
                }
            }
            catch
            {
                result.Code = (int)ClientCode.Overtime;
                result.Message = ClientCode.Overtime.Description();
                return result;
            }
            #endregion
            return await OperationScore(appID, transID, "", userID, mallID, score, aPIName, scoreEvent, type, reason);
        }

        #endregion

        #region  手机号回滚积分
        /// <summary>
        /// 手机号增减积分
        /// </summary>
        /// <param name="appID">应用ID</param>
        /// <param name="transID">原单事物ID（当前应用下不得重复，保证提交的唯一性）</param>
        /// <param name="returnTransID">退款事务ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="cardNO">会员卡号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="score">积分</param>
        /// <param name="scoreEvent">积分事件</param>
        /// <param name="reason">描述</param>
        /// <returns></returns>
        public async Task<APIResponse> RevokeScoreByMobileOrCardNo(string appID, string transID, string returnTransID, string mobile, string cardNO, long mallID, double score,
            ScoreEvent scoreEvent, string reason = "", string other = "")
        {
            var result = new APIResponse();

            #region 通过手机号与商场查询用户信息
            var param = new MallCardGetRequest();
            param.IsCardDegree = false;
            param.ISRealBonus = false;
            param.MallID = mallID;
            if (!string.IsNullOrEmpty(mobile))
            {
                param.Mobile = mobile;
            }
            if (!string.IsNullOrEmpty(cardNO))
            {
                param.CardNO = cardNO;
            }
            long userID = 0;
            try
            {
                var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: param);
                if (mallCardResult.Code == 1)
                {
                    userID = mallCardResult.Data.UID;
                }
                else
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ClientCode.UserIsNull.Description();
                    return result;
                }
            }
            catch
            {
                result.Code = (int)ClientCode.Overtime;
                result.Message = ClientCode.Overtime.Description();
                return result;
            }
            #endregion
            return await RevokeScore(appID, transID, returnTransID, userID, mallID, score, scoreEvent, reason,other);
        }

        #endregion

    }
}
