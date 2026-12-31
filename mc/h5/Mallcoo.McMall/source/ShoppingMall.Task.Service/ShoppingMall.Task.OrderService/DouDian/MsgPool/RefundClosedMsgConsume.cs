using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian.MsgPool
{
    /// <summary>
    /// 售后关闭消息
    /// </summary>
    public class RefundClosedMsgConsume : IMsgConsume
    {
        /// <summary>
        /// 抖音配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();

        /// <summary>
        /// 抖店订单仓储
        /// </summary>
        private DouDianOrderRepository douDianOrderRep => RepositoryContainer.Resolve<DouDianOrderRepository>();

        /// <summary>
        /// 抖店售后单表 仓储
        /// </summary>
        private DouDianAfterOrderRepository douDianAfterOrderRep => RepositoryContainer.Resolve<DouDianAfterOrderRepository>();

        /// <summary>
        /// 第三方退款单关联关系表
        /// </summary>
        Refund3TPMappingRepository refund3TPMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<Refund3TPMappingRepository>();
            }
        }

        DouDianMsgTagType IMsgConsume.GetMsgTag()
        {
            return DouDianMsgTagType.doudian_refund_RefundClosed;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianRefundRefundClosedModel msgData = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianRefundRefundClosedModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(msgData.shop_id);

            //驳回退款申请
            var rejectResponse = Reject(task.MsgID, msgData.p_id, msgData.aftersale_id, "买家取消申请/系统超时自动取消", "抖店售后关闭消息");
            if (rejectResponse.Code != (int)Code.CodeEnum.Success)
            {
                return rejectResponse;
            }
            return JobResponse.Ok(null, "售后关闭成功");
        }

        /// <summary>
        /// 驳回退单申请
        /// </summary>
        /// <param name="msgID">消息幂等ID</param>
        /// <param name="p_id">抖店父订单ID</param>
        /// <param name="aftersale_id">抖店售后单ID</param>
        /// <param name="reason">驳回原因</param>
        /// <param name="updateName">操作人名称</param>
        /// <returns></returns>
        public JobResponse<string> Reject(string msgID, long p_id, long aftersale_id, string reason, string updateName)
        {
            //获取其记录的抖店订单信息
            DouDianOrder doudianOrder = douDianOrderRep.GetByOrderID(p_id.ToString());
            if (doudianOrder == null || doudianOrder.McOrderID <= 0)
            {
                return JobResponse.Bad(null, $"未获取到对应的抖店订单信息 或该抖店订单未成功创建猫酷订单，抖店父订单ID：{p_id}");
            }

            //保存抖店售后单信息（重复执行校验）
            DouDianAfterOrder ddAfterOrder = douDianAfterOrderRep.GetByAfterSaleID(aftersale_id);
            if (ddAfterOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的抖店退单信息");
            }

            //获取猫酷订单数据
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.GetByID(doudianOrder.McOrderID);
            }

            foreach (var skuOrder in ddAfterOrder.OrderInfo.SkuOrderInfoList)
            {
                //没有成功在猫酷系统中创建过对应退单的无需处理
                if (skuOrder.McReturnOrderID <= 0 || skuOrder.McReturnOrderDetailID <= 0)
                {
                    Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_xxxxxxxx]—{msgID}—该抖店退单未成功在猫酷创建对应退单，SkuOrderID：{skuOrder.SkuOrderID}");
                    continue;
                }

                //取消开普勒的售后申请单
                JDCPTCancelAfsOrder(msgID, order, skuOrder.McReturnOrderID);

                //驳回猫酷退单
                var rejectMcReturnOrderResponse = RejectMcReturnOrder(skuOrder.McReturnOrderID, reason, updateName);
                if (rejectMcReturnOrderResponse.Code != (int)Code.CodeEnum.Success)
                {
                    return JobResponse.Bad(null, $"驳回猫酷退单失败（code：{rejectMcReturnOrderResponse.Code}，msg：{rejectMcReturnOrderResponse.Message}），ReturnOrderID：{skuOrder.McReturnOrderID}");
                }
            }

            return JobResponse.Ok(null, "驳回成功");
        }


        /// <summary>
        /// 驳回猫酷退单
        /// </summary>
        /// <param name="returnOrderID">退单ID</param>
        /// <param name="reason">驳回原因</param>
        /// <param name="updateName">操作人名称</param>
        /// <returns></returns>
        private JobResponse<string> RejectMcReturnOrder(long returnOrderID, string reason, string updateName)
        {
            var request = new ContractModel.ReturnOrder.RefundOrderRejectRequest()
            {
                ReturnOrderID = returnOrderID,
                Reason = reason,
                UpdateID = 1,
                UpdateName = updateName,
                Timestamp = DateTime.UtcNow.ToString()
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            var response = ShoppingMall.Service.Client.APIClient.GetInstance.RefundOrderRejectSigned(request);
            return JobResponse.Create(null, response.Code, response.Message);
        }

        /// <summary>
        /// 取消京东开普勒售后单
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="order"></param>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        private JobResponse<string> JDCPTCancelAfsOrder(string msgID, Order order, long returnOrderID)
        {
            if (order.ProductSource3TP != Enum.ProductSource3TP.JDCPT)
            {
                return JobResponse.Ok(null, "非京东开普勒订单，无需取消售后单");
            }

            var refund3TPMappings = refund3TPMappingRep.GetList(x => x.ReturnOrderID == returnOrderID);
            if (refund3TPMappings.Count == 0)
            {
                return JobResponse.Bad(null, $"未获取到对应的第三方退单映射关系，ReturnOrderID：{returnOrderID}");
            }

            foreach (var refund3TPMapping in refund3TPMappings)
            {
                refund3TPMappingRep.UpdateOne(x => x.ID == refund3TPMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Reject));

                //正常来说每一条Refund3TPMapping都会有消息通知赋值serviceID，
                //但是不知道为什么抖店创建的订单不一定有，所以此处额外处理，有则取消，没有则不管（后续如果有问题可能需要人工处理）
                if (string.IsNullOrWhiteSpace(refund3TPMapping.ServiceID))
                {
                    Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_xxxxxxxx]—{msgID}—Refund3TPMapping上没有对应ServiceID，Refund3TPMapping.ID：{refund3TPMapping.ID}");
                    continue;
                }
                #region 取消开普勒售后单
                CPT_CancelAfsServiceRequest cancelAfsServiceRequest = new CPT_CancelAfsServiceRequest()
                {
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                    cancelAfsServiceParam = new CancelAfsServiceParam()
                    {
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                        afsServiceId = Convert.ToInt64(refund3TPMapping.ServiceID)
                    }
                };
                var saleCancelRes = CancelAfsServiceService.GetInstance.InvokeSync(cancelAfsServiceRequest, order.MallID, refund3TPMapping.ServiceID, ThirdApiType.JDCPT);
                Loger.GetInstance.LogInfo($"抖店消息处理[doudian_refund_xxxxxxxx]—{msgID}—开普勒售后单取消结果：{saleCancelRes.apiResult}");
                #endregion
            }

            return JobResponse.Ok(null, "京东开普勒订单取消完成");
        }
    }
}
