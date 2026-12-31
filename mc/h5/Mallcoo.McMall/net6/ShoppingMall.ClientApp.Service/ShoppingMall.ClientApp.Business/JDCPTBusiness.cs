using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.CPT;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class JDCPTBusiness
    {
        #region GetInstance
        private static Lazy<JDCPTBusiness> _instance = new Lazy<JDCPTBusiness>(() => new JDCPTBusiness());

        public static JDCPTBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private JDCPTBusiness() { }

        #region init repo

        ///// <summary>
        ///// 第三方订单关联关系
        ///// </summary>
        //private OrderSkuMappingRepository OrderSkuMappingRep
        //{
        //    get
        //    {
        //        return MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>();
        //    }
        //}
        #endregion

        /// <summary>
        /// 获取开普勒订单是否可售后信息
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns>返回已申请数量</returns>
        public Result<int> CanRefund(OrderDetail orderDetail, OrderSkuMapping skuMapping)
        {
            Result<int> result = new Result<int>();
            result.Code = CodeEnum.Error;
            result.Message = "当前不可售后，请刷新后重试";

            try
            {
                long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
                long cptOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);

                #region 获取是否可售后

                CPT_GetIsCanApplyInfoRequest canApplyInfoRequest = new CPT_GetIsCanApplyInfoRequest()
                {
                    canApplyInfoParam = new CanApplyInfoParam()
                    {
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                        skuId = skuId,
                        orderId = cptOrderId
                    },
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT)
                };

                var canApplyInfoResponse = GetIsCanApplyInfoService.GetInstance.InvokeSync(canApplyInfoRequest, orderDetail.MallID, cptOrderId.ToString(), ThirdApiType.JDCPT);

                #endregion

                if (canApplyInfoResponse.code == "0" && canApplyInfoResponse.result.success)
                {
                    //目前仅支持退货，不支持换货
                    if (canApplyInfoResponse.result.data.canApply == 1 && canApplyInfoResponse.result.data.afsSupportedTypes != null && canApplyInfoResponse.result.data.afsSupportedTypes.Any(x => x.afsType == 10))
                    {
                        result.Code = CodeEnum.Success;
                        result.Message = "";
                        result.Data = canApplyInfoResponse.result.data.appliedNum;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return result;
        }

        /// <summary>
        /// 获取售后原因
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public List<CPT_GetSaleReasonBModel> GetApplyReason(OrderDetail orderDetail, OrderSkuMapping skuMapping, ProductSource3TP productSource3TP)
        {
            List<CPT_GetSaleReasonBModel> res = new List<CPT_GetSaleReasonBModel>();
            try
            {
                long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
                long cptOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);

                #region 获取售后原因

                CPT_GetApplyReasonRequest getApplyReasonRequest = new CPT_GetApplyReasonRequest()
                {
                    applyReasonParam = new ApplyReasonParam()
                    {
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                        skuId = skuId,
                        orderId = cptOrderId,
                        afsType = 10,//目前我们仅支持退货，不支持换货
                    },
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(JDCPTUtil.GetByProductSource3tp(productSource3TP))
                };

                var getApplyReasonResponse = GetApplyReasonService.GetInstance.InvokeSync(getApplyReasonRequest, orderDetail.MallID, cptOrderId.ToString(), JDCPTUtil.GetByProductSource3tp(productSource3TP));

                #endregion

                if (getApplyReasonResponse.code == "0" && getApplyReasonResponse.result.success)
                {
                    foreach (var item in getApplyReasonResponse.result.data)
                    {
                        res.Add(new CPT_GetSaleReasonBModel()
                        {
                            ApplyReasonName = item.applyReasonName,
                            ApplyReasonId = item.applyReasonId,
                            NeedUploadPic = item.needUploadPic
                        });
                    }

                }

            }
            catch (Exception)
            {
                throw;
            }

            return res;
        }

        /// <summary>
        /// 申请售后
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <param name="applyReasonName"></param>
        /// <param name="applyReasonId"></param>
        /// <param name="channelAfsApplyId"></param>
        /// <returns></returns>
        public JDCPT_Response<JDCPTResponseBase<CPT_CreateAfsApplyResponse>> CreateAfsApply(OrderDetail orderDetail, OrderSkuMapping skuMapping, int backQuantity, string applyReasonName, int applyReasonId, string channelAfsApplyId)
        {
            long skuId = Convert.ToInt64(orderDetail.ProductSpecCode);
            long cptOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);

            AfsApplyParam param = new AfsApplyParam()
            {
                applyReasonName = applyReasonName,
                applyReasonId = applyReasonId,
                pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                channelAfsApplyId = channelAfsApplyId,
                afsType = 10,
                questionPic = "",
                orderId = cptOrderId,
                skuQuantity = new CPT_SkuQuantity()
                {
                    skuId = Convert.ToInt64(orderDetail.ProductSpecCode),
                    skuName = orderDetail.ProductName + orderDetail.PropertyValueNames,
                    quantity = backQuantity,
                    afsDetailType = 10
                }
            };

            return CreateAfsApplyService.GetInstance.InvokeSync(CreateAfsApplyService.GetInstance.GetRequest(param,ThirdApiType.JDCPT), orderDetail.MallID, cptOrderId.ToString(), ThirdApiType.JDCPT);
        }

        /// <summary>
        /// 回传客户发货信息
        /// </summary>
        /// <param name="afsServiceId"></param>
        /// <param name="logisticsCompany"></param>
        /// <param name="waybillCode"></param>
        /// <returns></returns>
        public JDCPT_Response<CPT_PostBackLogisticsBillParamResponse> PostBackLogistics(string afsServiceId, string logisticsCompany, string waybillCode, long mallId)
        {
            try
            {
                CPT_PostBackLogisticsBillParamRequest request = new CPT_PostBackLogisticsBillParamRequest()
                {
                    logisticsBillParam = new LogisticsBillParam()
                    {
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                        afsServiceId = Convert.ToInt64(afsServiceId),
                        logisticsCompany = logisticsCompany,
                        waybillCode = waybillCode,
                        sendGoodsDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    },
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT)
                };

                var res = PostBackLogisticsBillParamService.GetInstance.InvokeSync(request, mallId, waybillCode, ThirdApiType.JDCPT);

                return res;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
