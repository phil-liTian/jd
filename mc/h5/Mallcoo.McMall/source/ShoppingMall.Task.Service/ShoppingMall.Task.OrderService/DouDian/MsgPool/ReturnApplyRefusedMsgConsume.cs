using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian.MsgPool
{
    /// <summary>
    /// 拒绝退货申请消息
    /// </summary>
    public class ReturnApplyRefusedMsgConsume : IMsgConsume
    {
        /// <summary>
        /// 抖音配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();

        /// <summary>
        /// 售后关闭消息处理
        /// </summary>
        private RefundClosedMsgConsume refundCloseConsume => new RefundClosedMsgConsume();

        DouDianMsgTagType IMsgConsume.GetMsgTag()
        {
            return DouDianMsgTagType.doudian_refund_ReturnApplyRefused;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianRefundReturnApplyRefusedModel msgData = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianRefundReturnApplyRefusedModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(msgData.shop_id);

            //驳回退款申请
            var rejectResponse = refundCloseConsume.Reject(task.MsgID, msgData.p_id, msgData.aftersale_id, "拒绝申请退货", "拒绝退货申请消息");
            if (rejectResponse.Code != (int)Code.CodeEnum.Success)
            {
                return rejectResponse;
            }
            return JobResponse.Ok(null, "拒绝退货申请成功");
        }
    }
}
