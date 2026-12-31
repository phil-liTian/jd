using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.OfflineAccountProvider
{
    /// <summary>
    /// 微信商圈线下账户签约
    /// </summary>
    [DependencyIoc(typeof(IOfflineAccountProvider), OffLinePayChannel.YunShanFuMall)]
    public class YunShanFuOfflineAccountProvider : BaseOfflineAccountProvider<YsfMallOfflinePayAccount>
    {

        public YunShanFuOfflineAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            
        }


        public override async Task<UserAuthQueryResult> QueryUserSign(long mallId, string appId, string channelUserId, long userId = 0)
        {
            //商圈查询用户授权结果
            UserAuthQueryResult response = new UserAuthQueryResult()
            {
                Message = "查询失败",
                Status= CommonResultState.Failed
            };
            //获取用户Id
            var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() };
            userReq.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel
            { MallID = mallId, ParaType = 8, ParaValue = channelUserId, RefID = "abc" });
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);

            if (userInfo.Code != 1 || userInfo.Data == null || userInfo.Data.UserBatchDic == null)
            {
                response.Message = "查询用户中心报错";
                return response;
            }
            response.UserId = userInfo.Data.UserBatchDic.Values.FirstOrDefault()?.UserID ?? 0;
            if (response.UserId <= 0)
            {
                response.Message = "用户不存在";
                return response;
            }
            response.Status = CommonResultState.Success;
            return response;
        }
        /// <summary>
        /// 标记用户签约
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        protected override async Task<SignUserAuthResponse> SignUserAuth(OfflineChannelSignRecord record)
        {
            //保存记录
            await offlineChannelSignRecordRepository.UpsertRecord(record);

            DateTime exeTime = DateTime.Now.AddDays(1).Date;

            //生成查询
            await _queryUserAuthTaskRep.AddTask(new QueryUserAuthTask()
            {
                MallID = record.MallId,
                UserID = record.UserId,
                OffLineChannel = record.OffLinePayChannel,
                OpenId = record.OpenId,
                AppId = record.AppId,
                NextExeTime = exeTime.AddMinutes(15),
                CreateTime = DateTime.Now
            }); ;
            return new SignUserAuthResponse();
        }

        /// <summary>
        /// 数据处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override OfflineChannelSignRecord ProcessData(SignUserAuthRequest request)
        {
            OfflineChannelSignRecord record = new OfflineChannelSignRecord()
            {
                MallId = request.MallID,
                UserId = request.UserId,
                OffLinePayChannel = request.OffLinePayChannel,
                OpenId = request.OpenId,
                AppId = request.AppId,
                CreateTime = DateTime.Now,
                AuthorizeState=request.AuthorizeState,
                UpdateTime=DateTime.Now
            };

            if (request.AuthorizeState == AuthorizeState.AUTHORIZED)
            {
                record.AuthorizeTime = DateTime.Now;
            }
            else if (request.AuthorizeState == AuthorizeState.DEAUTHORIZED)
            {
                record.DeauthorizeTime = DateTime.Now;
            }
            return record;
        }


        /// <summary>
        /// 查询用户待积分提交状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channelUserId"></param>
        /// <returns></returns>
        public override Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
