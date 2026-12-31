using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 申请单维度售后退款完成消息处理
    /// </summary>
    internal class JDVOPRequestNoteRefundCompleteHandle : IJDVOPMsgHandle
    {
        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.RequestNoteRefundComplete;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            RequestNoteRefundCompleteModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestNoteRefundCompleteModel>(task.Content);
            using (UnitOfWork work = new UnitOfWork())
            {
                ReturnOrder returnOrder = work.ReturnOrderRep.GetByThirdApplyID(long.Parse(model.KaApplyId));
                if (returnOrder == null)
                {
                    return JobResponse.Bad(null, $"ThirdApplyId：{model.KaApplyId} 未获取到对应 ReturnOrder 对象");
                }

                //根据步骤做对应处理
                work.ReturnOrderRep.UpdateTPStatus(long.Parse(model.KaApplyId), Enum.ThirdPartyReturnOrderStatus.Returned);
            }

            return JobResponse.Ok(null, "处理完成");
        }
    }
}
