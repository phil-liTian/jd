using Newtonsoft.Json;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Express;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 物流
    /// </summary>
    public class ExpressBusiness
    {
        /// <summary>
        /// 序列化设置项
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        #region GetInstance
        private static Lazy<ExpressBusiness> _instance = new Lazy<ExpressBusiness>(() => new ExpressBusiness());

        public static ExpressBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ExpressBusiness()
        { }

        ExpressRepository ExpressRep
        {
            get { return RepositoryContainer.Resolve<ExpressRepository>(); }
        }

        ExpressFollowRepository ExpressFollowRep
        {
            get { return RepositoryContainer.Resolve<ExpressFollowRepository>(); }
        }
        ExpressCompanyRepository ExpressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        OrderSkuMappingRepository OrderSkuMappingRep
        {
            get { return RepositoryContainer.Resolve<OrderSkuMappingRepository>(); }
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public List<Express> GetExpressList(long uid, long orderID)
        {
            return ExpressRep.GetList(uid, orderID).ToList();
        }

        /// <summary>
        /// 根据物流Id获取其对应的物流明细
        /// </summary>
        /// <param name="expressID">物流主Id</param>
        /// <returns></returns>
        public List<ExpressFollow> GetListExpressFollow(long expressID)
        {
            return ExpressFollowRep.GetListExpressFollow(expressID).ToList();
        }

        ///// <summary>
        ///// 根据物流单号获取其对应的物流基本信息
        ///// </summary>
        ///// <param name="companyCode">物流公司编码</param>
        ///// <param name="expressNumber">物流单号</param>
        ///// <returns></returns>
        //public Express Get(string companyCode, string expressNumber)
        //{
        //    return ExpressRep.Get(companyCode, expressNumber);
        //}

        /// <summary>
        /// 根据订单Id获取物流信息
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public Express GetByOrderID(long orderId)
        {
            return ExpressRep.GetByOrderID(orderId);
        }

        /// <summary>
        /// 根据订单Id获取物流信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<Express> GetListByOrderID(long orderId, SourceType sourceType = SourceType.Shopping)
        {
            return ExpressRep.GetListByOrderID(orderId, sourceType);
        }

        /// <summary>
        /// 根据订单Id获取物流信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<Express> GetListByOrderID(List<long> orderIds, SourceType sourceType = SourceType.Shopping)
        {
            return ExpressRep.GetListByOrderID(orderIds, sourceType);
        }

        /// <summary>
        /// 根据物流单号获取其对应的物流基本信息（老版使用）
        /// </summary>
        /// <param name="companyCode">物流公司编码</param>
        /// <param name="expressNumber">物流单号</param>
        /// <returns></returns>
        public List<ExpressFollow> GetListExpressFollow(string companyCode, string expressNumber)
        {
            return ExpressFollowRep.GetListExpressFollow(companyCode, expressNumber).ToList();
        }
        /// <summary>
        /// 所有的快递公司 包含禁用
        /// </summary>
        /// <returns></returns>
        public List<ExpressCompany> ExpressCompanys()
        {
            return this.ExpressCompanyRep.GetList(null).ToList();
        }

        /// <summary>
        /// 获取京东订单物流
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public List<ExpressFollow> GetJDLogistics(long orderNo, long uid)
        {
            List<ExpressFollow> jdexpreessFollows = new List<ExpressFollow>();

            LogisticsQueryRequest request = new LogisticsQueryRequest(uid)
            {
                orderNo = orderNo.ToString()
            };

            var response = JDOrderService.GetInstance.InvokeJDAPI<LogisticsQueryResponse>(request, JDUrlConfig.LogisticsQuery);

            if (response.success)
            {
                var waybiilCode = response.value.waybillCode[0];//默认取第一条


                foreach (var orderTrack in response.value.orderTrack)
                {
                    ExpressFollow expreeFollow = new ExpressFollow()
                    {
                        ExpressID = orderNo,
                        CompanyCode = "jdzy",
                        CompanyName = waybiilCode.carrier,
                        ExpressNumber = waybiilCode.deliveryOrderId,
                        FollowTime = Convert.ToDateTime(orderTrack.msgTime),
                        ExpressContext = orderTrack.content,
                        CreateTime = DateTime.Now,
                    };

                    jdexpreessFollows.Add(expreeFollow);
                }
            }

            return jdexpreessFollows;
        }

        /// <summary>
        /// 获取开普勒订单轨迹信息
        /// </summary>
        /// <param name="jdCPTOrderId"></param>
        /// <param name="uid"></param>
        /// <returns>Item1: waybillCode运单号；Item2:logisticsName物流公司名称</returns>
        public List<Tuple<string, string, List<ExpressFollow>>> GetJDCPTLogistics(long jdCPTOrderId, long mallID, Enum.ProductSource3TP productSource3TP)
        {
            List<Tuple<string, string, List<ExpressFollow>>> result = new List<Tuple<string, string, List<ExpressFollow>>>();

            //获取开普勒订单的物流轨迹
            CPT_GetLogisticsRequest getLogisticrequest = new CPT_GetLogisticsRequest()
            {
                customerId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTCustomerID"]),
                clientPort = "",
                channelId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTChannelID"]),
                traceId = Guid.NewGuid().ToString(),
                clientIp = "127.0.0.1",
                appKey = ConfigurationManager.AppSettings["JDCPTApp_key"],
                pin = ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                orderId = jdCPTOrderId
            };

            var getLogisticresponse = GetLogisticsService.GetInstance.InvokeSync(getLogisticrequest, mallID, jdCPTOrderId.ToString(), JDCPTUtil.GetByProductSource3tp(productSource3TP));

            if (getLogisticresponse.code == "0" && getLogisticresponse.result.success)
            {
                foreach (CPT_GetLogisticsResponse resItem in getLogisticresponse.result.data)
                {
                    List<ExpressFollow> expressFollows = new List<ExpressFollow>();
                    foreach (var operatorNode in resItem.operatorNodeList)
                    {
                        ExpressFollow expreeFollow = new ExpressFollow()
                        {
                            //ExpressID = resItem.,
                            CompanyCode = "jdzy",
                            CompanyName = resItem.logisticsName,
                            ExpressNumber = resItem.waybillCode,
                            FollowTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)).AddMilliseconds(operatorNode.msgTime),// Convert.ToDateTime(),
                            ExpressContext = operatorNode.content,
                            CreateTime = DateTime.Now,
                        };

                        expressFollows.Add(expreeFollow);
                    }
                    expressFollows = expressFollows.OrderByDescending(x => x.FollowTime).ToList();
                    result.Add(new Tuple<string, string, List<ExpressFollow>>(resItem.waybillCode, resItem.logisticsName, expressFollows));
                }
            }

            return result;
        }

        /// <summary>
        /// 获取VOP订单配送信息
        /// </summary>
        /// <param name="jdCPTOrderId"></param>
        /// <param name="uid"></param>
        /// <returns>Item1: waybillCode运单号；Item2:logisticsName物流公司名称</returns>
        public List<Tuple<string, string, List<ExpressFollow>>> GetJDVOPLogistics(long mallId, long jdVOPOrderId)
        {
            List<Tuple<string, string, List<ExpressFollow>>> result = new List<Tuple<string, string, List<ExpressFollow>>>();

            JDVOPRpcResult<DeliveryInfoQueryOpenModel> getDeliveryInfoRes = JDVOPService.GetInstance.VopOrderQueryDeliveryInfo(mallId, jdVOPOrderId);

            if (getDeliveryInfoRes.Success && getDeliveryInfoRes.Result != null)
            {
                //vop订单物流不会拆分成多个物流单号，只会拆分成多个包裹且对我们是黑盒的，返回的logisticInfoList中的运单号都是一样的
                var logicInfo = getDeliveryInfoRes.Result.logisticInfoList != null ? getDeliveryInfoRes.Result.logisticInfoList.FirstOrDefault() : null;
                if (logicInfo == null)
                {
                    return result;
                }
                List<ExpressFollow> expressFollows = new List<ExpressFollow>();
                foreach (TrackInfoOrderOpenModel resItem in getDeliveryInfoRes.Result.trackInfoList)
                {
                    ExpressFollow expreeFollow = new ExpressFollow()
                    {
                        //ExpressID = resItem.,
                        CompanyCode = "jdzy",
                        CompanyName = "京东自营",
                        ExpressNumber = logicInfo.deliveryOrderId,
                        FollowTime = TimeHelper.ConvertStringToDateTime(resItem.trackMsgTime.ToString()),// Convert.ToDateTime(),
                        ExpressContext = resItem.trackContent,
                        CreateTime = DateTime.Now,
                    };

                    expressFollows.Add(expreeFollow);

                }
                expressFollows = expressFollows.OrderByDescending(x => x.FollowTime).ToList();
                result.Add(new Tuple<string, string, List<ExpressFollow>>(logicInfo.deliveryOrderId, logicInfo.deliveryCarrier, expressFollows));
            }

            return result;
        }

        /// <summary>
        /// 地址自动识别
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public ResponseModel<ExpressParserModel> ExpressParser(string address)
        {
            var res = new ResponseModel<ExpressParserModel>();
            res.Data = new ExpressParserModel();
            var tup = RegionService.GetInstance.ExpressParser(address);
            res.Data.Name = tup.Item1;
            res.Data.Phone = tup.Item2;
            res.Data.ZipCode = tup.Item7;
            res.Data.Address = tup.Item6;
            res.Data.Province = GetRegion(tup.Item3);
            res.Data.City = GetRegion(tup.Item4);
            res.Data.Area = GetRegion(tup.Item5);
            return res;
        }

        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="reg"></param>
        /// <returns></returns>
        private RegionSModel GetRegion(Region reg)
        {
            reg = reg ?? new Region();
            var region = new RegionSModel();
            region.ID = reg.ID;
            region.Name = reg.Name;
            region.ParentID = reg.ParentID;
            region.ZipCode = reg.ZipCode;
            region.Depth = reg.Depth;
            return region;
        }
    }
}
