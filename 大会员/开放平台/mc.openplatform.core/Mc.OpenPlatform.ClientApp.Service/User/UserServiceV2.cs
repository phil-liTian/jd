using Mc.ClientUser.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.User
{
    /// <summary>
    /// 用户 访问量非常大
    /// </summary>
    public class UserServiceV2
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
        /// <summary>
        /// 用户
        /// </summary>
        private static UserService userService = new UserService();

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
                var cbRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(new Mc.Consume.Service.ContractModel.ConsumeRequestV2
                {
                    MallID = mallID,
                    //TradeNO = param.TransID,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    PayAmount = param.PayAmount,
                    TradeTime = param.TradeTime,
                    UserID = uid,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo,
                    IsComplate = true,
                    Channel = 2,//Pos
                    BonusChannel = param.BonusChannel,
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    TotalAmount = param.TotalAmount,//
                    PromotionAmount = param.PromotionAmount,
                    ConsumePromotionList = param.ConsumePromotionList,
                    ConsumePayList = param.ConsumePayList,
                    BusinessSourceID = 1,
                    BusinessSourceData = appID,
                    Desc = HttpUtility.UrlDecode(param.Remark, Encoding.UTF8)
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
                var cbRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(new Mc.Consume.Service.ContractModel.ConsumeRequestV2
                {
                    MallID = mallID,
                    //TradeNO = param.TransID,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    PayAmount = param.PayAmount,
                    TradeTime = param.TradeTime,
                    UserID = uid,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo,
                    IsComplate = true,
                    Channel = 2,//Pos
                    BonusChannel = param.BonusChannel,
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    TotalAmount = param.TotalAmount,
                    PromotionAmount = param.PromotionAmount,
                    ConsumePromotionList = param.ConsumePromotionList,
                    ConsumePayList = param.ConsumePayList,
                    BusinessSourceID = 1,
                    BusinessSourceData = appID,
                    Desc = HttpUtility.UrlDecode(param.Remark, Encoding.UTF8)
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

        /// <summary>
        /// 根据微信OpenID增加消费积分
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ConsumeScoreByMobileModel>> ConsumePlusByOpenID(long mallID, PlusConsumeScoreParam param, string APIName, string appID)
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

                var user = await GetUser(mallID, 6, param.WXOpenID);
                if (user == null)
                    return ResponseBuilder.Create<ConsumeScoreByMobileModel>(ClientCode.UserIsNull);

                uid = user.UserID;
                var cbRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(new Mc.Consume.Service.ContractModel.ConsumeRequestV2
                {
                    MallID = mallID,
                    TradeNO = param.TransID,
                    ShopID = param.McShopID.HasValue ? param.McShopID.Value : 0,
                    ShopCode = param.CrmShopID,
                    PayAmount = param.PayAmount,
                    TradeTime = param.TradeTime,
                    UserID = uid,
                    DeviceID = param.PosID,
                    TradeSerialNo = param.TradeSerialNo,
                    IsComplate = true,
                    Channel = 2,//Pos
                    AppChannelID = appID,
                    AppChannelName = app == null ? string.Empty : app.Name,
                    TotalAmount = param.TotalAmount,//
                    PromotionAmount = param.PromotionAmount,
                    ConsumePromotionList = param.ConsumePromotionList,
                    ConsumePayList = param.ConsumePayList,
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
            if (gmcRes.Code != (int)ClientCode.Success || gmcRes.Data == null || gmcRes.Data.UserBatchDic == null || gmcRes.Data.UserBatchDic[paraType.ToString()] == null)
            {
                return null;
            }
            return gmcRes.Data.UserBatchDic[paraType.ToString()];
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
            //查询是否已经请求过,并发时，还是会出现数据查询并发问题
            uso = await usoRepAsync.GetUserScoreOperation(transID, appID);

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
                try
                {
                    //新增【用户积分操作】记录
                    await usoRepAsync.InsertAsync(entity);
                }
                catch { }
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

        #region 积分明细

        /// <summary>
        /// 获取积分明细列表
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetScoreRecordModel>> GetScoreRecords(string appID, long mallID, GetScoreRecordParam param)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.ParamsError);

            try
            {
                var user = await userService.GetUserID(mallID, param.Mobile, param.MallCardNo, param.OpenUserID);
                if (user.Code != 1 && user.Data <= 0)
                {
                    return ResponseBuilder.Create<GetScoreRecordModel>(ClientCode.UserIsNull);
                }

                var scoreListRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new ClientUser.Service.ContractModel.BonusHistoryCModelRequest
                {
                    MallID = mallID,
                    UserID = user.Data,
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

    }
}
