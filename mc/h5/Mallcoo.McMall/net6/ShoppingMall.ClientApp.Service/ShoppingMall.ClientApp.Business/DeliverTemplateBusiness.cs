using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 运费模板
    /// </summary>
    public class DeliverTemplateBusiness
    {
        #region GetInstance
        private static Lazy<DeliverTemplateBusiness> _instance = new Lazy<DeliverTemplateBusiness>(() => new DeliverTemplateBusiness());

        public static DeliverTemplateBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 运费模板
        /// </summary>
        DeliverTemplateRepository DeliverTemplateRep
        {
            get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); }
        }
        /// <summary>
        /// 京东速配配置信息
        /// </summary>
        JDSendConfigRepository JDSendConfigRep
        {
            get { return RepositoryContainer.Resolve<JDSendConfigRepository>(); }
        }
        /// <summary>
        /// 根据主键ID获取实体
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public DeliverTemplate GetByID(long id)
        {
            return DeliverTemplateRep.Get(id);
        }

        /// <summary>
        /// 获取相关运费配置信息
        /// </summary>
        /// <param name="deliverTemplateIds">查询模板id集合</param>
        /// <param name="provinceId">省</param>
        /// <param name="cityId">市</param>
        /// <param name="districtId">区</param>
        /// <returns></returns>
        public Result<List<DeliverTemplateBModel>> GetDeliverTemplateForCityID(IEnumerable<long> deliverTemplateIds, int provinceId, int cityId, int districtId)
        {
            var result = new Result<List<DeliverTemplateBModel>>();
            var deliverTemplateBModelList = new List<DeliverTemplateBModel>();
            if (deliverTemplateIds.Count() == 0)
            {
                result.Data = deliverTemplateBModelList;
                return result;
            }
            var delTempList = DeliverTemplateRep.GetList(x => deliverTemplateIds.Contains(x.ID) && x.Status == Status.Normal).ToList();
            //freigthModelList = freigthList.Select(x => FreightTemplateModel.Create(x)).ToList();

            //运输地址
            foreach (var temp in delTempList)
            {
                DeliverTemplateBModel deliverTemplateBModel = new DeliverTemplateBModel()
                {
                    DeliverTemplate = temp
                };

                //如果该物流模板是包邮的，则不会有deliverInfo，所以在此处手动给其添加对应物流方法的deliverInfo
                if (temp.ShoulderFreightType == ShoulderFreightType.SellersShoulderFreight && temp.DetailList.Count == 0)
                {
                    foreach (var transportFormTypeModel in temp.TransportFormTypeList)
                    {
                        DeliverTemplateDetail detailModel = new DeliverTemplateDetail()
                        {
                            AreaIds = new List<int>(),//防止为null
                            AreaNames = "",
                            FirstNumber = 1,
                            FirstAmount = 0,
                            NextNumber = 1,
                            NextAmount = 0,
                            TransportFormType = transportFormTypeModel
                        };
                        temp.DetailList.Add(detailModel);
                    }
                }

                foreach (var deliverInfoGroup in temp.DetailList.GroupBy(x => x.TransportFormType))
                {
                    /*
                     * 获取对应城市的运费
                     * CMS中存储的ID可能是省或者市或者区，此处从最匹配的运费开始查询
                     * 查询顺序为：区 -> 市 -> 省 -> 默认  （直到中间一个查询到值为止）
                     */
                    var _deliverDetail = deliverInfoGroup.FirstOrDefault(x => x.AreaIds.Contains(districtId));
                    if (_deliverDetail == null)
                    {
                        _deliverDetail = deliverInfoGroup.FirstOrDefault(x => x.AreaIds.Contains(cityId));
                        if (_deliverDetail == null)
                        {
                            _deliverDetail = deliverInfoGroup.FirstOrDefault(x => x.AreaIds.Contains(provinceId));
                        }
                    }
                    //没有对应的城市运费
                    if (_deliverDetail == null)
                    {
                        _deliverDetail = deliverInfoGroup.FirstOrDefault();
                    }

                    if (_deliverDetail == null)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "商品运费模板缺少详细计费配置";
                        return result;
                    }

                    var deliverTemplateDetailBModel = new DeliverTemplateDetailBModel();
                    deliverTemplateDetailBModel.DeliverTemplateDetail = _deliverDetail;
                    deliverTemplateDetailBModel.ShoulderFreightType = temp.ShoulderFreightType;
                    deliverTemplateBModel.DeliverTemplateDetailBModelList.Add(deliverTemplateDetailBModel);
                }

                deliverTemplateBModelList.Add(deliverTemplateBModel);
            }

            result.Data = deliverTemplateBModelList;
            return result;
        }

        /// <summary>
        /// 生成卖家承担运费实体
        /// </summary>
        /// <param name="tfType"></param>
        /// <returns></returns>
        private DeliverTemplateDetail GetSellersShoulderFreight(TransportFormType tfType)
        {
            DeliverTemplateDetail detailModel = new DeliverTemplateDetail()
            {
                AreaIds = new List<int>(),//防止为null
                AreaNames = "",
                FirstNumber = 1,
                FirstAmount = 0,
                NextNumber = 1,
                NextAmount = 0,
                TransportFormType = tfType
            };

            return detailModel;
        }


        /// <summary>
        /// 运费计算-提供给订单确认页面
        /// </summary>
        /// <param name="deliverTypeDict"></param>
        /// <returns></returns>
        public Result<Dictionary<string, List<OrderConfirmDeliverBModel>>> CalculateFreight(Dictionary<string, List<OrderConfirmDeliverBModel>> deliverTypeDict,
            UserAddress useraddress)
        {
            var result = new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>>();

            foreach (var dt in deliverTypeDict.Values)
            {
                foreach (var ftm in dt)
                {
                    var getFreightAmountRes = GetFreightAmount(ftm, useraddress);

                    if (getFreightAmountRes.Code != CodeEnum.Success)
                    {
                        ftm.JDSendCheckCode = (int)getFreightAmountRes.Code;
                        ftm.JDSendCheckMessage = getFreightAmountRes.Message;
                        continue;
                    }

                    ftm.Amount = getFreightAmountRes.Data.Item1;
                    ftm.JDSendAmount = getFreightAmountRes.Data.Item2;
                    ftm.OrlAmount = getFreightAmountRes.Data.Item3;
                }
            }
            result.Data = deliverTypeDict;
            return result;
        }

        /// <summary>
        /// 运费计算-提供给订单提交页面
        /// </summary>
        /// <param name="deliverTypeDict"></param>
        /// <returns></returns>
        public Result<Dictionary<string, OrderConfirmDeliverBModel>> CalculateFreight(Dictionary<string, OrderConfirmDeliverBModel> deliverTypeDict,
            UserAddress useraddress)
        {
            var result = new Result<Dictionary<string, OrderConfirmDeliverBModel>>();
            foreach (var dt in deliverTypeDict.Values)
            {
                var getFreightAmountRes = GetFreightAmount(dt, useraddress);

                if (getFreightAmountRes.Code != CodeEnum.Success)
                {
                    result.Code = getFreightAmountRes.Code;
                    result.Message = getFreightAmountRes.Message.ToString();
                    //break;
                }

                dt.Amount = getFreightAmountRes.Data.Item1;
                dt.JDSendAmount = getFreightAmountRes.Data.Item2;
                dt.OrlAmount = getFreightAmountRes.Data.Item3;
            }
            result.Data = deliverTypeDict;
            return result;
        }

        /// <summary>
        /// 根据实际配置的运费规则，计算具体需要的运费
        /// </summary>
        /// <param name="ftm"></param>
        /// <param name="isTakeOut">是否为餐饮订单</param>
        /// <returns></returns>
        private Result<Tuple<decimal, decimal, decimal>> GetFreightAmount(OrderConfirmDeliverBModel ftm, UserAddress useraddress)
        {
            var result = new Result<Tuple<decimal, decimal, decimal>>();

            decimal amount = 0;
            decimal orlAmount = 0;//原运费
            decimal thirdPostFee = 0;//第三方运费，指京东速配运费，或者京东商品运费

            //if (ftm.DeliverType == 0) {
            //    result.Data = new Tuple<decimal, decimal>(amount, thirdPostFee);
            //    return result;
            //}
            //支持物流
            bool isLogistics = (int)((int)(ftm.DeliverType) & (int)DeliverType.Logistics) == (int)DeliverType.Logistics;

            //京东速配时，先预估运费
            if ((isLogistics || ftm.DeliverType == 0) && ftm.DeliverTemplateDetail != null && ftm.DeliverTemplateDetail.TransportFormType == TransportFormType.JDSend)
            {
                var GetJDSendExpectAmountRes = GetJDSendExpectAmount(ftm.MallID, ftm.ShopID, useraddress);
                result.Code = GetJDSendExpectAmountRes.Code;
                result.Message = GetJDSendExpectAmountRes.Message;
                thirdPostFee = GetJDSendExpectAmountRes.Data;
            }

            //京东自营商品，先通过接口获取运费
            if ((isLogistics || ftm.DeliverType == 0) && ftm.DeliverTemplateDetail != null && ftm.DeliverTemplateDetail.TransportFormType == TransportFormType.JDProduct)
            {
                if (ftm.SourceType == ProductSource3TP.JD)
                {
                    //京东江湖商品运费获取
                    var getJDProductPostFeeRes = GetJDProductPostFee(ftm.JDSkus, useraddress);
                    result.Code = getJDProductPostFeeRes.Code;
                    result.Message = getJDProductPostFeeRes.Message;
                    thirdPostFee = getJDProductPostFeeRes.Data;
                }
                else if (ftm.SourceType == ProductSource3TP.JDCPT || ftm.SourceType == ProductSource3TP.JDWorldwide)
                {
                    //京东开普勒/全球购 运费获取
                    var getJDProductPostFeeRes = GetJDCPTProductPostFee(ftm.JDSkus, useraddress, ftm.MallID, ftm.SourceType);
                    result.Code = getJDProductPostFeeRes.Code;
                    result.Message = getJDProductPostFeeRes.Message;
                    thirdPostFee = getJDProductPostFeeRes.Data;
                }
                else if (ftm.SourceType == ProductSource3TP.JDVOP)
                {
                    //京东VOP运费获取
                    var getJDProductPostFeeRes = GetJDVOPProductPostFee(ftm.JDSkus, useraddress);
                    result.Code = getJDProductPostFeeRes.Code;
                    result.Message = getJDProductPostFeeRes.Message;
                    thirdPostFee = getJDProductPostFeeRes.Data;
                }
            }
            //包邮
            if (ftm.ShoulderFreightType == ShoulderFreightType.SellersShoulderFreight
                || ftm.DeliverType == DeliverType.StorePickup
                || ftm.DeliverType == DeliverType.Coupon)
            {
                amount = 0;
            }
            //设置了 满XX元包邮
            else if (ftm.DeliverTemplateDetail != null && (ftm.DeliverTemplateDetail.SatisfyPinkage.HasValue && ftm.DeliverTemplateDetail.SatisfyPinkage > 0)
                && ftm.DeliverTemplateDetail.SatisfyPinkage <= ftm.SumSkuMarketPrice)
            {
                amount = 0;
                if (ftm.DeliverTemplateDetail?.TransportFormType == TransportFormType.JDSend || ftm.DeliverTemplateDetail?.TransportFormType == TransportFormType.JDProduct)
                {
                    orlAmount = thirdPostFee;
                }
                else
                {
                    orlAmount = ftm.DeliverTemplateDetail?.FirstAmount ?? 0;
                    if (ftm.DeliverTemplateDetail.NextNumber > 0)
                    {
                        decimal _temp = Math.Ceiling((decimal)(ftm.Quantity - ftm.DeliverTemplateDetail.FirstNumber) / (decimal)ftm.DeliverTemplateDetail.NextNumber);
                        orlAmount = ((decimal)ftm.DeliverTemplateDetail.FirstAmount + (decimal)ftm.DeliverTemplateDetail.NextAmount * _temp);
                    }
                }
            }
            //京东速配的运费按照预估费用接口获取
            else if ((isLogistics || ftm.DeliverType == 0) && ftm.DeliverTemplateDetail != null && ftm.DeliverTemplateDetail.TransportFormType == TransportFormType.JDSend)
            {
                amount = thirdPostFee;
                orlAmount = thirdPostFee;
            }
            //京东自营商品的运费汇总
            else if ((isLogistics || ftm.DeliverType == 0) && ftm.DeliverTemplateDetail != null && ftm.DeliverTemplateDetail.TransportFormType == TransportFormType.JDProduct)
            {
                amount = thirdPostFee;
                orlAmount = thirdPostFee;
            }
            //只有一件商品或加价为0
            else if (ftm.DeliverTemplateDetail != null && (ftm.Quantity <= ftm.DeliverTemplateDetail.FirstNumber || ftm.DeliverTemplateDetail.NextNumber <= 0 || ftm.DeliverTemplateDetail.NextAmount <= 0))
            {
                amount = ftm.DeliverTemplateDetail.FirstAmount;
                orlAmount = ftm.DeliverTemplateDetail.FirstAmount;
            }
            //按照 首件价格、续件价格 来计算实际运费
            else if (ftm.DeliverTemplateDetail != null && ftm.DeliverTemplateDetail.NextNumber > 0)
            {
                decimal _temp = Math.Ceiling((decimal)(ftm.Quantity - ftm.DeliverTemplateDetail.FirstNumber) / (decimal)ftm.DeliverTemplateDetail.NextNumber);
                amount = ((decimal)ftm.DeliverTemplateDetail.FirstAmount + (decimal)ftm.DeliverTemplateDetail.NextAmount * _temp);
                orlAmount = amount;
            }
            result.Data = new Tuple<decimal, decimal, decimal>(amount, thirdPostFee, orlAmount);
            return result;
        }

        public Result<decimal> GetJDSendExpectAmount(long mallID, long shopID, UserAddress useraddress)
        {
            Result<decimal> result = new Result<decimal>();

            if (useraddress == null)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "请先设置收货地址";
                return result;
            }

            //Mc.Mall.Client 获取mall信息
            GetMallInfoRequest getMallRequest = new GetMallInfoRequest()
            {
                MallID = mallID,//ftm.MallID,
            };
            GetMallInfoResponse mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(getMallRequest);

            // 获取商户层京东速配配置信息
            var jdsendConfig = JDSendConfigRep.GetByMallIDShopID(mallID, shopID);
            if (jdsendConfig == null)
            {
                result.Code = CodeEnum.JDSendConfigNull;
                result.Message = "抱歉小主，快递小哥鞭长莫及，无法及时赶到";
                return result;
            }
            GetComputerExpectAmountRequest computerExpectAmountRequest = new GetComputerExpectAmountRequest()
            {
                pin = System.Configuration.ConfigurationManager.AppSettings["JDSendPin"],
                qlO2OComputeRequest = new QlO2OComputeRequest()
                {
                    systemSource = "QLXT",
                    orderType = "QLYD",
                    sourceVendorName = System.Configuration.ConfigurationManager.AppSettings["VendorName"],
                    transactionType = "O2OYD",
                    sellerNo = System.Configuration.ConfigurationManager.AppSettings["VendorCode"],
                    expDate = DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
                    Weight = 5,
                    startProvinceName = mallRes.Data.Province,//直接传入商场的省份名称
                    startCityName = mallRes.Data.City,//直接传入商场的市名称
                    startAddress = jdsendConfig.ShopAddress,
                    destProvinceName = useraddress.Province,
                    destCityName = useraddress.City,
                    destAddress = UserInfoUtil.GetDetailAddress(useraddress).Replace(",", ""),
                    isSupport = 0,
                    agingType = 2
                },
            };

            var computerExpectAmountResponse = JDSendService.GetInstance.InvokeJDSendAPI<GetComputerExpectAmountResponse>(computerExpectAmountRequest, JDUrlConfig.GetComputerExpectAmount, true);

            if (computerExpectAmountResponse.response.content.statusCode == 1
                && computerExpectAmountResponse.response.content.data != null
                && computerExpectAmountResponse.response.content.data.totalAmount != 0)
            {
                result.Data = Convert.ToDecimal(computerExpectAmountResponse.response.content.data.totalAmount);
            }
            else
            {
                result.Code = CodeEnum.ComputerExpectAmountFail;
                result.Message = "抱歉小主，快递小哥鞭长莫及，无法及时赶到";
                return result;
            }

            return result;
        }


        /// <summary>
        /// 获取京东江湖商品运费
        /// </summary>
        /// <param name="jdskus"></param>
        /// <returns></returns>
        public Result<decimal> GetJDProductPostFee(Dictionary<long, List<Tuple<string, int, decimal?>>> jdskus, UserAddress useraddress)
        {
            Result<decimal> result = new Result<decimal>();

            if (jdskus == null || jdskus.Count < 0)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "获取数据异常";
                return result;
            }
            if (useraddress == null)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "请先设置收货地址";
                return result;
            }

            var checkUserDepth = RegionBusiness.GetInstance.VerifyIsDeepest(useraddress.DistrictID, useraddress.TownID);
            if (checkUserDepth == false)
            {
                result.Code = CodeEnum.UserAddressError;
                result.Message = "收货地址信息不完整(缺少四级地址)，请重新编辑收货地址";
                return result;
            }

            #region 用户地址检查和映射

            GetJDAddressFromAddressRequest getJDAddressFromAddressRequest = new GetJDAddressFromAddressRequest(useraddress.UID)
            {
                address = UserInfoUtil.GetDetailAddress(useraddress)
            };

            var JDRegionMap = JDOrderService.GetInstance.InvokeJDAPI<GetJDAddressFromAddressResponse>(getJDAddressFromAddressRequest, JDUrlConfig.GetJDAddressFromAddress, true, 2);

            if (JDRegionMap.success == false
                || JDRegionMap.value.provinceId <= 0
                || JDRegionMap.value.cityId <= 0
                || JDRegionMap.value.countyId <= 0)
            {
                result.Code = CodeEnum.JDProductAddressFail;
                result.Message = "地址转换失败，请修改地址";
                return result;
            }

            #endregion

            decimal totlPostFee = 0;
            foreach (var item in jdskus)
            {
                #region 构建运费查询请求

                FreightQueryRequest request = new FreightQueryRequest()
                {
                    groupCode = item.Key,
                    province = (int)JDRegionMap.value.provinceId,
                    city = (int)JDRegionMap.value.cityId,
                    county = (int)JDRegionMap.value.countyId,
                    town = (int)JDRegionMap.value.townId
                };

                List<Sku> skus = new List<Sku>();
                foreach (var sku in item.Value)
                {
                    skus.Add(new Sku()
                    {
                        skuId = sku.Item1,
                        num = sku.Item2
                    });
                }
                request.skus = skus;
                #endregion

                var response = JDProductService.GetInstance.InvokeJDAPI<FreightQueryResponse>(request, JDUrlConfig.FreightQuery);

                if (response.success == false)
                {
                    result.Code = CodeEnum.JDProductPostFee;
                    result.Message = "运费获取失败";
                    return result;
                }
                totlPostFee += response.value.freight;
            }
            result.Data = totlPostFee;
            return result;
        }

        /// <summary>
        /// 获取京东开普勒商品运费
        /// </summary>
        /// <param name="jdskus"></param>
        /// <param name="useraddress"></param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Result<decimal> GetJDCPTProductPostFee(Dictionary<long, List<Tuple<string, int, decimal?>>> jdskus, UserAddress useraddress
            , long mallID, ProductSource3TP sourceType)
        {
            Result<decimal> result = new Result<decimal>();

            if (jdskus == null || jdskus.Count < 0)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "获取数据异常";
                return result;
            }
            if (useraddress == null)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "请先设置收货地址";
                return result;
            }

            decimal totlPostFee = 0;
            foreach (var item in jdskus)
            {
                #region 构建运费查询请求
                List<CPT_OrderSku> cpt_skuList = new List<CPT_OrderSku>();
                foreach (var _item in item.Value)
                {
                    cpt_skuList.Add(new CPT_OrderSku()
                    {
                        skuPrice = _item.Item3.HasValue ? Convert.ToDouble(_item.Item3.Value) : 0,
                        skuId = _item.Item1,
                        skuName = "mallcoo",
                        quantity = _item.Item2
                    });
                }

                ApiFreightFeeParam apiFreightFeeParam = new ApiFreightFeeParam()
                {
                    paymentType = 2,
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    orderFee = Convert.ToDouble(cpt_skuList.Sum(x => Convert.ToDecimal(x.skuPrice) * x.quantity)),
                    address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = UserInfoUtil.GetDetailAddress(useraddress) },
                    skuList = cpt_skuList
                };

                var getFreightFeeResponse = GetFreightFeeService.GetInstance.InvokeSync(GetFreightFeeService.GetInstance.GetRequest(apiFreightFeeParam, JDCPTUtil.GetByProductSource3tp(sourceType)), mallID
                    , useraddress.UID.ToString(), ThirdParty.Service.Impl.JDCPT.JDCPTUtil.GetByProductSource3tp(sourceType));

                #endregion

                if (getFreightFeeResponse.code != "0" || getFreightFeeResponse.result.success == false)
                {
                    result.Code = CodeEnum.JDProductPostFee;
                    result.Message = "运费获取失败";
                    return result;
                }

                totlPostFee += Convert.ToDecimal(getFreightFeeResponse.result.data.freightFee);
            }

            result.Data = totlPostFee;
            return result;
        }

        /// <summary>
        /// 获取京东VOP商品运费
        /// </summary>
        /// <param name="jdskus"></param>
        /// <param name="useraddress"></param>
        /// <returns></returns>
        public Result<decimal> GetJDVOPProductPostFee(Dictionary<long, List<Tuple<string, int, decimal?>>> jdskus, UserAddress useraddress)
        {
            Result<decimal> result = new Result<decimal>();

            if (jdskus == null || jdskus.Count < 0)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "获取数据异常";
                return result;
            }
            if (useraddress == null)
            {
                result.Code = CodeEnum.SomeIsNull;
                result.Message = "请先设置收货地址";
                return result;
            }
            //根据userAddress转换京东VOP需要的省市区ID
            string address = UserInfoUtil.GetDetailAddress(useraddress);
            JDVOPRpcResult<QueryAreaFourIdOpenRespModel> queryAreaIdResponse = JDVOPService.GetInstance.QueryAreaIdByDetailStr(0, address);
            if (!queryAreaIdResponse.Success
                 || queryAreaIdResponse.Result.ProvinceId <= 0
                 || queryAreaIdResponse.Result.CityId <= 0
                 || queryAreaIdResponse.Result.CountyId <= 0)
            {
                result.Code = CodeEnum.JDProductAddressFail;
                result.Message = "地址转换失败，请修改地址";
                return result;
            }
            AreaBaseInfoGoodsReq areaInfo = new AreaBaseInfoGoodsReq()
            {
                provinceId = queryAreaIdResponse.Result.ProvinceId,
                cityId = queryAreaIdResponse.Result.CityId,
                countyId = queryAreaIdResponse.Result.CountyId,
                townId = queryAreaIdResponse.Result.TownId,
            };

            //商品信息集合
            decimal totlPostFee = 0;
            foreach (var item in jdskus)
            {
                List<SkuInfoOrderOpenReq> vop_skuList = new List<SkuInfoOrderOpenReq>();
                foreach (var _item in item.Value)
                {
                    vop_skuList.Add(new SkuInfoOrderOpenReq()
                    {
                        skuId = _item.Item1,
                        skuNum = _item.Item2
                    });
                }

                JDVOPRpcResult<FreightQueryModel> getFreightFeeResponse = JDVOPService.GetInstance.FreightQuery(0, vop_skuList, areaInfo);
                if (!getFreightFeeResponse.Success)
                {
                    result.Code = CodeEnum.VOP_FreightQuertFail;
                    result.Message = "运费获取失败";
                    return result;
                }

                totlPostFee += Convert.ToDecimal(getFreightFeeResponse.Result.totalFreight);
            }

            result.Data = totlPostFee;
            return result;
        }
    }
}
