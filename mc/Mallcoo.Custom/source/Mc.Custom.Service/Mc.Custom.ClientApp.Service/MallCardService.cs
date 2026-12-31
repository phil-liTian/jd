using Mc.Custom.ClientApp.Repository.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.Invite;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.MallCard;
using MongoDB.Repository;
using System;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class MallCardService
    {
        private static MallCardGradeChangeRepo mallCardGradeChangeRepo => RepositoryContainer.Resolve<MallCardGradeChangeRepo>();

        /// <summary>
        /// 消息订阅-会员退货退积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQReturnConsumeBonus(MQReturnConsumeBonusRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQReturnConsumeBonus", request.MallType).Execute(request)) as MQNoResultResponse;
        }

        /// <summary>
        /// 消息订阅-会员状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQMallCardChangeStatus(MQMallCardChangeStatusRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQMallCardChangeStatus", request.MallType).Execute(request)) as MQNoResultResponse;
        }

        /// <summary>
        /// 消息订阅-用户状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQUserChangeStatus(MQUserChangeStatusRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQUserChangeStatus", request.MallType).Execute(request)) as MQNoResultResponse;
        }

        /// <summary>
        /// 消息订阅-用户注销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> MQUserLoginOff(MQUserLoginOffRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQUserLoginOff", request.MallType).Execute(request)) as MQNoResultResponse;
        }

        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            //根据商场类型选择处理方式

            return (await ConsumeMQ.ConsumeMQFactory("MQOpenOrBindingMallCard", request.MallType).Execute(request)) as MQOpenOrBindingMallCardResponse;
        }
        public static async Task<MQOpenOrBindingMallCardResponse> MQItcBingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await OpenOrTieCardMallCardService.MQOpenOrBinding_ItcCardRegister(request);
        }

        public static async Task<MQNoResultResponse> MQGradeChange(MQGradeChangeRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQGradeChange", request.MallType).Execute(request)) as MQNoResultResponse;
            #region 注释
            ////根据商场类型选择处理方式

            //switch (request.MallType)
            //{
            //    //银联支付即会员
            //    case "UnionPay":
            //        return await UnionPayMQGradeChange(request);
            //    case "BFC":
            //        return await BFCMQGradeChange(request);
            //    case "BFCZy":
            //        return await BFCZyMQGradeChange(request);
            //    //兴业太古汇
            //    case "XYTGH":
            //        return await XYTGHMQGradeChange(request);
            //    case "ChangShaJinMaoCity":
            //        return await GradeChangeMallCardService.MQGradeChange_ChangShaJinMaoCity(request);
            //    //新天地
            //    case "IXinTianDI":
            //        return await GradeChangeMallCardService.MQGradeChange_XinTianDI(request);
            //} 
            #endregion

        }
        private static async Task<MQNoResultResponse> XYTGHMQGradeChange(MQGradeChangeRequest request)
        {
            return await XYTGHService.MQGradeChange(request);
        }

        public static async Task<MQNoResultResponse> MQBonusChange(MQBonusChangeRequest request)
        {
            //根据商场类型选择处理方式
            var lockKey = $"MQBonusChange:{request.MallType}:{request.Data.EventID}";
            // 加分布式锁
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(lockKey, 1, TimeSpan.FromMinutes(2));
            if (!isLock)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1, Message = "重复调用" };
            return (await ConsumeMQ.ConsumeMQFactory("MQBonusChange", request.MallType).Execute(request)) as MQNoResultResponse;
            //switch (request.MallType)
            //{
            //    //银联支付即会员
            //    case "UnionPay":
            //        return await UnionPayMQBonusChange(request);
            //}
        }

        public static async Task<MQNoResultResponse> MQPerfectUserInfo(MQPerfectUserInfoRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQPerfectUserInfo", request.MallType).Execute(request)) as MQNoResultResponse;
            //switch (request.MallType)
            //{
            //    case "WY-CDWH":
            //        return await WYService.CDWHWYPerfectUserInfo(request);
            //    case "GardenCity":
            //        return await GardenCityService.MQPerfectUserInfo(request);
            //}
        }

        //public static async Task<ClientUser.Service.ContractModel.ResponseModel> OpenMallCard()
        //{
        //    await ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new ClientUser.Service.ContractModel.CreateMallCardForOpenRequest()
        //    {
        //        //DataSource = Mall.Enum.DataSource.AliPay;
        //    });
        //}
        /// <summary>
        /// 新天地
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> XTDMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await XTDService.MQOpenOrBindingMallCard(request);
        }

        /// <summary>
        /// 北京金融街
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> BJJRJMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await BJJRJService.MQOpenOrBindingMallCard(request.Data);
        }

        /// <summary>
        /// 复兴集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> FXDCMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await FXDCService.MQOpenOrBindingMallCard(request.Data);
        }


        private static async Task<MQOpenOrBindingMallCardResponse> UnionPayMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await UnionPayService.MQOpenOrBindingMallCard(request);
        }

        private static async Task<MQNoResultResponse> UnionPayMQBonusChange(MQBonusChangeRequest request)
        {
            return await UnionPayService.MQBonusChange(request);
        }

        #region BFC

        /// <summary>
        /// BFC 11151
        /// 开卡绑卡订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> BFCVipMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await BFCVipService.BFCMQOpenOrBindingMallCard(request.Data);
        }

        /// <summary>
        /// BFC自营 11216
        /// 开卡绑卡订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> BFCZyVipMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await BFCVipService.BCFZyMQOpenOrBindingMallCard(request.Data);
        }


        #endregion

        /// <summary>
        /// 兴业太古汇
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> XYTGHMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await XYTGHService.MQOpenOrBindingMallCard(request);
        }


        public static async Task GradeChangeSave(MallCardGradeChange entity)
        {
            if (entity.ID == 0)
            {
                await mallCardGradeChangeRepo.InsertAsync(entity);
            }
            else
            {
                await mallCardGradeChangeRepo.UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }

        public static async Task<GetMallCardGradeChangeResponse> GetLastMallCardGradeChange(GetMallCardGradeChangeRequest request)
        {
            var result = new GetMallCardGradeChangeResponse();
            var data = await mallCardGradeChangeRepo.GetAsync(request.MallID, request.UID);
            if (data == null)
            {
                result.Code = 0;
                result.Message = "无记录";
            }
            else
            {
                result.Data = new GetMallCardGradeChangeModel()
                {
                    ID = data.ID,
                    CardNo = data.CardNo,
                    MallID = data.MallID,
                    UID = data.UID,
                    Desc = data.Desc,
                    EventID = data.EventID,
                    Type = data.Type,
                    GradeChangeTime = data.GradeChangeTime,
                    NewMallCardTitle = data.NewMallCardTitle,
                    NewMallCardTypeID = data.NewMallCardTypeID,
                    OldMallCardTitle = data.OldMallCardTitle,
                    OldMallCardTypeID = data.OldMallCardTypeID,
                };
            }
            return result;
        }

        public static async Task<GetMallCardGradeChangeResponse> GetLastMallCardGradeChange(System.Linq.Expressions.Expression<Func<MallCardGradeChange, bool>> expWhere)
        {
            var result = new GetMallCardGradeChangeResponse();
            var data = await mallCardGradeChangeRepo.GetAsync(expWhere, sortExp: o => o.GradeChangeTime, sortType: SortType.Descending);
            if (data == null)
            {
                result.Code = 0;
                result.Message = "无记录";
            }
            else
            {
                result.Data = new GetMallCardGradeChangeModel()
                {
                    ID = data.ID,
                    CardNo = data.CardNo,
                    MallID = data.MallID,
                    UID = data.UID,
                    Desc = data.Desc,
                    EventID = data.EventID,
                    Type = data.Type,
                    GradeChangeTime = data.GradeChangeTime,
                    NewMallCardTitle = data.NewMallCardTitle,
                    NewMallCardTypeID = data.NewMallCardTypeID,
                    OldMallCardTitle = data.OldMallCardTitle,
                    OldMallCardTypeID = data.OldMallCardTypeID,
                };
            }
            return result;
        }


        /// <summary>
        /// 上宾生活广场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static async Task<MQOpenOrBindingMallCardResponse> SBSHGCMQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {

            var result = new ContractModel.MallCard.MQOpenOrBindingMallCardResponse() { };

            #region 邀请
            //邀请 和 被邀请 发放奖励
            var res = await InviteService.SBSHGCInviteSuccess(new InvitSuccessRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UID,
                InvitedUID = request.Data.InvitedUID,
                Mobile = request.Data.Mobile,
                UserName = request.Data.UserName,
                CardNo = request.Data.CardNo,
                RefID = request.Data.RefID,
                ApplyTime = request.Data.ApplyTime.Value,
                CreateTime = request.Data.CreateTime,
            });

            //处理返回code，当有多个处理时需注意
            if (res.Code != 1)
            {
                result.Code = res.Code;
            }
            result.Message = res.Message;
            //result.Message += (" | " + res.Message);

            #endregion

            return result;

        }
        #region 手机号变更订阅
        /// <summary>
        /// 手机号变更订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQUserMobileChangeResponse> MQUserMobileChange(MQUserMobileChangeRequest request)
        {
            return (await ConsumeMQ.ConsumeMQFactory("MQUserMobileChange", request.MallType).Execute(request)) as MQUserMobileChangeResponse;
        }
        #endregion
    }
}
