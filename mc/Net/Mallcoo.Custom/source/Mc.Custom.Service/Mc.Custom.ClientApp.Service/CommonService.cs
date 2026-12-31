using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.AuctionPayment;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.AuctionPayment;
using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.Custom.ClientApp.Service.ContractModel.Common;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using Mc.Custom.ClientApp.Service.ContractModel.Logs;
using Mc.Custom.ClientApp.Service.ContractModel.Point;
using Mc.Custom.ClientApp.Service.ContractModel.Test;
using Mc.Custom.Entity;
using Mc.Custom.Entity.AuctionPayment;
using Mc.Custom.Entity.YYWL;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.PayCenter.Client;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Custom.Entity.LD;
using Mc.Custom.Enum.LD;
using Mc.Custom.ClientApp.Repository.YDYun;
using EmitMapper;
using Mc.Custom.ClientApp.API.HostCore.Util;
using System.Net.Mail;
using Mc.ClientUser.Enum;
using Mc.Custom.ClientApp.Service.ContractModel.GeXin;

namespace Mc.Custom.ClientApp.Service
{
    public class CommonService
    {
        public static string EnvironmentType { get; private set; }
        public static KeywordRepo keywordRepo => RepositoryContainer.Resolve<KeywordRepo>();

        public static IconRepo iconRepo => RepositoryContainer.Resolve<IconRepo>();
        public static CommonService GetInstance { get; private set; }

        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static AuctionPaymentRepo auctionPaymentRepo => RepositoryContainer.Resolve<AuctionPaymentRepo>();
        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        private static MLong_CustomRepostory<DataSyncTime> dataSyncTimeRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<DataSyncTime>>();
        private static MLong_CustomRepostory<SyncRecord> syncRecordRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SyncRecord>>();

        private static MLong_CustomRepostory<Entity.TGL.ADConfig> focusPhotosRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<Entity.TGL.ADConfig>>();



        public static void Init(string env)
        {
            EnvironmentType = env;
            GetInstance = new CommonService();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Service.ContractModel.MemberCardConfigResponse> ClientUser_MemberCardConfigAsync(ClientUser.Service.ContractModel.MemberCardConfigRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
        }

        /// <summary>
        /// 查询会员预降级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MemberDemotionConditionResponse> QueryMemberDemotionConditionAsync(BaseMallIdUIDRequest request)
        {
            var mallCard = await ClientUser_GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (mallCard.Code != 1)
            {
                return new MemberDemotionConditionResponse()
                {
                    Code = mallCard.Code,
                    Message = mallCard.Message
                };
            }
            var result = await Mc.MallCardHelper.MallCardOutSideHelper.QueryMemberDemotionConditionAsync(new MVip.Contract.Param.MemberDemotionConditionParam()
            {
                MallID = request.Mallid,
                QueryMode = new MVip.Contract.Param.QueryMode()
                {
                    CardNo = mallCard.Data.RefID
                }
            });
            if (result.Code == 1)
            {
                MemberDemotionConditionModel memberDemotion = new MemberDemotionConditionModel()
                {
                    CardNo = result.Data.CardNo,
                    CardTypeAfterID = result.Data.CardTypeAfterID,
                    CardTypeBeforeID = result.Data.CardTypeBeforeID,
                    ConditionValue = result.Data.ConditionValue,
                    DeGradeCondition = (int)result.Data.DeGradeCondition,
                    EndTime = result.Data.EndTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    GradeChangeRuleID = result.Data.GradeChangeRuleID,
                    GradingPlannedSpeed = result.Data.GradingPlannedSpeed,
                    IsDe = result.Data.IsDe,
                    MallCardConditionValue = result.Data.MallCardConditionValue,
                    MallCardPreDeDetailList = result.Data.MallCardPreDeDetailList.Select(s => new ContractModel.Common.MallCardPreDeDetailModel()
                    {
                        CardTypeAfterID = s.CardTypeAfterID,
                        CardTypeBeforeID = s.CardTypeBeforeID,
                        ConditionValue = s.ConditionValue,
                        DeGradeCondition = (int)s.DeGradeCondition,
                        DeGradeTimeCondition = (int)s.DeGradeTimeCondition,
                        EndTime = s.EndTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        GradeChangeRuleID = s.GradeChangeRuleID,
                        GradeTimeYearCondition = (int)s.GradeTimeYearCondition,
                        GradingPlannedSpeed = s.GradingPlannedSpeed,
                        IsDe = s.IsDe,
                        MallCardConditionValue = s.MallCardConditionValue,
                        Remark = s.Remark,
                        RunTime = s.RunTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        StartTime = s.StartTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        TitleAfter = s.TitleAfter,
                        TitleBefore = s.TitleBefore
                    }).ToList(),
                    Mobile = result.Data.Mobile,
                    Remark = result.Data.Remark,
                    RunTime = result.Data.RunTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    StartTime = result.Data.StartTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    TitleAfter = result.Data.TitleAfter,
                    TitleBefore = result.Data.TitleBefore,
                    UserID = result.Data.UserID
                };
                return new MemberDemotionConditionResponse() { Code = result.Code, Message = result.Message, Data = memberDemotion };
            }
            return new MemberDemotionConditionResponse() { Code = result.Code, Message = result.Message };
        }

        /// <summary>
        /// 查询猫酷会员预降级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MemberDemotionConditionResponse> QueryMcMemberDemotionCondition(BaseMallIdUIDRequest request)
        {
            var result = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNewMallCardPreDeConditionAsync(new GetMallCardPreDeConditionRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID,
            });
            if (result.Code == 1)
            {
                MemberDemotionConditionModel memberDemotion = new MemberDemotionConditionModel()
                {
                    CardNo = result.Data.CardNo,
                    CardTypeAfterID = result.Data.CardTypeAfterID.ToString(),
                    CardTypeBeforeID = result.Data.CardTypeBeforeID.ToString(),
                    ConditionValue = result.Data.ConditionValue,
                    DeGradeCondition = (int)result.Data.DeGradeCondition,
                    EndTime = result.Data.EndTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    GradeChangeRuleID = result.Data.GradeChangeRuleID.ToString(),
                    GradingPlannedSpeed = result.Data.GradingPlannedSpeed,
                    IsDe = result.Data.IsDe,
                    MallCardConditionValue = result.Data.MallCardConditionValue,
                    MallCardPreDeDetailList = result.Data.MallCardPreDeDetailList.Select(s => new ContractModel.Common.MallCardPreDeDetailModel()
                    {
                        CardTypeAfterID = s.CardTypeAfterID.ToString(),
                        CardTypeBeforeID = s.CardTypeBeforeID.ToString(),
                        ConditionValue = s.ConditionValue,
                        DeGradeCondition = (int)s.DeGradeCondition,
                        DeGradeTimeCondition = (int)s.DeGradeTimeCondition,
                        EndTime = s.EndTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        GradeChangeRuleID = s.GradeChangeRuleID,
                        GradeTimeYearCondition = (int)s.GradeTimeYearCondition,
                        GradingPlannedSpeed = s.GradingPlannedSpeed,
                        IsDe = s.IsDe,
                        MallCardConditionValue = s.MallCardConditionValue,
                        Remark = s.Remark,
                        RunTime = s.RunTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        StartTime = s.StartTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        TitleAfter = s.TitleAfter,
                        TitleBefore = s.TitleBefore
                    }).ToList(),
                    Mobile = result.Data.Mobile,
                    Remark = result.Data.Remark,
                    RunTime = result.Data.RunTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    StartTime = result.Data.StartTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                    TitleAfter = result.Data.TitleAfter,
                    TitleBefore = result.Data.TitleBefore,
                    UserID = result.Data.UserID
                };
                return new MemberDemotionConditionResponse() { Code = result.Code, Message = result.Message, Data = memberDemotion };
            }
            return new MemberDemotionConditionResponse() { Code = result.Code, Message = result.Message };
        }


        /// <summary>
        /// 用户中心 - 退货退积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Service.ContractModel.ReturnConsumeResponse> ClientUser_ReturnConsumeBonusAsync(ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(request);
        }

        /// <summary>
        /// 用户中心 - 消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Consume.Service.ContractModel.ConsumeResponse> ClientUser_ConsumeBonusAsync(Consume.Service.ContractModel.ConsumeRequest request)
        {
            return await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(request);
        }

