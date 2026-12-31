using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 线下签约账户基类
    /// </summary>
    public abstract class BaseOfflineAccountProvider<TAccount> : IOfflineAccountProvider where TAccount : BaseOfflinePayAccount
    {


        /// <summary>
        /// offline record
        /// </summary>
        protected readonly IOfflineChannelSignRecordRepository offlineChannelSignRecordRepository;

        /// <summary>
        /// 查询用户授权记录
        /// </summary>
        protected readonly IQueryUserAuthTaskRepository _queryUserAuthTaskRep;

        //签约流水
        protected readonly IOfflineChannelSignFlowRepository _offlineChannelSignFlowRep;


        public BaseOfflineAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            offlineChannelSignRecordRepository = ObjectFactory.GetInstance<IOfflineChannelSignRecordRepository>(_services);
            _queryUserAuthTaskRep = ObjectFactory.GetInstance<IQueryUserAuthTaskRepository>(_services);
            _offlineChannelSignFlowRep = ObjectFactory.GetInstance<IOfflineChannelSignFlowRepository>(_services);
        }

        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SignUserAuthResponse> SignUserAuth(SignUserAuthRequest request)
        {
            var record = ProcessData(request);
            return await SignUserAuth(record);
        }

        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected abstract Task<SignUserAuthResponse> SignUserAuth(OfflineChannelSignRecord record);




        /// <summary>
        /// 查询用户签约信息
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task<ChannelRspResult> DoQueryUserSign(QueryUserAuthTask task)
        {
            //商圈查询用户授权结果
            ChannelRspResult response = new ChannelRspResult()
            {
                IsSuccess = false,
                Message = "查询失败"
            };

            OfflineChannelSignRecord record = await offlineChannelSignRecordRepository.QueryPayChannelSignRecordByUserId(task.MallID, task.UserID, task.OpenId, task.OffLineChannel);
            if (record == null)
            {
                response.Message = "数据不存在";
                return response;
            }
            var result = await QueryUserSign(task.MallID, task.AppId, task.OpenId, task.UserID);

            if (result.Status == CommonResultState.Success)
            {
                if (result.AuthorizeState != AuthorizeState.None)
                {
                    record.AuthorizeState = result.AuthorizeState;
                    record.AuthorizeTime = result?.AuthorizeTime;
                    record.DeauthorizeTime = result?.DeauthorizeTime;
                }
                record.UserId = result.UserId;

                //获取用户会员信息
                var cardInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = task.MallID,
                    UserID = record.UserId,
                    ISRealBonus = false
                });
                if (cardInfo?.Code == 1)
                {
                    record.CardNo = cardInfo?.Data?.CardNo;
                }
                record.UpdateTime = DateTime.Now;
                await offlineChannelSignRecordRepository.InsertOrUpdateAsync(record, false);
                response.IsSuccess = true;
            }
            return response;
        }



        /// <summary>
        /// 查询用户签约信息
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public abstract Task<UserAuthQueryResult> QueryUserSign(long mallId, string appId, string channelUserId, long userId = 0);

        /// <summary>
        /// 数据处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual OfflineChannelSignRecord ProcessData(SignUserAuthRequest request)
        {
            ///校验用户ID
            if (request.UserId <= 0)
            {
                throw new Entity.Exceptions.McPayException(Enum.ResponseCode.OffLineUserNotExists);
            }
            OfflineChannelSignRecord record = new OfflineChannelSignRecord()
            {
                MallId = request.MallID,
                UserId = request.UserId,
                OffLinePayChannel = request.OffLinePayChannel,
                OpenId = request.OpenId,
                AppId = request.AppId,
                CreateTime = DateTime.Now,
            };
            return record;
        }

        /// <summary>
        /// 查询用户积分待提交状态
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public abstract Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request);


    }
}
