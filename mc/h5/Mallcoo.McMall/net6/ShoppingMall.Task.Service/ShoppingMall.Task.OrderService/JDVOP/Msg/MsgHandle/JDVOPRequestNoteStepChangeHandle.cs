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
    /// 申请单环节变更消息处理
    /// </summary>
    internal class JDVOPRequestNoteStepChangeHandle : IJDVOPMsgHandle
    {
        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.RequestNoteStepChange;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            RequestNoteStepChangeModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestNoteStepChangeModel>(task.Content);

            using (UnitOfWork work = new UnitOfWork())
            {
                ReturnOrder returnOrder = work.ReturnOrderRep.GetByThirdApplyID(long.Parse(model.ThirdApplyId));
                if (returnOrder == null)
                {
                    return JobResponse.Bad(null, $"ThirdApplyId：{model.ThirdApplyId} 未获取到对应 ReturnOrder 对象");
                }

                //根据步骤做对应处理
                return HandleByApplyStep(model, work);
            }
        }

        /// <summary>
        /// 根据步骤做对应处理
        /// </summary>
        /// <param name="model"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        JobResponse<string> HandleByApplyStep(RequestNoteStepChangeModel model, UnitOfWork work)
        {
            //仅处理全部通过的场景，其它场景待接入
            if (model.ApplyStep == 60 && model.StepPassType == 10)
            {
                work.ReturnOrderRep.UpdateTPStatus(long.Parse(model.ThirdApplyId), Enum.ThirdPartyReturnOrderStatus.Approve);
                return JobResponse.Ok(null, "处理完成");
            }
            else if (model.ApplyStep == 70)
            {
                work.ReturnOrderRep.UpdateTPStatus(long.Parse(model.ThirdApplyId), Enum.ThirdPartyReturnOrderStatus.Reject);
                return JobResponse.Ok(null, "处理完成");
            }
            else {
                return JobResponse.Ok(null, $"ThirdApplyId：{model.ThirdApplyId}，ApplyStep：{model.ApplyStep} 该步骤无需处理");
            }

        }
    }
}