        /// <summary>
        /// 获取商户详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Mall.Service.ContractModel.GetShopInfoResponse> ClientMall_GetShopInfoAsync(Mall.Service.ContractModel.GetShopInfoRequest request)
        {
            return await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(request);
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendVCode(CheckCodeRequest request)
        {
            if (request == null)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            var sendSMSCodeReq = new SendSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = request.SMSType };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != (int)CodeEnum.Success)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = sendSMSCodeRes.Message };
            }

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendRegVCode(CheckCodeRequest request)
        {
            if (request == null)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }
            //检查手机号是否已注册
            var checkResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CheckUserByMobileForRegisterAsync(new CheckUserByMobileCModelRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            if (checkResult.Code == (int)CodeEnum.Success)
            {
                //
                if (checkResult.Data.IsMobileHas == true)
                {
                    //Code:314
                    return new ContractModel.ResponseModel() { Code = (int)CodeEnum.UserPhoneIsRegistered };
                }
            }
            var sendSMSCodeReq = new SendSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = ClientUser.Enum.SMSType.Register };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != (int)CodeEnum.Success)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = sendSMSCodeRes.Message };
            }

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        public static async Task<ContractModel.ResponseModel<string>> ReSyncRecord(ReSyncRecordRequest request)
        {
            var module = (SyncModule)request.Module;
            await syncRecordRepository.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.Module == module, Builders<SyncRecord>.Update.Set(e => e.LastSyncTime, request.Time));
            return new ContractModel.ResponseModel<string> { };
        }

        /// <summary>
        /// 查询用户清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserExpiredBounsResponse> GetUserExpiredBonus(BaseMallIdRequest request, long uid)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new UserExpiredBounsRequest
            {
                MallID = request.Mallid,
                UserID = uid
            });
        }

        /// <summary>
        /// 同步时间变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> ReInitSyncDate(ReInitSyncDateRequest request)
        {
            var syncTime = await dataSyncTimeRepository.GetAsync(e => e.MallID == request.MallID && e.Table == request.Table);
            if (syncTime == null)
            {
                syncTime = new DataSyncTime
                {
                    FirstTime = request.Time,
                    MallID = request.MallID,
                    Table = request.Table,
                    LastTime = DateTime.Now
                };
            }
            else
            {
                syncTime.FirstTime = request.Time;
                syncTime.LastTime = request.Time;
            }
            await dataSyncTimeRepository.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.Table == request.Table, syncTime, isUpsert: true);
            return new ContractModel.ResponseModel<string> { };
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyVCode(CheckCodeRequest request)
        {
            if (request == null)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            var verSMSCodeReq = new VerSMSCodeRequest() { MallID = request.MallID, Mobile = request.Mobile, SMSType = request.SMSType, VCode = request.Code };
            var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(verSMSCodeReq);
            if (verSMSCodeRes.Code != (int)CodeEnum.Success)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { Code = (int)CodeEnum.Error, Message = verSMSCodeRes.Message };
            }

            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel() { Code = 1 };
        }



        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public async Task<UserGetResponse> GetUserinfo(UserGetRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
        }

        /// <summary>
        /// 获取用户信息，根据手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public async Task<UserGetResponse> GetUserInfoByMobile(UserGetRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
        }
        /// <summary>
        /// 获取用户信息，根据卡号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public async Task<MallCardGetResponse> GetUserInfoByCardNo(CommonRequest request)
        {
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            return mallCardRes;
        }
        /// <summary>
        /// 获取用户手机号，根据入参
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileByParam(CommonRequest request)
        {
            var res = new ContractModel.ResponseModel<string>();

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                res.Code = 0;
                res.Message = mallCardRes.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : mallCardRes.Message;
                return res;
            }
            if (mallCardRes.Data != null && !string.IsNullOrEmpty(mallCardRes.Data.Mobile))
            {
                res.Data = mallCardRes.Data.Mobile;
                res.Code = 1;
                return res;
            }
            res.Code = 0;
            res.Message = "未查询到该用户手机号";
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardGetResponse> GetMallCard(GetMallCardRequest request)
        {
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = request.ISRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            return mallCardRes;
        }

        /// <summary>
        /// 用户中心 - 查询会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardGetResponse> ClientUser_GetMallCardAsync(MallCardGetRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
        }

        /// <summary>
        /// 关键字列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<KeywordResponse> GetKeywordList(CommonRequest request)
        {
            var wordList = await keywordRepo.GetListAsync(KeywordRepo.Filter.Where(e => e.MallID == request.MallID && !e.IsDel
            && e.Status == Mall.Enum.Status.Normal), sort: KeywordRepo.Sort.Descending(e => e.Order));
            var wordModelList = Mc.Util.ModelConverter.ConvertObject<List<Keyword>, List<KeywordModel>>(wordList);
            return new KeywordResponse
            {
                Data = wordModelList
            };
        }

        /// <summary>
        /// icon列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IconResponse> GetIconList(IconRequest request)
        {
            var iconList = await iconRepo.GetListAsync(IconRepo.Filter.Where(e => e.MallID == request.MallID
            && !e.IsDel && e.FuncCode == request.Code
            && e.Status == Mall.Enum.Status.Normal), sort: IconRepo.Sort.Descending(e => e.Order));
            var iconModelList = Mc.Util.ModelConverter.ConvertObject<List<IconInfo>, List<IconModel>>(iconList);
            return new IconResponse
            {
                Data = iconModelList
            };
        }


        /// <summary>
        /// 获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {

            var res = new GetUserAndMallCardModel();
            var response = new GetUserAndMallCardResponse();

            var userReq = new UserGetRequest() { MallID = request.MallID, UID = request.UID };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);

            if (userResponse.Code == 1)
            {
                var data = userResponse.Data;
                res.Avatar = data.Avatar;
                res.Birthday = data.Birthday;
                res.Mobile = data.Mobile;
                res.UserName = data.UserName;
                res.NickName = data.NickName;
                res.Gender = data.Gender_New;
                res.Email = data.Email;
                res.RegisterTime = data.CreateTime;
                res.IDNum = data.IDNum;
            }
            else
            {
                response.Code = userResponse.Code;
                response.Message = userResponse.Message;
                return response;
            }

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = request.ISRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                var data = mallCardRes.Data;
                res.CardLevel = data.CardLevel;
                res.CardNo = data.CardNo;
                res.CardPhoto = data.CardPhoto;
                res.CardTitle = data.CardTitle;
                res.CardTitleUP = data.CardTitleUP;
                res.CardTypeID = data.CardTypeID;
                res.CardDegreedeBonus = data.CardDegreedeBonus;
                res.TotalBonus = data.TotalBonus;
                res.TotalConsume = data.TotalConsume;
                res.UpdateBonus = data.UpdateBonus;
                res.Bonus = data.Bonus;
                res.QrCode = data.QrCode;
                res.RefID = data.RefID;
            }
            response.Data = res;
            return response;
        }

        /// <summary>
        /// 获取用户信息及会员卡信息，先获取会员信息，无会员返回失败及311
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cardNo"></param>
        /// <param name="isRealBonus">是否实时积分</param>
        /// <param name="isDynamicCardNoCheck">是否必须为动态卡号</param>
        /// <returns></returns>
        public async Task<Tuple<bool, UserGetResponse, MallCardGetResponse>> GetMallCardAndUser(long mallId, string cardNo, bool isRealBonus = true, bool isDynamicCardNoCheck = false)
        {
            if (string.IsNullOrWhiteSpace(cardNo))
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
            }
            var mallCardReq = new MallCardGetRequest() { MallID = mallId, CardNO = cardNo, ISRealBonus = isRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                if (isDynamicCardNoCheck == true)
                {
                    if (cardNo == mallCardRes.Data.CardNo)
                    {
                        return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
                    }
                }
                var userReq = new UserGetRequest() { MallID = mallId, UID = mallCardRes.Data.UID };
                var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
                var flag = userResponse.Code == 1;
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(flag, userResponse, mallCardRes);
            }
            else
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, mallCardRes);
            }
        }

        /// <summary>
        /// 获取用户信息及会员卡信息，先获取会员信息，无会员返回失败及311
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="isRealBonus">是否实时积分</param>
        /// <param name="isDynamicCardNoCheck">是否必须为动态卡号</param>
        /// <returns></returns>
        public async Task<Tuple<bool, UserGetResponse, MallCardGetResponse>> GetMallCardAndUser(long mallId, string mobile, string cardNo, bool isRealBonus = true, bool isDynamicCardNoCheck = false)
        {
            if (string.IsNullOrWhiteSpace(cardNo))
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
            }
            var mallCardReq = new MallCardGetRequest() { MallID = mallId, Mobile = mobile, CardNO = cardNo, ISRealBonus = isRealBonus };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code == 1)
            {
                if (isDynamicCardNoCheck == true)
                {
                    if (cardNo == mallCardRes.Data.CardNo)
                    {
                        return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, new MallCardGetResponse() { Code = 403 });
                    }
                }
                var userReq = new UserGetRequest() { MallID = mallId, UID = mallCardRes.Data.UID };
                var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
                var flag = userResponse.Code == 1;
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(flag, userResponse, mallCardRes);
            }
            else
            {
                return new Tuple<bool, UserGetResponse, MallCardGetResponse>(false, null, mallCardRes);
            }
        }

        /// <summary>
        /// 添加异常日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> AddExLog(ExceptionLogRequest request)
        {
            var log = new Entity.Logs.ExceptionLog
            {
                CreateTime = DateTime.Now,
                Exception = request.Exception,
                Type = (Enum.Logs.BusinessLogType)request.Type,
                TypeName = request.TypeName,
                StackTrace = request.StackTrace,
            };
            if (string.IsNullOrWhiteSpace(log.TypeName))
            {
                log.TypeName = log.Type.Description();
            }
            await exceptionLogRepo.InsertAsync(log);

            return new ContractModel.ResponseModel { };
        }

        /// <summary>
        ///  我的券数量查询（支持多种组合条件，查询某个用户的券数量）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>> GetMyCouponCount(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>();


            var mycouponReq = new GetMyCouponListBaseParam() { MallID = request.MallID, UserID = request.UID, SearchType = 1 };

            var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponCountAsync(mycouponReq);
            if (couponResult.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                res.Code = 0;
                res.Message = couponResult.Message;
                return res;
            }
            res.Code = 1;
            res.Data = couponResult.Data;
            return res;// new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>() { Code = 1, Data = couponResult.Data };

        }


        /// <summary>
        /// 添加会员标签标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientUser.Service.ContractModel.ResponseModel> AddMemberTag(XTDValidateRequest request)
        {
            var res = new ClientUser.Service.ContractModel.ResponseModel();
            var memberResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                MemberTagIDList = request.MemberTagIDs
            });

            res.Code = memberResponse.Code;
            res.Message = memberResponse.Message;
            return res;

        }

        /// <summary>
        /// 获取用户手机号-带星号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns> 
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileHide(UserGetRequest request)
        {
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
            if (user.Code == 1)
            {
                return new ContractModel.ResponseModel<string>()
                {
                    Data = user.Data.Mobile.Substring(0, 3) + "****" + user.Data.Mobile.Substring(7, 4)
                };
            }
            return new ContractModel.ResponseModel<string>() { Code = user.Code, Message = user.Message };
        }

        /// <summary>
        /// 获取商场会员卡等级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MemberCardConfigResponse> GetMemberCardConfig(MemberCardConfigRequest request)
        {
            var memberCardConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
            return memberCardConfig;
        }

        /// <summary>
        /// 获取商场会员卡等级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserCheckInListResponse> GetUserCheckInList(UserCheckInListRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserCheckInListAsync(request);
        }

        /// <summary>
        /// 获取商场会员卡等级信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetNoticeFavoriteAndCheckinCountResponse> GetNoticeFavoriteAndCheckinCount(GetNoticeFavoriteAndCheckinCountRequest request)
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetNoticeFavoriteAndCheckinCountAsync(request);
        }

        #region 商场Logo信息
        /// <summary>
        /// 获取商场Logo信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> GetMallLogo(CommonRequest request)
        {
            var result = new ContractModel.ResponseModel<string>();
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1)
            {
                result.Code = 0;
                result.Message = "商场不存在";
            }
            result.Data = mallRes.Data.MallLogo;
            return result;
        }
        #endregion

        #region 获取我的订单数量
        /// <summary>
        /// 获取我的订单数量
        /// <param name="request"></param>
        /// <returns></returns>
        /// </summary>
        public async Task<ContractModel.ResponseModel<string>> GetMyOrderCount(CommonRequest request)
        {
            var result = new ContractModel.ResponseModel<string>();

            var tuan = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMyTuanOrder", new List<string> { request.MallID.ToString(), request.UID.ToString() })).ConfigureAwait(false);

            if (tuan.m != 1 || !tuan.d.IsSuccess)
            {
                var message = tuan._e;
                if (tuan.d != null)
                {
                    message = !string.IsNullOrWhiteSpace(tuan._e) ? tuan._e : tuan.d.ExceptionMessage;
                }

            }

            var hui = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMyHuiOrder", new List<string> { request.MallID.ToString(), request.UID.ToString() })).ConfigureAwait(false);

            if (hui.m != 1 || !hui.d.IsSuccess)
            {
                var message = hui._e;
                if (hui.d != null)
                {
                    message = !string.IsNullOrWhiteSpace(hui._e) ? hui._e : hui.d.ExceptionMessage;
                }

            }

            var gift = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMyGiftOrder", new List<string> { request.MallID.ToString(), request.UID.ToString() })).ConfigureAwait(false);

            if (gift.m != 1 || !gift.d.IsSuccess)
            {
                var message = gift._e;
                if (gift.d != null)
                {
                    message = !string.IsNullOrWhiteSpace(gift._e) ? gift._e : gift.d.ExceptionMessage;
                }
            }



            return result;
        }
        #endregion


        /// <summary>
        /// 获取商场扩展配置里的开放平台信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<ExConfigOpenPlatform> GetWeiXinCardBagOpenAPIConfig(long mallID, string configKey)
        {
            ExConfigOpenPlatform result = null;

            #region 开放平台授权参数
            var oauthConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallID,
                ConfigKey = configKey
            });
            if (oauthConfig.Code == 0)
            {
                return null;
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length == 3)
            {
                result = new ExConfigOpenPlatform
                {
                    AppID = oauthConfigs[0],
                    PublicKey = oauthConfigs[1],
                    PrivateKey = oauthConfigs[2]
                };
            }
            #endregion

            return result;
        }


        #region 拍卖支付下单接口
        private static readonly string Mallcoo_SiteDomain = System.Configuration.ConfigurationManager.AppSettings["Mallcoo_SiteDomain"];

        public async Task<AuctionPaymentResponse> AuctionPayment(AuctionPaymentRequest request)
        {
            var res = new AuctionPaymentResponse();

            #region 创建订单
            // 生成订单号
            var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("AuctionPaymentOrder", "OrderNo", request.MallID);
            // 生成订单
            var auctionOrder = new AuctionPaymentOrder
            {
                Amount = (double)request.Amount,
                CreateTime = DateTime.Now,
                MallID = request.MallID,
                Mobile = request.Mobile,
                OrderNo = "PM" + orderNo,
                ExOrderNo = request.OrderID,
                UID = request.UID,
                OrderDes = request.OrderDes,
                PayOrderState = (int)PayState.Watting,
                AID = request.AID,
            };
            await auctionPaymentRepo.InsertAsync(auctionOrder);

            #endregion

            var payOrder = new PayOrderRequest
            {
                OrderNo = auctionOrder.OrderNo,
                Amount = (decimal)auctionOrder.Amount,
                MallId = request.MallID,
                OrderDes = auctionOrder.OrderDes,
                UserId = auctionOrder.UID,
                ExpireMintues = request.ExpireMintues,//订单过期时间
                PayTarget = 15,//后台配置的值 应用ID
                ReturnUrl = request.CallbackUrl,// + auctionOrder.OrderNo,
                CreateTime = DateTime.Now,
            };
            var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
            if (createPayOrder.Code != 1)
            {
                res.Code = createPayOrder.Code;
                res.Message = createPayOrder.Message;
                return res;
            }
            auctionOrder.PayOrderID = createPayOrder.Data.PayOrderId;

            await auctionPaymentRepo.FindOneAndUpdateAsync(x => x.ID == auctionOrder.ID, x => x.Set(u => u.PayOrderID, auctionOrder.PayOrderID));

            res.Data = new AuctionPaymentModel
            {
                OrderID = auctionOrder.ExOrderNo,
                PayOrderID = auctionOrder.PayOrderID,
                Amount = (decimal)auctionOrder.Amount,
                PayOrderURL = Mallcoo_SiteDomain + "a/pay/" + request.MallID + "/pay/payorder?id=" + auctionOrder.PayOrderID
            };
            return res;

        }

        #endregion

        #region 支付回调/退款回调
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> AuctionPayOrderNotify(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            var order = await auctionPaymentRepo.GetAsync(e => e.OrderNo == notify.OrderNo && e.PayOrderID == notify.PayOrderId);
            string desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("支付中心 , 订单号:{0},支付单号:{1}的待支付的订单未找到", notify.OrderNo, notify.PayOrderId);
                result.Code = 0;
                result.Message = desc;
                return result;
            }
            if (order.Amount != (double)notify.Amount)
            {
                desc = string.Format("支付中心 , 支付完成,但订单支付金额{0}不等于订单金额{1}", notify.Amount, order.Amount);
                result.Code = 0;
                result.Message = desc;
                return result;
            }

            var payStatus = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "ChangeUserPayStatus",
                Args = new List<string> { order.AID, order.ExOrderNo, "3" }
            })).ConfigureAwait(false);


            if (payStatus.Code == -1)
            {
                result.Code = (int)CodeEnum.TimeOut;
                result.Message = "服务繁忙，请稍后重试";
                return result;
            }
            if (payStatus.Code != (int)CodeEnum.Success)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = payStatus.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : payStatus.Message;
                return result;
            }

            await auctionPaymentRepo.FindOneAndUpdateAsync(AuctionPaymentRepo.Filter.Where(x => x.ID == order.ID), AuctionPaymentRepo.Update
                .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                .Set(e => e.PayOrderState, 3)
                .Set(e => e.PayTime, DateTime.Now));

            return result;
        }

        #endregion

        #region 拍卖支付订单查询

        /// <summary>
        /// 拍卖支付订单查询
        /// <param name="request"></param>
        /// <returns></returns>
        /// </summary>
        public async Task<ContractModel.ResponseModel<int>> GetAuctionPaymentOrder(AuctionPaymentRequest request)
        {
            var res = new ContractModel.ResponseModel<int>();

            #region 查订单
            var order = await auctionPaymentRepo.GetAsync(e => e.ExOrderNo == request.OrderID);//查订单
            if (order == null)
            {
                res.Code = 0;
                res.Message = "订单不存在";
                return res;
            }
            #endregion
            // 实时查询支付状态，解决异步未及时回调的问题
            if (order.PayOrderState == 1 && !string.IsNullOrEmpty(order.PayOrderID))
            {
                res.Data = 2;
                res.Message = "支付中";

                var OrderStateRes = await PayService.Instance.OrderStateQueryAsync(new OrderQueryRequest { MallId = order.MallID, OrderNo = order.PayOrderID });
                if (OrderStateRes.Code == 1 && OrderStateRes.Data != null)// 成功
                {
                    res.Data = (int)OrderStateRes.Data.PayOrderState;
                    res.Message = "";
                }
            }
            else if (order.PayOrderState == 3)
            {
                res.Data = 3;
                res.Message = "支付成功";

            }
            else
            {
                res.Data = 0;
                res.Message = "支付失败";

            }
            res.Code = 1;
            return res;
        }

        #endregion

        #region 升级规则接口 升级相差条件
        /// <summary>
        /// 升降级规则 升级相差条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = cardRes.Code, Message = cardRes.Message };
            }

            #region 商场升级相差条件

            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ClientUser.Service.ContractModel.GradeMarginConditionModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (mallCardRes.Code != 1)
            {
                return new GetMallCardUpConditionResponse { Code = mallCardRes.Code, Message = mallCardRes.Message };
            }

            if (mallCardRes.Data == null)
            {
                return new GetMallCardUpConditionResponse { Code = 1, Data = null, Message = mallCardRes.Message };
            }

            var upCondition = Mc.Util.ModelConverter.ConvertObject<Mc.ClientUser.Service.ContractModel.GradeMarginConditionModel, GetMallCardUpConditionModel>(mallCardRes.Data);
            if (mallCardRes.Data.GradeConditionList != null && mallCardRes.Data.GradeConditionList.Count > 0)
            {
                List<ContractModel.BFC.GradeConditionModel> conditionList = upCondition.GradeConditionList.Where(x => x.UpGradeTimeCondition != 3).ToList();
                var minCondition = conditionList.Where(x => x.ConditionValue == conditionList.Max(y => y.ConditionValue)).FirstOrDefault();
                if (minCondition != null)
                {
                    upCondition.ConditionSumValue = minCondition.ConditionSumValue;
                    upCondition.ConditionValue = minCondition.ConditionValue;
                    upCondition.CurrentConditionValue = minCondition.CurrentConditionValue;
                }
                foreach (ContractModel.BFC.GradeConditionModel cModel in upCondition.GradeConditionList)
                {
                    switch (cModel.UpGradeTimeCondition)
                    {
                        case 1:
                            cModel.UpGradeTimeConditionDes = "再消费";
                            break;
                        case 2:
                            cModel.UpGradeTimeConditionDes = "最近一年内再消费";
                            break;
                        case 3:
                            cModel.UpGradeTimeConditionDes = "今日内再消费";
                            break;
                        case 4:
                            cModel.UpGradeTimeConditionDes = "当月内再消费";
                            break;
                        case 5:
                            cModel.UpGradeTimeConditionDes = "本财年内再消费";
                            break;
                        case 6:
                            cModel.UpGradeTimeConditionDes = "自办卡日起再消费";
                            break;
                        case 7:
                            cModel.UpGradeTimeConditionDes = "当前卡级内再消费";
                            break;
                        case 8:
                            cModel.UpGradeTimeConditionDes = "30日内再消费";
                            break;
                        case 9:
                            cModel.UpGradeTimeConditionDes = "90日内再消费";
                            break;
                        case 11:
                            cModel.UpGradeTimeConditionDes = "连续三个月内再消费";
                            break;
                        default:
                            cModel.UpGradeTimeConditionDes = "";
                            break;
                    }
                }
            }
            upCondition.CurrentMemberCardID = cardRes.Data.CardTypeID.HasValue ? cardRes.Data.CardTypeID.Value : mallCardRes.Data.CurrentMemberCardID;
            upCondition.CurrentMemberCardLevel = (int)cardRes.Data.CardLevel;
            upCondition.CurrentMemberCardName = !string.IsNullOrEmpty(cardRes.Data.CardTitle) ? cardRes.Data.CardTitle : mallCardRes.Data.CurrentMemberCardName;
            #endregion

            return new GetMallCardUpConditionResponse
            {
                Code = 1,
                Data = upCondition
            };

        }


        #endregion

        #region 升降级规则接口
        /// <summary>
        /// 升降级规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleList(GetMallCardUpConditionRequest request)
        {
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeChangeRuleV2ListAsync(new ClientUser.Service.ContractModel.GradeChangeRuleV2CModelRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            return mallCardRes;
        }


        #endregion


        #region crm3.0 清零积分详情接口
        /// <summary>
        ///   清零积分详情接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClearBonusModelResponse> GetClearBonusDetail(GetMallCardUpConditionRequest request)
        {
            var result = new ClearBonusModelResponse();

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetClearBonusDetailAsync(new ClientUser.Service.ContractModel.GetClearBonusDetailRequest
            {
                //MallID = 11358,
                //UserID = 3536519,
                MallID = request.MallID,
                UserID = request.UID,
                PageSize = 100
            });
            if (cardRes.Code == 1)
            {
                if (cardRes.Data == null || cardRes.Data.DetailList == null || cardRes.Data.DetailList.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "当前用户暂无可清零积分";
                    return result;
                }

                List<MallClearBonusModel> list = cardRes.Data.DetailList.GroupBy(k => new { k.MallID, k.MallName }).Select(x => new MallClearBonusModel()
                {
                    MallID = x.Key.MallID,
                    MallName = x.Key.MallName,
                    MallClearBonus = x.Sum(t => t.ClearBonus),
                    DetailList = x.Select(n => new MallClearBonusDetailModel()
                    {
                        ClearBonus = n.ClearBonus,
                        ClearTime = n.ClearTime,
                    }).ToList()
                }).ToList();

                var data = new ClearBonusModel()
                {
                    TotalUsableBonus = cardRes.Data.TotalUsableBonus,
                    ClearBonusList = list
                };
                result.Data = data;

                return result;
            }
            else
            {
                result.Code = cardRes.Code;
                result.Message = cardRes.Message;
                return result;
            }

        }

        /// <summary>
        ///   清零积分接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GroupMallClearBonusModelResponse> GetMallClearBonus(GetMallCardUpConditionRequest request)
        {
            var result = new GroupMallClearBonusModelResponse();

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetClearBonusDetailAsync(new ClientUser.Service.ContractModel.GetClearBonusDetailRequest
            {
                //MallID = 11358,
                //UserID = 3536519,
                MallID = request.MallID,
                UserID = request.UID,
                PageSize = 100
            });
            if (cardRes.Code == 1)
            {
                if (cardRes.Data == null || cardRes.Data.DetailList == null || cardRes.Data.DetailList.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "当前用户暂无可清零积分";
                    return result;
                }

                List<GroupMallClearBonusModel> list = cardRes.Data.DetailList.GroupBy(k => k.ClearTime).Select(k => new GroupMallClearBonusModel()
                {
                    ClearTime = k.Key,
                    ClearBonus = k.Sum(t => t.ClearBonus),
                }).ToList();

                result.Data = list;

                return result;
            }
            else
            {
                result.Code = cardRes.Code;
                result.Message = cardRes.Message;
                return result;
            }

        }


        #endregion


        #region 上年未处理积分
        /// <summary>
        ///   上年未处理积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetMemberByCardNoForPoint(CommonRequest request)
        {
            var result = new ContractModel.ResponseModel<string>();

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1 || mallCardRes.Data == null)
            {
                result.Code = mallCardRes.Code;
                result.Message = mallCardRes.Message;
                return result;
            }
            request.CardNo = mallCardRes.Data.RefID;//第三方会员编号

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberByCardNoForPoint",
                Args = new List<string> { request.CardNo }
            })).ConfigureAwait(false);

            if (member.Code != (int)CodeEnum.Success || member.Data == null)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message;
                return result;
            }
            result.Data = member.Data;
            return result;

        }
        #endregion


        #region 通用身份证号验证（第三方） 实名认证 阿里

        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            if (string.IsNullOrEmpty(request.IDCard) || string.IsNullOrEmpty(request.Name))
            {
                return new RealNameResponse { Code = 0, Message = "参数错误" };
            }

            var member = await MallCardOutSideHelper.CheckIdCardAsync(new MVip.Contract.Param.CheckIdCardParam
            {
                MallID = request.MallID,
                Name = request.Name,
                IdCard = request.IDCard,
            });


            if (member.Code == -1)
                return new RealNameResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new RealNameResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Mc.Util.ModelConverter.ConvertObject<MVip.Contract.Model.CheckIdCardModel, RealNameResultModel>(member.Data);

            if (bindResObj == null)
            {
                return new RealNameResponse { Code = 0, Data = bindResObj, Message = "服务繁忙，请稍后重试" };
            }
            if (bindResObj.error_code != 0)
            {
                return new RealNameResponse { Code = 0, Message = bindResObj.reason };
            }

            return new RealNameResponse { Code = 1, Message = "实名认证成功" };

        }

        #endregion






        #region 通用 定制广告 轮播图接口 

        /// <summary>
        ///  定制广告 轮播图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ADConfigResponse> GetFocusPhotos(ADConfigRequest request)
        {
            var res = new ADConfigResponse();
            // 数据
            var data = await focusPhotosRepo.GetListAsync(x => x.MallID == request.MallID && !x.IsDel && x.Status == Mc.Mall.Enum.Status.Normal && x.FuncCode == request.Code, null, x => x.Rank, MongoDB.Repository.SortType.Descending);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            var resObj = Mc.Util.ModelConverter.ConvertObject<List<Entity.TGL.ADConfig>, List<ADConfigModel>>(data);

            res.Data = resObj;
            res.Code = 1;
            res.Message = "";
            return res;
        }
        #endregion


        /// <summary>
        /// 获取公共的提醒邮箱
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<string, string, string>> GetCommonSysEmailFrom()
        {
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigValue<Newtonsoft.Json.Linq.JToken>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000L,
                ConfigKey = "CommonSysEmailFrom",
            });
            if (configRes.Item1)
            {
                var emall = configRes.Item2.Value<string>("Emall");
                var pwd = configRes.Item2.Value<string>("Pwd");
                var host = configRes.Item2.Value<string>("Host");
                return new Tuple<string, string, string>(emall, pwd, host);
            }
            else
            {
                return new Tuple<string, string, string>("", "", "");
            }
        }

        /// <summary>
        /// 获取发送邮箱,json,{Emall:x,Pwd:x,Host:x}
        /// </summary>
        /// <returns>emall, pwd, host</returns>
        public async Task<Tuple<string, string, string>> GetEmailFrom(long mallId, string mallExconfigKey)
        {
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigValue<Newtonsoft.Json.Linq.JToken>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = mallExconfigKey,
            });
            if (configRes.Item1)
            {
                var emall = configRes.Item2.Value<string>("Emall");
                var pwd = configRes.Item2.Value<string>("Pwd");
                var host = configRes.Item2.Value<string>("Host");
                return new Tuple<string, string, string>(emall, pwd, host);
            }
            else
            {
                return new Tuple<string, string, string>("", "", "");
            }
        }

        /// <summary>
        /// 发送系统邮件
        /// </summary>
        /// <param name="mailToArray"></param>
        /// <param name="mailCcArray"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <param name="isbodyHtml"></param>
        /// <returns></returns>
        public async Task<bool> SendSysEmail(string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, bool isbodyHtml = true)
        {
            var emailConfig = await GetCommonSysEmailFrom();
            return SendEmail(mailToArray, mailCcArray, mailSubject, mailBody, isbodyHtml, emailConfig.Item1, emailConfig.Item2, emailConfig.Item3);
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="mailFrom"></param>
        /// <param name="mailToArray"></param>
        /// <param name="mailCcArray"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <param name="mailPwd"></param>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="isbodyHtml"></param>
        /// <returns></returns>
        public bool SendEmail(string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, bool isbodyHtml, string mailFrom, string mailPwd, string host, int port = 587)
        {
            //使用指定的邮件地址初始化MailAddress实例
            MailAddress maddr = new MailAddress(mailFrom);
            //初始化MailMessage实例
            MailMessage myMail = new MailMessage();

            //向收件人地址集合添加邮件地址
            if (mailToArray != null)
            {
                for (int i = 0; i < mailToArray.Length; i++)
                {
                    myMail.To.Add(mailToArray[i].ToString());
                }
            }
            //向抄送收件人地址集合添加邮件地址
            if (mailCcArray != null)
            {
                for (int i = 0; i < mailCcArray.Length; i++)
                {
                    myMail.CC.Add(mailCcArray[i].ToString());
                }
            }
            //发件人地址
            myMail.From = maddr;
            //电子邮件的标题
            myMail.Subject = mailSubject;
            //电子邮件的主题内容使用的编码
            myMail.SubjectEncoding = System.Text.Encoding.UTF8;
            //电子邮件正文
            myMail.Body = mailBody;
            //电子邮件正文的编码
            myMail.BodyEncoding = System.Text.Encoding.UTF8;
            myMail.Priority = MailPriority.Normal;
            myMail.IsBodyHtml = isbodyHtml;
            //在有附件的情况下添加附件
            //try
            //{
            //    // 获取pdf流信息
            //    HttpWebRequest requestPdf = (HttpWebRequest)WebRequest.Create(pdfPath);
            //    var fileStream = (await requestPdf.GetResponseAsync()).GetResponseStream();
            //    Attachment attachFile = new Attachment(fileStream, Path.GetFileName(pdfPath), "application/pdf");
            //    myMail.Attachments.Add(attachFile);
            //}
            //catch (Exception err)
            //{
            //    throw new Exception("在添加附件时有错误:" + err);
            //}
            SmtpClient smtp = new SmtpClient(host, 587);
            smtp.UseDefaultCredentials = false;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            //指定发件人的邮件地址和密码以验证发件人身份
            smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPwd);
            //设置SMTP邮件服务器
            smtp.EnableSsl = true;
            try
            {
                //将邮件发送到SMTP邮件服务器
                smtp.Send(myMail);
                return true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                Console.WriteLine("发送邮件失败，出错信息是：{0}", ex);
                throw ex;
            }
            finally
            {
                smtp.Dispose();
            }
        }


        /// <summary>
        /// 查询猫酷会员预降级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<Mc.Custom.ClientApp.Service.ContractModel.Common.GetGradeChangeRuleV3ListModel>>> GetGradeChangeRuleListV3(long mallId, long userId)
        {
            var mallCard = await ClientUser_GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = mallId,
                UserID = userId
            });
            if (mallCard.Code != 1)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<Mc.Custom.ClientApp.Service.ContractModel.Common.GetGradeChangeRuleV3ListModel>>()
                {
                    Code = mallCard.Code,
                    Message = mallCard.Message
                };
            }
            var cardConfig = new List<MemberCardConfigModel>();
            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
            {
                MallID = mallId
            }) ;
            if (cardConfigRes.Code==1) {
                cardConfig = cardConfigRes.Data ?? new List<MemberCardConfigModel>();
            }
            var anyMallCardresult = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Args = new List<string>() { mallCard.Data.RefID },
                MallID = mallId,
                Method= "GetGradeChangeRuleV3List"
            });
            if (anyMallCardresult.Code == 1)
            {
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Mc.Custom.ClientApp.Service.ContractModel.Common.GetGradeChangeRuleV3ListModel>>(anyMallCardresult.Data);
                foreach (var item in result)
                {
                    var currentMemberCardConfig = changeCardConfig(cardConfig, item.CurrentMemberCardConfigID);
                    var positionMemberCardConfig = changeCardConfig(cardConfig, item.PositionMemberCardConfigID);
                    item.CurrentMemberCardConfigID = currentMemberCardConfig?.Item1??"-1";
                    item.CurrentMemberCardConfigTitle = currentMemberCardConfig?.Item2??"";
                    item.PositionMemberCardConfigID = positionMemberCardConfig?.Item1??"-1";
                    item.PositionMemberCardConfigTitle = positionMemberCardConfig?.Item2??"";
                }
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<Mc.Custom.ClientApp.Service.ContractModel.Common.GetGradeChangeRuleV3ListModel>>() { Code = anyMallCardresult.Code, Message = anyMallCardresult.Message, Data = result };
            }
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<Mc.Custom.ClientApp.Service.ContractModel.Common.GetGradeChangeRuleV3ListModel>>() { Code = anyMallCardresult.Code, Message = anyMallCardresult.Message };
        }
        /// <summary>
        ///获取会员预降级记录V3
        /// </summary>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.Common.GetMallCardPreDeConditionV3Model>> GetMallCardPreDeConditionV3(BaseMallIdUIDRequest request)
        {
            var mallCard = await ClientUser_GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (mallCard.Code != 1)
            {
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.Common.GetMallCardPreDeConditionV3Model>()
                {
                    Code = mallCard.Code,
                    Message = mallCard.Message
                };
            }
            var cardConfig = new List<MemberCardConfigModel>();
            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest()
            {
                MallID = request.Mallid
            });
            if (cardConfigRes.Code == 1)
            {
                cardConfig = cardConfigRes.Data ?? new List<MemberCardConfigModel>();
            }
            var anyMallCardresult = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
            {
                Args = new List<string>() { mallCard.Data.RefID },
                MallID = request.Mallid,
                Method = "GetMallCardPreDeConditionV3"
            });
            if (anyMallCardresult.Code == 1)
            {
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<Mc.Custom.ClientApp.Service.ContractModel.Common.GetMallCardPreDeConditionV3Model>(anyMallCardresult.Data);

                var beforeConfigResult = changeCardConfig(cardConfig, result.CardTypeBeforeID);
                var afterConfigResult = changeCardConfig(cardConfig, result.CardTypeAfterID);
                result.CardTypeAfterID = afterConfigResult?.Item1 ?? "";
                result.TitleAfter = afterConfigResult?.Item2 ?? "";
                result.CardTypeBeforeID = beforeConfigResult?.Item1 ?? "";
                result.TitleBefore = beforeConfigResult?.Item2 ?? "";
                foreach (var item in result.MallCardPreDeDetailList??new List<MallCardPreDeDetailModelV3>())
                {
                    var beforeConfig = changeCardConfig(cardConfig, item.CardTypeBeforeID);
                    var afterConfig = changeCardConfig(cardConfig, item.CardTypeAfterID);
                    item.CardTypeAfterID = afterConfig?.Item1??"";
                    item.TitleAfter = afterConfig?.Item2??"";
                    item.CardTypeBeforeID = beforeConfig?.Item1??"";
                    item.TitleBefore = beforeConfig?.Item2??"";
                }
                return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.Common.GetMallCardPreDeConditionV3Model>() { Code = anyMallCardresult.Code, Message = anyMallCardresult.Message, Data = result };
            }
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.Common.GetMallCardPreDeConditionV3Model>() { Code = anyMallCardresult.Code, Message = anyMallCardresult.Message };
        }
        /// <summary>
        /// 根据crm卡代码获取mp卡
        /// </summary>
        /// <param name="cardConfig"></param>
        /// <param name="cardCode"></param>
        /// <returns></returns>
        public Tuple<string,string> changeCardConfig(List<MemberCardConfigModel> cardConfig,string  cardCode) {
            if (string.IsNullOrEmpty(cardCode)) {
                return null;
            }
            var config = cardConfig?.Where(x => x.Code == cardCode)?.FirstOrDefault();
            if (config==null) {
                return null;
            }
            return new Tuple<string, string>(config.ID.ToString(),config.Title);
        }


        /// <summary>
        /// 会员攻略-获取升降级规则描述
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GradeMarginConditionCModelResponse> GetMallCardUpConditionV3(BaseMallIdUIDRequest request)
        {
            GradeMarginConditionCModelResponse result = new GradeMarginConditionCModelResponse();
            result.Data = new GradeMarginConditionCModel();
            if (request == null || request.Mallid < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 查询升级条件
            GradeMarginConditionModelRequest gmcRequest = new GradeMarginConditionModelRequest()
            {
                MallID = request.Mallid,
                UserID = request.UID
            };

            var gradeMarginCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(gmcRequest);
            if (gradeMarginCondition.Code == CodeEnum.Success.GetValue())
            {
                var list = gradeMarginCondition.Data;

                if (list != null && list.GradeConditionList != null && list.GradeConditionList.Count > 0)
                {

                    List<GradeConditionCModel> conditionList = new List<GradeConditionCModel>();
                    foreach (var item in list.GradeConditionList)
                    {
                        var conditionTitle = string.Empty;
                        switch (item.UpGradeTimeCondition)
                        {
                            case UpGradeTimeCondition.AllTime:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "累计积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "累计消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "累计消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.CurrentDay:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "今日积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "今日消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "今日消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.CurrentMonth:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "本月积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "本月消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "本月消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.CurrentTotalYear:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {

                                    conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = $"自升级之日起{item.GradeYearCondition.GetDesc()}内消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.FiscalYear:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "本财年积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "本财年消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "本财年消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.ForThreeMonth:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "连续三个月积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "连续三个月消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "连续三个月消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.RecentlyOneNinetyDays:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "最近90天积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "最近90天消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "最近90天消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.RecentlyOneThirtyDays:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "最近30天积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "最近30天消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "最近30天消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.RecentlyOneYear:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = "最近一年积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = "最近一年消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = "最近一年消费积分";
                                }
                                break;
                            case UpGradeTimeCondition.TotalYear:
                                if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                                {
                                    conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内积分";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                {
                                    conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内消费";
                                }
                                else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                {
                                    conditionTitle = $"办卡之日起{item.GradeYearCondition.GetDesc()}内消费积分";
                                }
                                break;
                        }

                        GradeConditionCModel condition = new GradeConditionCModel();
                        if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                        {
                            condition.ConditionValue = $"还需{item.ConditionValue}积分";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                        {
                            condition.ConditionValue = $"还需{item.ConditionValue}元";
                        }
                        else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                        {
                            condition.ConditionValue = $"还需{item.ConditionValue}消费积分";
                        }
                        condition.CurrentValue = item.CurrentConditionValue.ToString();
                        condition.ConditionNumberValue = item.ConditionSumValue.ToString();
                        condition.ConditionTitle = conditionTitle;
                        condition.ProgressRate = item.ProgressRate;
                        conditionList.Add(condition);
                    }

                    result.Data.NextMemberCardName = list.MemberCardName;
                    result.Data.GradeConditionList = conditionList;
                }
            }

            // 查询是否开启自动升降级开关
            MallCardSettingGetRequest mcsRequest = new MallCardSettingGetRequest
            {
                MallID = request.UID
            };
            var mallCardSetting = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(mcsRequest);
            if (mallCardSetting.Code == CodeEnum.Success.GetValue())
            {
                var data = mallCardSetting.Data;
                if (data != null)
                {
                    result.Data.IsCardAutoUpgrade = data.IsCardAutoUpgrade;
                    result.Data.IsCardAutoDegrade = data.IsCardAutoDegrade;
                }
            }

            // 查询会员最近一次等级变更记录
            GetGradeRecordRequest grRequest = new GetGradeRecordRequest
            {
                MallID = request.Mallid,
                UserID = request.UID
            };
            var rgResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetLastGradeRecordAsync(grRequest);
            if (rgResponse.Code == CodeEnum.Success.GetValue())
            {
                var data = rgResponse.Data;
                if (data != null)
                {
                    result.Data.GradeChangeTime = data.CreateTime;
                }
            }

            // 查询保级条件
            GetMallCardPreDeConditionRequest pdRequest = new GetMallCardPreDeConditionRequest
            {
                MallID = request.Mallid,
                UserID = request.UID
            };
            var pdResponse = await GetMallCardPreDeConditionV3(new BaseMallIdUIDRequest() { Mallid=request.Mallid,UID=request.UID});
            if (pdResponse.Code == CodeEnum.Success.GetValue())
            {
                var data = pdResponse.Data;
                if (data != null)
                {
                    var list = data.MallCardPreDeDetailList;
                    if (list != null && list.Count > 0)
                    {
                        List<GradeConditionCModel> conditionList = new List<GradeConditionCModel>();
                        list = list.Where(t => t.CardTypeAfterID == data.CardTypeAfterID).ToList();
                        foreach (var item in list)
                        {
                            var conditionTitle = string.Empty;
                            switch (item.DeGradeTimeCondition)
                            {
                                case 2:
                                    if (item.DeGradeCondition ==1)
                                    {
                                        conditionTitle = "本财年积分";
                                    }
                                    else if (item.DeGradeCondition == 4)
                                    {
                                        conditionTitle = "本财年消费积分";
                                    }
                                    else if (item.DeGradeCondition == 3)
                                    {
                                        conditionTitle = "本财年消费次数";
                                    }
                                    else if (item.DeGradeCondition == 2)
                                    {
                                        conditionTitle = "本财年消费";
                                    }
                                    break;
                                case 1:
                                    if (item.DeGradeCondition == 1)
                                    {
                                        conditionTitle = "最近一年积分";
                                    }
                                    else if (item.DeGradeCondition == 4)
                                    {
                                        conditionTitle = "最近一年消费积分";
                                    }
                                    else if (item.DeGradeCondition == 3)
                                    {
                                        conditionTitle = "最近一年消费次数";
                                    }
                                    else if (item.DeGradeCondition == 2)
                                    {
                                        conditionTitle = "最近一年消费";
                                    }
                                    break;
                                case 3:
                                    var timeStr = "";
                                    switch (item.GradeTimeYearCondition)
                                    {
                                        case 1:
                                        case 2:
                                        case 3:
                                        case 4:
                                        case 5:
                                        case 63:
                                        case 66:
                                        case 69:
                                            timeStr = ((GradeYearCondition)item.GradeTimeYearCondition).GetDesc();
                                            break;
                                        case 1000:
                                            timeStr = item.CustomNumber + "年";
                                            break;
                                        case 1001:
                                            timeStr = item.CustomNumber + "月";
                                            break;
                                        case 1002:
                                            timeStr = item.CustomNumber + "日";
                                            break;
                                        default:
                                            break;
                                    }
                                    if (item.DeGradeCondition ==1)
                                    {
                                        conditionTitle = $"变为当前等级之日起{timeStr}内积分";
                                    }
                                    else if (item.DeGradeCondition == 4)
                                    {
                                        conditionTitle = $"变为当前等级之日起{timeStr}内消费积分";
                                    }
                                    else if (item.DeGradeCondition == 3)
                                    {
                                        conditionTitle = $"变为当前等级之日起{timeStr}内消费次数";
                                    }
                                    else if (item.DeGradeCondition == 2)
                                    {
                                        conditionTitle = $"变为当前等级之日起{timeStr}内消费";
                                    }
                                    break;
                                default:
                                    break;
                            }

                            GradeConditionCModel condition = new GradeConditionCModel();
                            var conditionValue = item.ConditionValue > item.MallCardConditionValue ? item.ConditionValue - item.MallCardConditionValue : 0;
                            if (item.DeGradeCondition ==1)
                            {
                                condition.ConditionValue = $"还需{conditionValue}积分";
                            }
                            else if (item.DeGradeCondition ==2)
                            {
                                condition.ConditionValue = $"还需{conditionValue}元";
                            }
                            else if (item.DeGradeCondition ==3)
                            {
                                condition.ConditionValue = $"还需消费{conditionValue}次";
                            }
                            else if (item.DeGradeCondition == 4)
                            {
                                condition.ConditionValue = $"还需{conditionValue}消费积分";
                            }
                            condition.CurrentValue = item.MallCardConditionValue.ToString();
                            condition.ConditionNumberValue = item.ConditionValue.ToString();
                            condition.ConditionTitle = conditionTitle;
                            condition.ProgressRate = item.ConditionValue == 0 || Math.Round(360 / item.ConditionValue, 2) * item.MallCardConditionValue > 360 ? 360 : Math.Round(360 / item.ConditionValue, 2) * item.MallCardConditionValue;
                            conditionList.Add(condition);

                            result.Data.NextGradingMemberCardName = item.TitleAfter;
                        }

                        result.Data.GradingGradeConditionList = conditionList;
                    }
                }

            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MemberCardGradeChangeRuleModelResponseV3> GetGradeChangeRuleListV3(BaseMallIdUIDRequest request)
        {
            MemberCardGradeChangeRuleModelResponseV3 result = new MemberCardGradeChangeRuleModelResponseV3();
            result.Data = new MemberCardGradeChangeRuleModelV3();
            if (request == null || request.Mallid < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = request.Mallid,
            };

            MallCardSettingResponse response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 0;
                return result;
            }
            else if (response.Data.IsCardAutoUpgrade == true && response.Data.IsCardAutoDegrade == false)
            {
                result.Data.ShowType = 2;
            }
            else if (response.Data.IsCardAutoUpgrade == false && response.Data.IsCardAutoDegrade == true)
            {
                result.Data.ShowType = 3;
            }
            else
            {
                result.Data.ShowType = 1;
            }
            var gradeResult = await GetGradeChangeRuleListV3(request.Mallid,request.UID);
            if (gradeResult.Code == 1)
            {
                var list = gradeResult.Data;
                if (list != null && list.Count > 0)
                {
                    #region 获取会员卡
                    var mccRequest = new MemberCardConfigRequest()
                    {
                        MallID = request.Mallid
                    };
                    var memberCardList = new List<MemberCardConfigModel>();
                    var memberCardConfigResult = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(mccRequest);
                    if (memberCardConfigResult.Code == CodeEnum.Success.GetValue())
                    {
                        memberCardList = memberCardConfigResult.Data;
                    }

                    #endregion
                    var cardlist = list.Select(t => t.CurrentMemberCardConfigID).ToList();
                    cardlist.AddRange(list.Select(t => t.PositionMemberCardConfigID).ToList());
                    //var cardlist= list.Select(t =>t.PositionMemberCardConfigID).Distinct();
                    cardlist = cardlist.Distinct().ToList();
                    memberCardList = memberCardList.Where(t => cardlist.Contains(t.ID.ToString())).OrderBy(t => t.CardLevel).ToList();
                    if (memberCardList == null || memberCardList.Count <= 0)
                    {
                        return result;
                    }
                    result.Data.MCGradeChangeRuleList = new List<MCGradeChangeRuleModel>();
                    foreach (var card in memberCardList)
                    {
                        MCGradeChangeRuleModel mcGradeRule = new MCGradeChangeRuleModel();
                        mcGradeRule.MemberCardName = card.Title;
                        mcGradeRule.MemberCardPhoto = card.Photo;

                        //升级
                        var upgradeList = list.FindAll(x => x.PositionMemberCardConfigID == card.ID.ToString() && x.GradeType == GradeType.Upgrade.GetValue());
                        //降级
                        var degradeList = list.FindAll(x => x.CurrentMemberCardConfigID == card.ID.ToString() && x.GradeType == GradeType.Degrade.GetValue());
                        List<string> upList = new List<string>();//升级
                        List<string> deList = new List<string>();//降级
                        if (upgradeList != null && upgradeList.Count > 0 && response.Data.IsCardAutoUpgrade)
                        {
                            //var _upgradeList = upgradeList.OrderBy(x => x.PositionCardLevel);
                            foreach (var item in upgradeList)
                            {
                                if (item.GradeConditionList == null || item.GradeConditionList.Count == 0)
                                {
                                    continue;
                                }
                                var curCardTitle = string.Empty;
                                if (item.CurrentMemberCardConfigID != "-1")
                                {
                                    curCardTitle = memberCardList.FirstOrDefault(t => t.ID.ToString() == item.CurrentMemberCardConfigID)?.Title;
                                }

                                //var str = item.CurrentMemberCardConfigID == -1 ? item.PositionMemberCardConfigTitle + ": " : item.CurrentMemberCardConfigTitle + "升级为" + item.PositionMemberCardConfigTitle + ": ";
                                var subStr = curCardTitle;
                                foreach (var condition in item.GradeConditionList)
                                {
                                    //subStr += (string.IsNullOrEmpty(subStr) ? string.Empty : "或");
                                    var timeStr = "";
                                    switch (condition.GradeTimeYearCondition)
                                    {
                                        case 1:
                                        case 2:
                                        case 3:
                                        case 4:
                                        case 5:
                                        case 63:
                                        case 66:
                                        case 69:
                                            timeStr = ((GradeYearCondition)condition.GradeTimeYearCondition).GetDesc();
                                            break;
                                        case 1000:
                                            timeStr = condition.CustomNumber + "年";
                                            break;
                                        case 1001:
                                            timeStr = condition.CustomNumber + "月";
                                            break;
                                        case 1002:
                                            timeStr = condition.CustomNumber + "日";
                                            break;
                                        default:
                                            break;
                                    }
                                    switch (condition.UpGradeTimeCondition)
                                    {
                                        case 1:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 3:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"当天累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"当天累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"当天消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 4:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"当月累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"当月累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"当月消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 7:
                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 5:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"本财年累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"本财年累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"本财年消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 11:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"连续三个月累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"连续三个月累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"连续三个月消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 9:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"最近90天累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"最近90天累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"最近90天消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 8:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"最近30天累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"最近30天累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"最近30天消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 2:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"最近一年累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"最近一年累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"最近一年消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                        case 6:

                                            if (condition.UpGradeCondition == UpGradeCondition.BonusGreater.GetValue())
                                            {
                                                subStr += $"办卡之日起{timeStr}内，累计积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater.GetValue())
                                            {
                                                subStr += $"办卡之日起{timeStr}内，累计消费积分满{condition.ConditionValue}，";
                                            }
                                            else if (condition.UpGradeCondition == UpGradeCondition.MoneyGreater.GetValue())
                                            {
                                                subStr += $"办卡之日起{timeStr}内，消费满{condition.ConditionValue}元，";
                                            }

                                            break;
                                    }
                                }
                                if (!string.IsNullOrEmpty(subStr))
                                {
                                    subStr = subStr.Substring(0, subStr.Length - 1);
                                }
                                //str = str + subStr + "可升级为" + item.PositionMemberCardConfigTitle;
                                upList.Add(subStr);
                            }
                        }
                        if (degradeList != null && degradeList.Count > 0 && response.Data.IsCardAutoDegrade)
                        {
                            //var _degradeList = degradeList.OrderBy(x => x.PositionCardLevel);
                            foreach (var item in degradeList)
                            {
                                if (item.GradeConditionList == null || item.GradeConditionList.Count == 0)
                                {
                                    continue;
                                }
                                var curCardTitle = string.Empty;
                                if (item.CurrentMemberCardConfigID != "-1")
                                {
                                    curCardTitle = memberCardList.FirstOrDefault(t => t.ID.ToString() == item.CurrentMemberCardConfigID)?.Title;
                                }
                                var str = curCardTitle;
                                foreach (var condition in item.GradeConditionList)
                                {
                                    switch (condition.DeGradeTimeCondition)
                                    {
                                        case 3:
                                            var timeStr = "";
                                            switch (condition.GradeTimeYearCondition)
                                            {
                                                case 1:
                                                case 2:
                                                case 3:
                                                case 4:
                                                case 5:
                                                case 63:
                                                case 66:
                                                case 69:
                                                    timeStr = ((GradeYearCondition)condition.GradeTimeYearCondition).GetDesc();
                                                    break;
                                                case 1000:
                                                    timeStr = condition.CustomNumber + "年";
                                                    break;
                                                case 1001:
                                                    timeStr = condition.CustomNumber + "月";
                                                    break;
                                                case 1002:
                                                    timeStr = condition.CustomNumber + "日";
                                                    break;
                                                default:
                                                    break;
                                            }
                                            if (condition.DeGradeCondition == DeGradeCondition.BonusLess.GetValue())
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，累计积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess.GetValue())
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，累计消费不满{condition.ConditionValue}元，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess.GetValue())
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，累计消费次数不满{condition.ConditionValue}次，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess.GetValue())
                                            {
                                                str += $"自升级为{item.CurrentMemberCardConfigTitle}之日起{timeStr}内，累计消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }

                                            break;
                                        case 2:
                                            if (condition.DeGradeCondition == DeGradeCondition.BonusLess.GetValue())
                                            {
                                                str += $"本财年，累计积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess.GetValue())
                                            {
                                                str += $"本财年，累计消费不满{condition.ConditionValue}元，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess.GetValue())
                                            {
                                                str += $"本财年，累计消费不满{condition.ConditionValue}次，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess.GetValue())
                                            {
                                                str += $"本财年，累计消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            break;
                                        case 1:
                                            if (condition.DeGradeCondition == DeGradeCondition.BonusLess.GetValue())
                                            {
                                                str += $"最近一年，累计积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.MoneyLess.GetValue())
                                            {
                                                str += $"最近一年，累计消费不满{condition.ConditionValue}元，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeTimeLess.GetValue())
                                            {
                                                str += $"最近一年，累计消费不满{condition.ConditionValue}次，降级为{item.PositionMemberCardConfigTitle}，";
                                            }
                                            else if (condition.DeGradeCondition == DeGradeCondition.ConsumeBonusLess.GetValue())
                                            {
                                                str += $"最近一年，累计消费积分不满{condition.ConditionValue}，降级为{item.PositionMemberCardConfigTitle}，";
                                            }

                                            break;
                                    }

                                }
                                if (!string.IsNullOrEmpty(str))
                                {
                                    str = str.Substring(0, str.Length - 1);
                                }
                                deList.Add(str);
                            }
                        }

                        mcGradeRule.UpgradeList = upList;
                        mcGradeRule.DownGradeList = deList;
                        if ((mcGradeRule.UpgradeList != null && mcGradeRule.UpgradeList.Count > 0) || (mcGradeRule.DownGradeList != null && mcGradeRule.DownGradeList.Count > 0))
                        {
                            result.Data.MCGradeChangeRuleList.Add(mcGradeRule);
                        }
                    }
                }
            }
            return result;
        }



        private static readonly string Redis_Code_Prex = "GXSSO:Code_";

        /// <summary>
        /// 格信联登账户获取
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> GetGXAccountByCode(string code)
        {
            var accountId = await RedisServiceClient.CacheInstance.GetAsync<string>(Redis_Code_Prex + code);
            if (!string.IsNullOrEmpty(accountId))
                return new ContractModel.ResponseModel<string> { Data = accountId };
            // 参数加解密
            var cnf = await MallExtentionConfigService.GetMallExtentionConfigByKey(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                ConfigKey = "GeXinSSOAppParam"
            });
            if(cnf.Code!=1)
                return new ContractModel.ResponseModel<string> { Code = 0, Message = cnf.Message };
            // 加密参数
            var gxAppParam = cnf.Data.ConfigValue.ToJsonObject<GeXinSSOAppParam>();
            var appTime = DateTime.Now.ToSeconds();
            var inputBody = "";
            var signPre = $"_appId={gxAppParam.AppId}&_appSecret={gxAppParam.AppSecret}&_time={appTime}&_body={inputBody.MD5String()}";
            var sign = signPre.MD5String();
            var token_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetGXUserTokenByCode",
                Args = new List<string> { code, gxAppParam.AppId, sign, appTime}
            });
            if (token_res.Code != 1 || !token_res.Data.IsSuccess)
            {
                return new ContractModel.ResponseModel<string> { Code = 0, Message = token_res.Data.ExceptionMessage??token_res.Data.Response.GetJsonString("error_description") };
            }
            var token = token_res.Data.Response.GetJsonString("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                // token换用户
                var user_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = 777,
                    Method = "GetGXUserByToken",
                    Args = new List<string> { "Bearer " + token , gxAppParam.AppId, sign, appTime }
                });
                if (user_res.Code != 1 || !user_res.Data.IsSuccess)
                {
                    return new ContractModel.ResponseModel<string> { Code = 0, Message = token_res.Data.ExceptionMessage ?? token_res.Data.Response.GetJsonString("error_description") };
                }
                accountId = user_res.Data.Response.GetJsonString("phone");
                if (string.IsNullOrEmpty(accountId))
                {
                    return new ContractModel.ResponseModel<string> { Code = 0, Message = "用户账号未设置" };
                }
                await RedisServiceClient.CacheInstance.SetAsync(Redis_Code_Prex + code, accountId, TimeSpan.FromMinutes(100));
                return new ContractModel.ResponseModel<string> { Data = accountId };
            }

            return new ContractModel.ResponseModel<string> { Code = 0, Message = "token已失效" };
        }

    }
}

