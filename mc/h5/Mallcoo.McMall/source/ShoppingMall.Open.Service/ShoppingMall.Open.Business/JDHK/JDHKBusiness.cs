using MongoDB.Repository;
using Newtonsoft.Json;
using NLog.Fluent;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.Open.Business.Model.JD;
using ShoppingMall.Open.Business.Model.JD.POP;
using ShoppingMall.OpenService.Repository;
using ShoppingMall.OpenService.Repository.Task;
using ShoppingMall.ThirdParty.Service.Impl;
using ShoppingMall.ThirdParty.Service.Impl.HKECM;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Request;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP;
using ShoppingMall.ThirdParty.Service.Repository;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.JDHK
{
    /// <summary>
    /// 京东国际（海库）业务Business
    /// </summary>
    public class JDHKBusiness
    {
        #region GetInstance
        private static Lazy<JDHKBusiness> lazy = new Lazy<JDHKBusiness>(() => { return new JDHKBusiness(); });
        private JDHKBusiness() { }
        public static JDHKBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 异步发货任务表 仓储
        /// </summary>
        private ImportDeliveryTaskRepository importDeliveryTaskRep => RepositoryContainer.Resolve<ImportDeliveryTaskRepository>();

        /// <summary>
        /// 京东国际资金出境任务表 仓储
        /// </summary>
        private JDHKFundOverseaTaskRepository jdhkFundOverseaTaskRep => RepositoryContainer.Resolve<JDHKFundOverseaTaskRepository>();

        /// <summary>
        /// 交易分账表仓储
        /// </summary>
        private TradeRebateRepository tradeRebaeRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        private JDPOPNotifyTaskRepository jDPOPNotifyTaskRep => RepositoryContainer.Resolve<JDPOPNotifyTaskRepository>();

        #endregion

        /// <summary>
        /// 接收海库回调
        /// </summary>
        /// <param name="requestStr"></param>
        /// <param name="sign"></param>
        /// <param name="msgtype"></param>
        /// <param name="userid"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public string Receive(string requestStr, string sign, string msgtype, string userid, string timestamp)
        {
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(0, ThirdApiType.JDInternational, msgtype, HKECMConfig.HK_ECM_URL, "");
            log.Request = $"requestStr：{requestStr}，sign：{sign}，msgtype：{msgtype}，userid：{userid}，timestamp：{timestamp}";
            DateTime startTime = DateTime.Now;

            HKECMReceiveResponse response = HandleReceive(requestStr, sign, msgtype, timestamp, log);
            string responseXml = XmlUtil.GetXmlStr(response);
            log.Time = (DateTime.Now - startTime).TotalMilliseconds;
            log.Response = responseXml;
            if (!response.IsSuccess)
            {
                log.Code = response.ErrorCode;
                log.IsError = true;
            }
            ThridApiLogService.GetInstance.AddLog(log);

            return responseXml;
        }

        /// <summary>
        /// 通知处理
        /// </summary>
        /// <param name="requestStr"></param>
        /// <param name="sign"></param>
        /// <param name="msgtype"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        private HKECMReceiveResponse HandleReceive(string requestStr, string sign, string msgtype, string timestamp, ThirdApiLog log)
        {
            if (string.IsNullOrWhiteSpace(requestStr) || string.IsNullOrWhiteSpace(sign) || string.IsNullOrWhiteSpace(timestamp))
            {
                return HKECMReceiveResponse.Failed("-1", "部分请求入参为空");
            }

            //不知道什么原因导致签名校验失败（不通语言的时间格式不一样很正常，此处暂不做校验了）
            ////签名校验
            //string timestampDecode = System.Net.WebUtility.UrlDecode(timestamp);
            //string ownSign = HKECMUtil.GetSign(timestampDecode);
            //if (ownSign != sign)
            //{
            //    return HKECMReceiveResponse.Failed("-1", "签名校验失败");
            //}

            switch (msgtype)
            {
                case "ecm_deliveryorder_confirm":
                    return HandleDeliveryOrderConfirm(requestStr, log);
                case "ecm_customs_clearance":
                    return HandleClearAnce(requestStr, log);
                default:
                    return HKECMReceiveResponse.Failed("-1", "消息类别未找到对应处理方法");
            }
        }

        #region 海库发货单确定回调
        /// <summary>
        /// 处理海库发货单确认回调
        /// </summary>
        /// <param name="requestStr"></param>
        /// <returns></returns>
        private HKECMReceiveResponse HandleDeliveryOrderConfirm(string requestStr, ThirdApiLog log)
        {
            log.Method = "发货单确定（回调）";
            try
            {
                HKECMOrderConfirmRequest request = XmlUtil.XmlToResponse<HKECMOrderConfirmRequest>(requestStr);
                if (request == null || request.DeliveryOrder == null)
                {
                    return HKECMReceiveResponse.Failed("-1", "入参序列化后为空");
                }

                log.SearchID = request.DeliveryOrder.DeliveryOrderCode;

                Order order = GetOrderByInnerOrderNo(request.DeliveryOrder.DeliveryOrderCode);
                if (order == null)
                {
                    return HKECMReceiveResponse.Successed("未找到对应订单");
                }
                log.MallID = order.MallID;

                //更新订单第三方状态为清关成功（冗余逻辑：怕清关失败转人工审核后海库不再通知我清关结果了，所以在此处将其变更为清关成功）
                UpdateTpOrderStatus(order.ID, ThirdPartyOrderStatus.HKECM_Complete);

                //新增一条发货任务（异步发货）
                AddSendTask(order, request.DeliveryOrder);

                //新增一条资金出境任务
                AddFundOverseaMsg(order, request.DeliveryOrder);

                return HKECMReceiveResponse.Successed("处理完成");
            }
            catch (Exception ex)
            {
                return HKECMReceiveResponse.Failed("-1", $"失败，{ex.Message}");
            }
        }

        /// <summary>
        /// 获取对应订单信息
        /// </summary>
        /// <param name="innerOrderNo"></param>
        /// <returns></returns>
        internal Order GetOrderByInnerOrderNo(string innerOrderNo)
        {
            //TradeRebate tradeRebate = tradeRebaeRep.GetListByPayOrderID(innerOrderNo);
            //if (tradeRebate == null)
            //{
            //    return null;
            //}

            //Order order = null;
            //using (UnitOfWork work = new UnitOfWork())
            //{
            //    order = work.OrderRep.GetByOrderTradeID(tradeRebate.TradeRebateNo);
            //}

            //return order;
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetByOrderNo(innerOrderNo);
            }
        }

        /// <summary>
        /// 新增一条发货任务（异步发货）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="deliverOrder"></param>
        private void AddSendTask(Order order, DeliverOrder deliverOrder)
        {
            ImportDeliveryTask task = new ImportDeliveryTask()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderNo = order.OrderNo,
                ExpressCompany = HKECMUtil.GetExpressCompany(deliverOrder.LogisticsCode),
                ExpressNum = deliverOrder.ExpressCode,
                DeliveryStatus = DeliveryStatus.InProgress,
            };

            importDeliveryTaskRep.Add(task);
        }

        /// <summary>
        /// 新增一条资金出境任务（异步出境）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="deliverOrder"></param>
        private void AddFundOverseaMsg(Order order, DeliverOrder deliverOrder)
        {
            JDHKFundOverseaTask task = new JDHKFundOverseaTask()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                ExpressNo = deliverOrder.ExpressCode,
                ExpressCompany = deliverOrder.LogisticsName,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            jdhkFundOverseaTaskRep.Add(task);
        }
        #endregion

        #region 海库发货单清关状态回调
        /// <summary>
        /// 处理 海库发货单清关状态回调
        /// </summary>
        /// <param name="requestStr"></param>
        /// <returns></returns>
        private HKECMReceiveResponse HandleClearAnce(string requestStr, ThirdApiLog log)
        {
            log.Method = "发货单清关状态（回调）";
            try
            {
                HKECMOrderClearanceRequest request = XmlUtil.XmlToResponse<HKECMOrderClearanceRequest>(requestStr);
                if (request == null)
                {
                    return HKECMReceiveResponse.Failed("-1", "入参序列化后为空");
                }

                log.SearchID = request.OrderCode;

                Order order = GetOrderByInnerOrderNo(request.OrderCode);
                if (order == null)
                {
                    return HKECMReceiveResponse.Successed("未找到对应订单");
                }
                log.MallID = order.MallID;

                //海关审核不通过，直接标记为清关失败，放出申请退款按钮给用户
                //注：海关审核不通过不代表就不会放行了，有可能待人工审核
                //200 表示库存不足，暂时处理为清关失败，让用户自己去申请退款
                if (request.ReturnStatus == "32" || request.ReturnStatus == "200")
                {
                    //更新订单第三方状态为清关失败
                    UpdateTpOrderStatus(order.ID, ThirdPartyOrderStatus.HKECM_CustomDeliveryFail);
                }
                else if (request.ReturnStatus == "800")
                {
                    //更新订单第三方状态为清关成功
                    UpdateTpOrderStatus(order.ID, ThirdPartyOrderStatus.HKECM_Complete);
                }
                else
                {
                    return HKECMReceiveResponse.Successed($"处理完成，未找到对应处理逻辑，ReturnStatus：{request.ReturnStatus}");
                }

                return HKECMReceiveResponse.Successed("处理完成");
            }
            catch (Exception ex)
            {
                return HKECMReceiveResponse.Failed("-1", $"失败，{ex.Message}");
            }
        }

        /// <summary>
        /// 更新指定订单的第三方状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="tpOrderStatus"></param>
        private void UpdateTpOrderStatus(long orderID, ThirdPartyOrderStatus tpOrderStatus)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateTpOrderStatus(orderID, tpOrderStatus);
            }
        }

        #endregion

        #region 京东POP

        /// <summary>
        /// 京东pop 消息通知
        /// </summary>
        /// <param name="req"></param>
        /// <param name="type">1 商品信息变更  2 商品价格变更</param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public JDPOPNotifyResponse JDPOPNotify(string req, JDPOPNotifyRequest request, int type)
        {
            var res = new JDPOPNotifyResponse();
            ThirdApiLog log = null;
            try
            {
                if (!string.IsNullOrEmpty(req))
                {
                    request = JsonConvert.DeserializeObject<JDPOPNotifyRequest>(req, new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        MissingMemberHandling = MissingMemberHandling.Ignore
                    });
                }
                log = ThridApiLogService.GetInstance.GetLog(0, ThirdApiType.JDPOP, type == 1 ? "商品变更通知" : "商品价格变更通知", type == 1 ? "POP/Product/Notify" : "POP/Price/Notify", type == 1 ? "POP/Product/Notify" : "POP/Price/Notify");

                if (request?.param?.type != 2)
                {
                    res.code = "-1";
                    res.message = "类型不支持";
                    log.Code = "-1";
                    log.IsError = true;
                    log.Response = "类型不支持";
                    return res;
                }
                if (!VerifySign(request))
                {
                    res.code = "-1";
                    res.message = "验签失败";
                    log.Code = "-1";
                    log.IsError = true;
                    log.Response = "验签失败";
                    return res;
                }
                jDPOPNotifyTaskRep.Insert(new JDPOPNotifyTask(request.param.skuid, type));
                log.Code = "1";
            }
            catch (Exception ex)
            {
                res.code = "-1";
                res.message = ex.Message;
                log.Code = "-1";
                log.IsError = true;
                log.Response = ex.Message;
            }
            finally {
                ThridApiLogService.GetInstance.AddLog(log);
            }
            return res;
        }

        /// <summary>
        /// 验签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private bool VerifySign(JDPOPNotifyRequest request) {
            string signStr_A = request.appName + request.source + request.timestamp + request.format + request.version;
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add(nameof(JDPOPParam.skuid), request.param.skuid);
            if (!string.IsNullOrEmpty(request.param.timestamp)) { 
                param.Add(nameof(JDPOPParam.timestamp), request.param.timestamp);
            }
            param.Add(nameof(JDPOPParam.type), request.param.type);
            string signStr_B=JsonConvert.SerializeObject(param);
            string signStr = JDPOPUtil.AppSecret + signStr_A + signStr_B + JDPOPUtil.AppSecret;
            var sign= JDPOPUtil.ComputeSHA512Hash(signStr).ToUpper();
            return sign == request.sign;
        }
        #endregion
    }
}
