using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Protocol.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface IWxBusinessService
    {
        /// <summary>
        /// 微信申请进件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<MediaUploadResponse> WxMediaUpload(Protocol.MediaUploadRequest request);

        /// <summary>
        /// 异步任务创建进件工单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> CreateApplyMentOrderAsync(CreateApplyMentOrderTask task);

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ModifySettleMentResponse> ModifySettlement(Protocol.ModifySettleMentRequest request);

        /// <summary>
        /// 同步申请进件工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ApplyMentOrderResponse> CreateMallApplyMentOrderSync(Protocol.ApplyMentOrderRequest request);

        /// <summary>
        /// 查询结算账户api
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<ModifySettleMentResponse> QuerySettlementInfo(long accountId);
    }
}
