using Jd.Api;
using Jd.Api.Domain;
using Jd.Api.Request;
using Jd.Api.Response;
using Jd.Api.Util;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP
{
    /// <summary>
    /// jd vop 对接service
    /// </summary>
    public class JDVOPService
    {
        #region GetInstance
        private static Lazy<JDVOPService> _instance = new Lazy<JDVOPService>(() => new JDVOPService());
        public static JDVOPService GetInstance => _instance.Value;
        #endregion


        /// <summary>
        /// 第三方账户配置
        /// </summary>
        private ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();

        private WebUtils webUtils = new WebUtils();

        #region token相关
        /// <summary>
        /// 根据code获取token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public AccessTokenModel GetToken(string code)
        {
            string url = $"{JDVOPConstant.AUTHORIZE_URL}access_token?app_key={JDVOPConfig.AppKey}&app_secret={JDVOPConfig.AppSecret}&grant_type=authorization_code&code={code}";
            return JDVOPCommon.OAuth(url, "access_token", code);
        }

        /// <summary>
        /// 刷新token
        /// </summary>
        /// <returns></returns>
        public AccessTokenModel Refresh_Token()
        {
            ThirdSecretKey tsKey = thirdSecretKeyRep.GetByThird(Enum.ThirdApiType.JDVOP);
            if (tsKey == null)
            {
                return new AccessTokenModel() { Code = "-1", Msg = "未获取到对应的 ThirdSecretKey 配置" };
            }

            string url = $"{JDVOPConstant.AUTHORIZE_URL}refresh_token?app_key={JDVOPConfig.AppKey}&app_secret={JDVOPConfig.AppSecret}&grant_type=refresh_token&refresh_token={tsKey.Refresh_Token}";
            return JDVOPCommon.OAuth(url, "refresh_token", tsKey.Refresh_Token);
        }
        #endregion

        #region 收货地址相关
        /// <summary>
        /// 地址详情转换为京东地址编码
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="addressDetailStr">详细地址字符串</param>
        /// <returns></returns>
        public JDVOPRpcResult<QueryAreaFourIdOpenRespModel> QueryAreaIdByDetailStr(long mallID, string addressDetailStr)
        {
            VopAddressConvertFourAreaByDetailStrRequest request = new VopAddressConvertFourAreaByDetailStrRequest
            {
                addressDetailStr = addressDetailStr
            };

            return JDVOPCommon.Execute<VopAddressConvertFourAreaByDetailStrResponse, QueryAreaFourIdOpenRespModel>(request, mallID, addressDetailStr);
        }
        #endregion

        #region 商品相关
        /// <summary>
        /// 搜索商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword">关键字</param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public JDVOPRpcResult<GoodsSearchModel> GoodsSearchSku(long mallID, string keyword, int pageSize, int pageIndex)
        {
            VopGoodsSearchSkuRequest request = new VopGoodsSearchSkuRequest()
            {
                keyword = keyword,
                pageIndex = pageIndex.ToString(),
                pageSize = pageSize.ToString()
            };

            JDVOPRpcResult<GoodsSearchModel> response = JDVOPCommon.Execute<VopGoodsSearchSkuResponse, GoodsSearchModel>(request, mallID, keyword);
            return response;
        }

        /// <summary>
        /// 商品可采校验接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIdList">规格ID集合</param>
        /// <returns></returns>
        public JDVOPRpcResult<List<GetSkuCanSaleModel>> GetSkusAllSaleState(long mallID, List<SkuNumBaseGoodsReq> skuNumInfoList, AreaBaseInfoGoodsReq areaInfo)
        {
            VopGoodsGetSkusAllSaleStateRequest request = new VopGoodsGetSkusAllSaleStateRequest()
            {
                getStockByIdGoodsReq = new GetStockByIdGoodsReq()
                {
                    skuNumInfoList = skuNumInfoList,
                    areaInfo = areaInfo
                }
            };

            return JDVOPCommon.Execute<VopGoodsGetSkusAllSaleStateResponse, List<GetSkuCanSaleModel>>(request, mallID);
        }

        /// <summary>
        /// 验证商品可售性
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        public JDVOPRpcResult<List<CheckSkuSaleGoodsModel>> CheckSkuSaleList(long mallID, IEnumerable<string> skuIds)
        {
            VopGoodsCheckSkuSaleListRequest request = new VopGoodsCheckSkuSaleListRequest()
            {
                skuId = string.Join(",", skuIds)
            };

            return JDVOPCommon.Execute<VopGoodsCheckSkuSaleListResponse, List<CheckSkuSaleGoodsModel>>(request, mallID, request.skuId);
        }


        /// <summary>
        /// 批量获取库存接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public JDVOPRpcResult<List<GetNewStockByIdModel>> GetNewStockById(long mallID, AreaBaseInfoGoodsReq areaInfo, List<SkuNumBaseGoodsReq> skuNumInfoList)
        {
            VopGoodsGetNewStockByIdRequest request = new VopGoodsGetNewStockByIdRequest()
            {
                getStockByIdGoodsReq = new GetStockByIdGoodsReq()
                {
                    areaInfo = areaInfo,
                    skuNumInfoList = skuNumInfoList
                }
            };

            return JDVOPCommon.Execute<VopGoodsGetNewStockByIdResponse, List<GetNewStockByIdModel>>(request, mallID, skuNumInfoList.FirstOrDefault()?.skuId);
        }

        /// <summary>
        /// 查询同类商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuID">商品ID</param>
        /// <returns></returns>
        public JDVOPRpcResult<List<GetSimilarSkuGoodsModel>> GetSimilarSkuList(long mallID, string skuID)
        {
            VopGoodsGetSimilarSkuListRequest request = new VopGoodsGetSimilarSkuListRequest()
            {
                skuId = skuID
            };

            return JDVOPCommon.Execute<VopGoodsGetSimilarSkuListResponse, List<GetSimilarSkuGoodsModel>>(request, mallID, request.skuId);
        }

        /// <summary>
        /// 查询商品图片
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIDList">商品ID列表</param>
        /// <returns></returns>
        public JDVOPRpcResult<List<GetSkuImageGoodsModel>> GetSkuImageList(long mallID, IEnumerable<string> skuIDList)
        {
            VopGoodsGetSkuImageListRequest request = new VopGoodsGetSkuImageListRequest()
            {
                skuId = string.Join(",", skuIDList)
            };

            return JDVOPCommon.Execute<VopGoodsGetSkuImageListResponse, List<GetSkuImageGoodsModel>>(request, mallID, request.skuId);
        }

        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuID">商品编号</param>
        /// <returns></returns>
        public JDVOPRpcResult<GetSkuPoolInfoGoodsModel> GetSkuDetailInfo(long mallID, string skuID)
        {
            VopGoodsGetSkuDetailInfoRequest request = new VopGoodsGetSkuDetailInfoRequest()
            {
                skuId = skuID
            };

            return JDVOPCommon.Execute<VopGoodsGetSkuDetailInfoResponse, GetSkuPoolInfoGoodsModel>(request, mallID, skuID);
        }

        /// <summary>
        /// 批量查询商品售卖价
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIDList"></param>
        /// <returns></returns>
        public JDVOPRpcResult<List<GetSellPriceGoodsModel>> GetSellPrice(long mallID, IEnumerable<string> skuIDList)
        {
            VopGoodsGetSellPriceRequest request = new VopGoodsGetSellPriceRequest()
            {
                skuId = string.Join(",", skuIDList)
            };

            return JDVOPCommon.Execute<VopGoodsGetSellPriceResponse, List<GetSellPriceGoodsModel>>(request, mallID, request.skuId);
        }

        /// <summary>
        /// 查询商品上下架状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIDList"></param>
        /// <returns></returns>
        public JDVOPRpcResult<List<GetSkuStateGoodsResp>> VopGoodsGetSkuState(long mallID, IEnumerable<string> skuIDList)
        {
            VopGoodsGetSkuStateListRequest request = new VopGoodsGetSkuStateListRequest()
            {
                skuId = string.Join(",", skuIDList)
            };
            return JDVOPCommon.Execute<VopGoodsGetSkuStateListResponse, List<GetSkuStateGoodsResp>>(request, mallID, request.skuId);
        }

        #endregion

        #region 运费相关

        /// <summary>
        /// 查询商品运费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuInfo"></param>
        /// <param name="areaInfo"></param>
        /// <returns></returns>
        public JDVOPRpcResult<FreightQueryModel> FreightQuery(long mallID, List<SkuInfoOrderOpenReq> skuInfo, AreaBaseInfoGoodsReq areaInfo)
        {
            VopOrderQuerySkuFreightRequest request = new VopOrderQuerySkuFreightRequest
            {
                freightQueryOpenReq = new FreightQueryOpenReq()
                {
                    paymentType = 3,
                    skuInfoList = skuInfo,
                    areaInfo = areaInfo
                }
            };

            return JDVOPCommon.Execute<VopOrderQuerySkuFreightResponse, FreightQueryModel>(request, mallID);
        }

        #endregion

        #region 消息相关
        /// <summary>
        /// 消息查询接口
        /// </summary>
        /// <param name="type">消息类型</param>
        /// <param name="readType">消息读取操作类型（2:通用读取(默认)，3:独立读取）</param>
        /// <returns></returns>
        public JDVOPRpcResult<List<VopBizTransMessageModel>> QueryTransByVopNormal(string type = null, int? readType = null)
        {
            VopMessageQueryTransByVopNormalRequest request = new VopMessageQueryTransByVopNormalRequest()
            {
                type = type,
                readType = readType
            };

            return JDVOPCommon.Execute<VopMessageQueryTransByVopNormalResponse, List<VopBizTransMessageModel>>(request, 0, type);
        }

        /// <summary>
        /// 消息删除接口
        /// </summary>
        /// <param name="ids">消息ID集合</param>
        /// <returns></returns>
        public JDVOPRpcResult<bool> DeleteClientMsgByIdList(IEnumerable<string> ids)
        {
            VopMessageDeleteClientMsgByIdListRequest request = new VopMessageDeleteClientMsgByIdListRequest()
            {
                id = string.Join(",", ids)
            };

            return JDVOPCommon.Execute<VopMessageDeleteClientMsgByIdListResponse, bool>(request, 0, request.id, "vopOrderRpcResult");
        }
        #endregion

        #region 订单相关

        /// <summary>
        /// 提交订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="submitOrderOpenReq"></param>
        /// <returns></returns>
        public JDVOPRpcResult<QueryOrderOpenModel> VopOrderSubmitOrder(long mallID, SubmitOrderOpenReq submitOrderOpenReq)
        {
            VopOrderSubmitOrderRequest request = new VopOrderSubmitOrderRequest
            {
                submitOrderOpenReq = submitOrderOpenReq
            };

            return JDVOPCommon.Execute<VopOrderSubmitOrderResponse, QueryOrderOpenModel>(request, mallID,openResultName: "vopOrderRpcResult");
        }

        /// <summary>
        /// 查询订单详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="thirdOrderId">第三方订单号</param>
        /// <param name="jdOrderId">京东订单号</param>
        /// <returns></returns>
        public JDVOPRpcResult<List<QueryOrderOpenModel>> QueryOrderDetail(long mallID, string thirdOrderId, long? jdOrderId = null)
        {
            VopOrderQueryOrderDetailRequest request = new VopOrderQueryOrderDetailRequest()
            {
                thirdOrderId = thirdOrderId,
                jdOrderId = jdOrderId
            };

            return JDVOPCommon.Execute<VopOrderQueryOrderDetailResponse, List<QueryOrderOpenModel>>(request, mallID, GetQueryOrderDetailSearchID(thirdOrderId, jdOrderId));
        }

        /// <summary>
        /// 查询配送信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="thirdOrderId"></param>
        /// <param name="jdOrderId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<DeliveryInfoQueryOpenModel> VopOrderQueryDeliveryInfo(long mallID, long jdOrderId, string thirdOrderId="")
        {
            VopOrderQueryDeliveryInfoRequest request = new VopOrderQueryDeliveryInfoRequest()
            {
                thirdOrderId = thirdOrderId,
                jdOrderId = jdOrderId
            };
            
            return JDVOPCommon.Execute<VopOrderQueryDeliveryInfoResponse, DeliveryInfoQueryOpenModel>(request, mallID, GetQueryOrderDetailSearchID(thirdOrderId, jdOrderId));
        }

        /// <summary>
        /// 订单确认收货
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="thirdOrderId"></param>
        /// <param name="jdOrderId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<bool> VopOrderConfirmReceiveByOrder(long mallID, long jdOrderId, string thirdOrderId = "")
        {
            VopOrderConfirmReceiveByOrderRequest request = new VopOrderConfirmReceiveByOrderRequest()
            {
                thirdOrderId = thirdOrderId,
                jdOrderId = jdOrderId
            };

            return JDVOPCommon.Execute<VopOrderConfirmReceiveByOrderResponse, bool>(request, mallID, GetQueryOrderDetailSearchID(thirdOrderId, jdOrderId));
        }
        

        /// <summary>
        /// 获取 查询订单详情的 SearchID
        /// </summary>
        /// <param name="thirdOrderId"></param>
        /// <param name="jdOrderId"></param>
        /// <returns></returns>
        private string GetQueryOrderDetailSearchID(string thirdOrderId, long? jdOrderId = null)
        {
            if (!string.IsNullOrWhiteSpace(thirdOrderId))
            {
                return thirdOrderId;
            }

            if (jdOrderId != null && jdOrderId > 0)
            {
                return jdOrderId.ToString();
            }

            return string.Empty;
        }

        #endregion

        #region 售后相关

        /// <summary>
        /// 批量查询订单下商品售后权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jdOrderId"></param>
        /// <param name="skuId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<List<SupportedInfoOpenModel>> VopAfsGetGoodsAttributes(long mallID, long jdOrderId, string skuId)
        {
            VopAfsGetGoodsAttributesRequest request = new VopAfsGetGoodsAttributesRequest()
            {
                orderId = jdOrderId,
                wareId = skuId
            };
            
            return JDVOPCommon.Execute<VopAfsGetGoodsAttributesResponse, List<SupportedInfoOpenModel>>(request, mallID, jdOrderId.ToString());
        }

        /// <summary>
        /// 查询客户寄回地址
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jdOrderId"></param>
        /// <param name="customerPin"></param>
        /// <param name="thirdApplyId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<AfsAddressInfoOpenModel> QueryAfsAddressInfos(long mallID, long jdOrderId, string thirdApplyId)
        {
            VopAfsQueryAfsAddressInfosRequest request = new VopAfsQueryAfsAddressInfosRequest()
            {
                thirdApplyId = thirdApplyId,
                orderId = jdOrderId,
                customerPin = JDVOPConfig.UserName,
            };

            return JDVOPCommon.Execute<VopAfsQueryAfsAddressInfosResponse, AfsAddressInfoOpenModel>(request, mallID, jdOrderId.ToString());
        }

        /// <summary>
        /// 申请售后
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="jdOrderId"></param>
        /// <param name="thirdApplyId"></param>
        /// <param name="questionDesc"></param>
        /// <param name="wareId"></param>
        /// <param name="mainWareId"></param>
        /// <param name="wareName"></param>
        /// <param name="wareNum"></param>
        /// <param name="customerName"></param>
        /// <param name="customerMobilePhone"></param>
        /// <param name="customerContactName"></param>
        /// <param name="provinceId"></param>
        /// <param name="cityId"></param>
        /// <param name="countyId"></param>
        /// <param name="address"></param>
        /// <param name="thirdOrderId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<bool> VopAfsCreateAfsApply(long mallID, long jdOrderId, string thirdApplyId,string questionDesc,
            long wareId, long mainWareId, string wareName, int wareNum,
            string customerName, string customerMobilePhone, string customerContactName,
            int provinceId,int cityId, int countyId, string address,
            string thirdOrderId = "")
        {
            VopAfsCreateAfsApplyRequest request = new VopAfsCreateAfsApplyRequest()
            {
                applyAfterSaleOpenReq=new ApplyAfterSaleOpenReq()
                {
                    thirdApplyId= thirdApplyId,
                    isHasInvoice=false,
                    orderId=jdOrderId,
                    applyInfoItemOpenReqList=new List<ApplyInfoItemOpenReq>() { 
                        new ApplyInfoItemOpenReq(){
                        customerExpect=10,//目前仅支持退货
                        wareDescInfoOpenReq=new WareDescInfoOpenReq()
                        {
                            isNeedDetectionReport=false,
                            lossPreventionTagFlag=false,
                            isHasPackage=false,
                            questionDesc=questionDesc,
                            packageDesc=1,
                            questionPic="",

                        },
                        wareDetailInfoOpenReq=new WareDetailInfoOpenReq()
                        {
                            wareId=wareId,
                            mainWareId=wareId,
                            wareName=wareName,
                            wareNum=wareNum,
                            wareType=10,
                        }
                        }
                    },
                    customerInfoVo=new CustomerInfoOpenReq()
                    {
                        customerName= customerName,
                        customerMobilePhone = customerMobilePhone,
                        customerContactName= customerContactName
                    },
                    pickupWareInfoOpenReq=new PickupWareInfoOpenReq()
                    {
                        pickWareType=40,//目前仅支持客户发货
                        pickWareProvince= provinceId,
                        pickWareCounty = countyId,
                        pickWareCity = cityId,
                        pickWareAddress= address
                    },
                    returnWareInfoOpenReq=new ReturnWareInfoOpenReq()
                    {
                        returnWareType=20,// 当‘客户发货‘售后方式时    returnWareType  20 
                        returnWareProvince = provinceId,
                        returnWareCity = cityId ,
                        returnWareCountry = countyId,
                        returnWareAddress=address
                    }
                }
            };

            return JDVOPCommon.Execute<VopAfsCreateAfsApplyResponse, bool>(request, mallID, GetQueryOrderDetailSearchID(thirdOrderId, jdOrderId));
        }

        /// <summary>
        /// 取消售后单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="thirdApplyId"></param>
        /// <param name="jdOrderId"></param>
        /// <returns></returns>
        public JDVOPRpcResult<bool> VopAfsCancelAfsApply(long mallID, string thirdApplyId, long jdOrderId)
        {
            VopAfsCancelAfsApplyRequest request = new VopAfsCancelAfsApplyRequest()
            {
                thirdApplyId = thirdApplyId,
                orderId = jdOrderId,
                remark="用户取消"
            };

            return JDVOPCommon.Execute<VopAfsCancelAfsApplyResponse, bool>(request, mallID, GetQueryOrderDetailSearchID(thirdApplyId, jdOrderId));
        }

        /// <summary>
        /// 填写运单信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="thirdApplyId"></param>
        /// <param name="jdOrderId"></param>
        /// <param name="wareNum"></param>
        /// <param name="expressCode"></param>
        /// <param name="wareId"></param>
        /// <param name="expressCompany"></param>
        /// <param name="freightMoney"></param>
        /// <returns></returns>
        public JDVOPRpcResult<bool> VopAfsUpdateSendInfo(long mallID, string thirdApplyId, long jdOrderId,int wareNum,string expressCode,long wareId,string expressCompany,decimal freightMoney)
        {
            VopAfsUpdateSendInfoRequest request = new VopAfsUpdateSendInfoRequest()
            {
                updateAfterSaleWayBillOpenReq=new UpdateAfterSaleWayBillOpenReq()
                {
                    thirdApplyId = thirdApplyId,
                    orderId = jdOrderId,
                    customerPin=JDVOPConfig.UserName,
                    waybillInfoVoOpenReqList=new List<WaybillInfoVoOpenReq>()
                    {
                        new WaybillInfoVoOpenReq()
                        {
                            deliverDate=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            wareNum=wareNum,
                            expressCode=expressCode,
                            wareId=wareId,
                            wareType=10,
                            expressCompany=expressCompany,
                            freightMoney=freightMoney
                        }

                    }
                }
            };

            return JDVOPCommon.Execute<VopAfsUpdateSendInfoResponse, bool>(request, mallID, GetQueryOrderDetailSearchID(thirdApplyId, jdOrderId));
        }


        #endregion

        #region 售后组件相关
        /// <summary>
        /// 获取组件信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extMap"></param>
        /// <returns></returns>
        public JDVOPRpcResult<string> VopAfsGetComponentUrl(long mallID,ExtMap extMap)
        {
            string ext = CommonUtil.ToJson(extMap);
            VopAfsGetComponentUrlRequest request = new VopAfsGetComponentUrlRequest()
            {
                ext = ext,
                componentType = 1
            };

            return JDVOPCommon.Execute<VopAfsGetComponentUrlResponse, string>(request, mallID);
        }

        #endregion


        /// <summary>
        /// 查询账户余额
        /// </summary>
        /// <returns></returns>
        public JDVOPRpcResult<AccountBalanceDto> checkAccountBalance() {
            return JDVOPCommon.Execute<VopOrderCheckAccountBalanceResponse, AccountBalanceDto>(new VopOrderCheckAccountBalanceRequest(), 0);
        }
    }
}
