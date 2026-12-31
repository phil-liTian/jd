using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Express;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    public class ExpressService
    {
        #region GetInstance

        private static Lazy<ExpressService> _instance = new Lazy<ExpressService>(() => new ExpressService());
        public static ExpressService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        public ExpressService() { }

        #endregion
        /// <summary>
        /// 物流信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public ExpressList GetList(long uid, long orderID)
        {
            List<Express> list = ExpressBusiness.GetInstance.GetExpressList(uid, orderID);

            list = list.Where(x => x.ReturnOrderID == 0).ToList();//仅获取订单发货时的物流

            ExpressList data = new ExpressList();
            data.ExpressInfoList = list.Select(x => ModelConverter.ConvertObject<Express, ExpressSModel>(x)).ToList();
            return data;
        }

        /// <summary>
        /// 根据物流单号和物流公司编码获取其对应的物流明细（老版使用）
        /// </summary>
        /// <param name="companyCode">物流公司编码</param>
        /// <param name="expressNumber">物流单号</param>
        /// <returns></returns>
        public ExpressList GetExpressFollowByExpressNumber(string companyCode, string expressNumber)
        {
            ExpressList eList = new ExpressList();
            eList.ExpressInfo = new ExpressSModel();
            //eList.ExpressInfo.CompanyName = companyCode;
            //eList.ExpressInfo.ExpressNumber = expressNumber;
            //直接根据物流公司编码和物流单号获取物流明细（在新版中无物流主表信息）
            List<ExpressFollow> fList = ExpressBusiness.GetInstance.GetListExpressFollow(companyCode, expressNumber);
            if (fList != null && fList.Count > 0)
            {
                eList.ExpressFollowList = fList.Select(x => ModelConverter.ConvertObject<ExpressFollow, ExpressFollowSModel>(x)).ToList();
                eList.ExpressInfo.CompanyName = fList[0].CompanyName;
                eList.ExpressInfo.ExpressNumber = fList[0].ExpressNumber;
            }
            //若eList.ExpressFollowList为null，则序列化到前端时无此列名，故在此创建对象
            if (eList.ExpressFollowList == null)
            {
                eList.ExpressFollowList = new List<ExpressFollowSModel>();
            }
            return eList;
        }

        /// <summary>
        /// 根据订单Id 或者退款单ID获取其对应的物流明细（新版）
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public ExpressList GetExpressFollowByExpressNumber_New(long orderId, long returnOrderId = 0, long expressId = 0, SourceType sourceType = SourceType.Shopping)
        {
            if (sourceType == SourceType.WineCellar)
            {
                return GetLocalExpressFollow(orderId, returnOrderId, expressId, sourceType);
            }
            sourceType = SourceType.Shopping;
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(orderId);
            }

            ///京东江湖订单物流，通过接口获取. 京东售后物流，还是通过我们本地去获取
            if (order.ProductSource3TP == Enum.ProductSource3TP.JD && returnOrderId == 0)
            {
                return GetJDExpressFollow(orderId, order.UID, expressId);
            }
            //京东开普勒订单物流，通过接口获取. 京东售后物流，还是通过我们本地去获取
            else if (order.ProductSource3TP == Enum.ProductSource3TP.JDCPT && returnOrderId == 0)
            {
                return GetJDCPTExpressFollow(orderId, expressId, order.MallID, order.ProductSource3TP);
            }
            //京东全球购订单物流，通过接口获取. 京东售后物流，还是通过我们本地去获取
            else if (order.ProductSource3TP == Enum.ProductSource3TP.JDWorldwide && returnOrderId == 0)
            {
                return GetJDCPTExpressFollow(orderId, expressId, order.MallID, order.ProductSource3TP);
            }
            //京东VOP订单物流，通过接口获取. 京东售后物流，还是通过我们本地去获取
            else if (order.ProductSource3TP == Enum.ProductSource3TP.JDVOP && returnOrderId == 0)
            {
                return GetJDVOPExpressFollow(order.MallID, orderId, expressId);
            }
            ///普通订单的物流，需要查询本地数据库
            else
            {
                return GetLocalExpressFollow(orderId, returnOrderId, expressId, sourceType);
            }
        }



        /// <summary>
        /// 根据订单Id 获取其对应的物流明细 - JD江湖接口查询
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        private ExpressList GetJDExpressFollow(long orderId, long uid, long expressId = 0)
        {
            ExpressList eList = new ExpressList()
            {
                ExpressFollowList = new List<ExpressFollowSModel>()
            };

            var expressList = OrderSkuMappingBusiness.GetInstance.GetMonitorExpresstByOrderId(orderId);

            if (expressList.Count > 0)
            {
                //1.所有物流的基础信息
                eList.ExpressInfoList = expressList.Select(x => ModelConverter.ConvertObject<Express, ExpressSModel>(x)).ToList();

                //2.当前选中的物流的基本信息
                Express selectExpress = expressList.FirstOrDefault();
                if (expressId > 0)
                {
                    Express specfiedExpress = expressList.Where(x => x.ID == expressId).FirstOrDefault();
                    if (specfiedExpress != null)
                    {
                        selectExpress = specfiedExpress;
                    }
                }

                eList.ExpressInfo = ModelConverter.ConvertObject<Express, ExpressSModel>(selectExpress);

                List<ExpressFollow> fList = ExpressBusiness.GetInstance.GetJDLogistics(eList.ExpressInfo.ID, uid);//根据ID=JD的OrderId去查询京东订单轨迹
                if (fList != null && fList.Count > 0)
                {
                    eList.ExpressFollowList = fList.Select(x => ModelConverter.ConvertObject<ExpressFollow, ExpressFollowSModel>(x)).OrderByDescending(x => x.FollowTime).ToList();
                }

            }
            return eList;
        }

        /// <summary>
        /// 根据订单Id 获取其对应的物流明细 - JD开普勒接口查询
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="expressId">虚拟ID，根据获取的物流排序Id</param>
        /// <returns></returns>
        private ExpressList GetJDCPTExpressFollow(long orderId, long expressId, long mallID, Enum.ProductSource3TP productSource3TP)
        {
            ExpressList eList = new ExpressList()
            {
                ExpressInfoList = new List<ExpressSModel>(),
                ExpressFollowList = new List<ExpressFollowSModel>()
            };

            var orderSkuMappingList = OrderSkuMappingBusiness.GetInstance.GetListByOrderId(orderId);

            List<Tuple<string, string, List<ExpressFollow>>> list = new List<Tuple<string, string, List<ExpressFollow>>>();
            var cptOrderIds = orderSkuMappingList.Select(x => x.ThirdPartyOrderNo).ToList().Distinct().ToList();
            foreach (var cptOrderId in cptOrderIds)
            {
                var _list = ExpressBusiness.GetInstance.GetJDCPTLogistics(Convert.ToInt64(cptOrderId), mallID, productSource3TP);
                if (_list.Count > 0)
                {
                    list.AddRange(_list);
                }
            }

            List<ExpressSModel> expressInfoList = new List<ExpressSModel>();
            List<ExpressFollowSModel> expressFollowList = new List<ExpressFollowSModel>();
            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                var waybillCode = item.Item1;
                var logisticsName = string.IsNullOrEmpty(item.Item2) ? "京东快递" : item.Item2;
                var expressFollow = item.Item3;

                eList.ExpressInfoList.Add(new ExpressSModel()
                {
                    ID = i,
                    OrderID = orderId,
                    CompanyName = logisticsName,
                    CompanyCode = "jdzy",
                    ExpressNumber = waybillCode
                });
                if (expressId == i)
                {
                    eList.ExpressInfo = eList.ExpressInfoList[i];
                }

                if (expressId == i && expressFollow != null && expressFollow.Count > 0)
                {
                    eList.ExpressFollowList.AddRange(expressFollow.Select(x => ModelConverter.ConvertObject<ExpressFollow, ExpressFollowSModel>(x)).ToList());
                }
            }

            return eList;
        }

        /// <summary>
        /// 根据订单Id 获取其对应的物流明细 - JD开普勒接口查询
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="expressId">虚拟ID，根据获取的物流排序Id</param>
        /// <returns></returns>
        private ExpressList GetJDVOPExpressFollow(long mallId, long orderId, long expressId = 0)
        {
            ExpressList eList = new ExpressList()
            {
                ExpressInfoList = new List<ExpressSModel>(),
                ExpressFollowList = new List<ExpressFollowSModel>()
            };

            var orderSkuMappingList = OrderSkuMappingBusiness.GetInstance.GetListByOrderId(orderId);

            List<Tuple<string, string, List<ExpressFollow>>> list = new List<Tuple<string, string, List<ExpressFollow>>>();
            var vopOrderIds = orderSkuMappingList.Select(x => x.ThirdPartyOrderNo).ToList().Distinct().ToList();
            foreach (var vopOrderId in vopOrderIds)
            {
                var _list = ExpressBusiness.GetInstance.GetJDVOPLogistics(mallId, Convert.ToInt64(vopOrderId));
                if (_list.Count > 0)
                {
                    list.AddRange(_list);
                }
            }

            List<ExpressSModel> expressInfoList = new List<ExpressSModel>();
            List<ExpressFollowSModel> expressFollowList = new List<ExpressFollowSModel>();
            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                var waybillCode = item.Item1;
                var logisticsName = string.IsNullOrEmpty(item.Item2) ? "京东快递" : item.Item2;
                var expressFollow = item.Item3;

                eList.ExpressInfoList.Add(new ExpressSModel()
                {
                    ID = i,
                    OrderID = orderId,
                    CompanyName = logisticsName,
                    CompanyCode = "jdzy",
                    ExpressNumber = waybillCode
                });
                if (expressId == i)
                {
                    eList.ExpressInfo = eList.ExpressInfoList[i];
                }

                if (expressId == i && expressFollow != null && expressFollow.Count > 0)
                {
                    eList.ExpressFollowList.AddRange(expressFollow.Select(x => ModelConverter.ConvertObject<ExpressFollow, ExpressFollowSModel>(x)).ToList());
                }
            }

            return eList;
        }

        /// <summary>
        /// 根据订单Id 或者退款单ID获取其对应的物流明细 -本地表
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        private ExpressList GetLocalExpressFollow(long orderId, long returnOrderId = 0, long expressId = 0, SourceType sourceType = SourceType.Shopping)
        {
            ExpressList eList = new ExpressList()
            {
                ExpressFollowList = new List<ExpressFollowSModel>()
            };

            List<Express> expressList = ExpressBusiness.GetInstance.GetListByOrderID(orderId, sourceType);

            expressList = expressList.Where(x => x.ReturnOrderID == returnOrderId).ToList();

            if (expressList.Count > 0)
            {
                //1.所有物流的基础信息
                eList.ExpressInfoList = expressList.Select(x => ModelConverter.ConvertObject<Express, ExpressSModel>(x)).ToList();

                //2.当前选中的物流的基本信息
                Express selectExpress = expressList.FirstOrDefault();
                if (expressId > 0)
                {
                    Express specfiedExpress = expressList.Where(x => x.ID == expressId).FirstOrDefault();
                    if (specfiedExpress != null)
                    {
                        selectExpress = specfiedExpress;
                    }
                }

                eList.ExpressInfo = ModelConverter.ConvertObject<Express, ExpressSModel>(selectExpress);

                List<ExpressFollow> fList = ExpressBusiness.GetInstance.GetListExpressFollow(eList.ExpressInfo.ID);
                if (fList != null && fList.Count > 0)
                {
                    eList.ExpressFollowList = fList.Select(x => ModelConverter.ConvertObject<ExpressFollow, ExpressFollowSModel>(x)).ToList();
                }

            }
            return eList;
        }

        #region 2020/08/13

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ExpressFollowResponse> GetExpressList(ExpressFollowRequest request)
        {
            var result = new ResponseModel<ExpressFollowResponse>();
            var res = ShoppingMall.Service.Client.APIClient.GetInstance.GetExpressFollows(request);
            result.Code = (Code.CodeEnum)res.Code;
            result.Data = res.Data;
            result.Extension = res.Extension;
            result.Message = res.Message;
            return result;
        }
        #endregion

        /// <summary>
        /// 地址自动识别
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ExpressParserModel> ExpressParser(ExpressParserRequest request)
        {
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Address))
            {
                return ResponseModel<ExpressParserModel>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            return ExpressBusiness.GetInstance.ExpressParser(request.Address);
        }
    }
}
