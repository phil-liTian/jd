using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 进件相关Service
    /// </summary>
    public interface IApplyBusinessService
    {
        /// <summary>
        /// 提交进件工单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> SubmitApplyMentOrderAsync(SubmitApplyMentOrderTask task);
        /// <summary>
        /// 验证打款金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<bool>> SubmitVerifyAmount(ApplyMentVerifyAmountRequest request);
        /// <summary>
        /// 获取商户进件相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<GetAccountApplyMessageResponse>> GetAccountApplyMessage(GetAccountApplyMessageRequest request);

        /// <summary>
        /// 维护分账关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ProfitShareRelationMaintainResponse>> SubmitAddShareProfitReceiver(ProfitShareRelationMaintainRequest request);

        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<SubmitAttachUploadResult>> SubmitAttachUpload(SubmitAttachUploadRequest request);
    }
}
