using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ContractModel;
using ShoppingMall.Code;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.Service.Repository;
using System.Transactions;
using System.Data.SqlClient;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;

namespace ShoppingMallService.Business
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

        #region Init Repo

        /// <summary>
        /// 开普勒库存校验任务
        /// </summary>
        CPTStockVerifyTaskRepository CPTStockVerifyTaskRep => RepositoryContainer.Resolve<CPTStockVerifyTaskRepository>();

        /// <summary>
        /// 售后回寄地址
        /// </summary>
        ReturnAddressRepository ReturnAddressRep { get { return RepositoryContainer.Resolve<ReturnAddressRepository>(); } }

        #endregion

        /// <summary>
        /// 开普勒商品库存校验
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> StockVerify(string taskId)
        {
            ResponseModel result = new ResponseModel();

            var task = CPTStockVerifyTaskRep.Get(taskId);
            if (task == null)
            {
                return result;
            }

            return await HandleStockVerify(task.SpecID, task.SpecCode, ProductSource3TP.JDCPT);
        }

        internal async Task<ResponseModel> HandleStockVerify(long specID, string specCode, ProductSource3TP productSource3TP)
        {
            ResponseModel result = new ResponseModel();

            #region 获取规格

            ProductSpec spec = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                spec = work.ProductSpecRep.Get(specID);
                if (spec == null)
                {
                    result.Code = (int)CodeEnum.Success;
                    result.Message = "未找到对应规格：" + specID;
                    return result;
                }
            }
            #endregion

            #region 库存校验
            CPT_QueryAreaStockStateRequest request = QueryAreaStockService.GetInstance.GetRequest(specCode, JDCPTUtil.GetByProductSource3tp(productSource3TP));
            var queryStockStateResponse = await QueryAreaStockService.GetInstance.Invoke(request, 0, specCode, JDCPTUtil.GetByProductSource3tp(productSource3TP));
            if (queryStockStateResponse.code != "0" || queryStockStateResponse.result.success == false)
            {
                result.Code = (int)CodeEnum.Success;
                result.Message = "库存校验失败：" + queryStockStateResponse.result.errMsg;
                return result;
            }

            #endregion

            var hasStock = queryStockStateResponse.result.stockStateList.FirstOrDefault().areaStockState == 1;//库存状态。0：无货 1：有货 2：采购中

            long operateStock = 0;
            if (hasStock && spec.StoreCount == 0)
            {
                operateStock = +500; //开普勒有库存，但是猫酷库存为0时，需要新增500库存数
            }
            else if (hasStock == false && spec.StoreCount > 0)
            {
                operateStock = 0 - spec.StoreCount;//开普勒无库存，但是猫酷库存不为0，则需要修改猫酷库存为0
            }

            if (operateStock != 0)
            {
                #region 重新计算product,productSpec表上的库存数量

                using (UnitOfWork work = new UnitOfWork())
                {
                    TransactionOptions transactionOption = new TransactionOptions();
                    transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;

                    //TransactionScope 中不能有多个Context
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
                    {
                        StringBuilder sqlBuilder = new StringBuilder();

                        if (operateStock > 0)//加库存
                        {
                            sqlBuilder.Append(string.Format("update product_spec set StoreCount = StoreCount + {0} where ID = {1} ; ", operateStock, spec.ID));

                            sqlBuilder.Append(string.Format(" update product set StoreCount = StoreCount + {0} where ID = {1} ;", operateStock, spec.ProductID));

                        }
                        else
                        {//减库存
                            sqlBuilder.Append(string.Format("update product_spec set StoreCount = StoreCount + {0} where ID = {2} and StoreCount >= {1} ;", operateStock, -operateStock, spec.ID));

                            sqlBuilder.Append(string.Format(" update product set StoreCount = StoreCount + {0} where ID = {2}  and StoreCount >= {1} ;", operateStock, -operateStock, spec.ProductID));
                        }
                        int productResult = work.context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);
                        if (productResult == 2)
                        {
                            scope.Complete();
                        }
                        else
                        {
                            result.Code = (int)CodeEnum.Error;
                            result.Message = "操作库存更新失败，请重试";
                            return result;
                        }
                    }
                }

                #endregion
            }

            return result;
        }

        public void CreateReturnAddress(ReturnOrder returnOrder, string afsServiceId)
        {
            var returnAddress = ReturnAddressRep.Get(x => x.ReturnOrderID == returnOrder.ID);

            if (returnAddress != null)
            {
                return;//近在第一个售后服务单时加入回寄地址
            }
            try
            {
                #region 获取售后服务单回寄地址, 并新建ReturnAddress

                CPT_GetLogisticsAddressRequest request = new CPT_GetLogisticsAddressRequest()
                {
                    ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                    logisticsAddressParam = new LogisticsAddressParam()
                    {
                        afsServiceId = Convert.ToInt64(afsServiceId),
                        pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"]
                    }
                };

                var response = GetLogisticsAddressService.GetInstance.InvokeSync(request, returnOrder.MallID, afsServiceId, ShoppingMall.Enum.ThirdApiType.JDCPT);

                if (response.code == "0" && response.result.success)
                {
                    #region 新建ReturnAddress

                    returnAddress = new ReturnAddress()
                    {
                        MallID = returnOrder.MallID,
                        ShopID = returnOrder.ShopID,
                        OrderID = returnOrder.OrderID,
                        ReturnOrderID = returnOrder.ID,
                        Contact = response.result.data.contactsName,
                        Mobile = response.result.data.contactsMobile,
                        Phone = "",
                        ProvinceID = 0,
                        Province = "",
                        CityID = 0,
                        City = "",
                        DistrictID = 0,
                        District = "",
                        TownID = 0,
                        Town = "",
                        Address = response.result.data.address
                    };

                    ReturnAddressRep.Insert(returnAddress);

                    #endregion
                }

                #endregion
            }
            catch (Exception)
            {
                return;
            }
        }

        #region 京东江湖
        /// <summary>
        /// 京东江湖 售后单审核通过查询
        /// </summary>
        /// <param name="refund3tpMapping"></param>
        /// <param name="uid"></param>
        public void CheckJDRefundOrder(Refund3TPMapping refund3tpMapping, long uid)
        {
            SaleDetailInfoRequest saleDetailInfoRequest = new SaleDetailInfoRequest(uid)
            {
                serviceId = refund3tpMapping.ServiceID
            };

            var saleDetailInfoRes = JDOrderService.GetInstance.InvokeJDAPI<SaleDetailInfoResponse>(saleDetailInfoRequest, JDUrlConfig.SaleDetailInfo);

            if (saleDetailInfoRes.success == false)
            {
                throw new Exception("当前京东售后单查询失败，请重试");
            }

            if (saleDetailInfoRes.value.serviceStep == "20")
            {
                throw new Exception("第三方售后单已经驳回，请驳回");
            }

            if (saleDetailInfoRes.value.serviceStep == "60")
            {
                throw new Exception("第三方售后单已取消，请驳回");
            }

            if (saleDetailInfoRes.value.serviceStep == "10")
            {
                throw new Exception("第三方售后单还未审核，请稍后处理");
            }
        }

        /// <summary>
        /// 京东江湖 售后单审核通过查询
        /// </summary>
        /// <param name="refund3tpMapping"></param>
        /// <param name="uid"></param>
        public void CheckJDRefundOrderForConfirm(Refund3TPMapping refund3tpMapping, long uid)
        {
            SaleDetailInfoRequest saleDetailInfoRequest = new SaleDetailInfoRequest(uid)
            {
                serviceId = refund3tpMapping.ServiceID
            };

            var saleDetailInfoRes = JDOrderService.GetInstance.InvokeJDAPI<SaleDetailInfoResponse>(saleDetailInfoRequest, JDUrlConfig.SaleDetailInfo);

            if (saleDetailInfoRes.success == false)
            {
                throw new Exception("当前京东售后单查询失败，请重试");
            }
            //申请阶段(10),审核不通过(20),客服审核(21),商家审核(22),京东收货(31),商家收货(32), 京东处理(33),商家处理(34), 用户确认(40),完成(50), 取消(60);
            if (saleDetailInfoRes.value.serviceStep == "20")
            {
                throw new Exception("当前京东售后单审核不通过，请重置审核，并驳回");
            }

            if (saleDetailInfoRes.value.serviceStep != "40" && saleDetailInfoRes.value.serviceStep != "50")
            {
                throw new Exception("当前第三方订单状态(" + saleDetailInfoRes.value.serviceStepName + ")" + "不支持退款，请稍后重试");
            }
        }

        /// <summary>
        /// 京东江湖 确认售后
        /// </summary>
        /// <param name="refund3tpMapping"></param>
        /// <param name="uid"></param>
        public void JDRefundOrderConfirm(Refund3TPMapping refund3tpMapping, long uid)
        {
            SaleConfirmRequest saleConfirmRequest = new SaleConfirmRequest(uid)
            {
                serviceId = refund3tpMapping.ServiceID,
                orderNo = refund3tpMapping.ThirdPartyOrderNo
            };

            var saleConfirmRes = JDOrderService.GetInstance.InvokeJDAPI<SaleConfirmResponse>(saleConfirmRequest, JDUrlConfig.SaleConfirm);
        }
        #endregion




        /// <summary>
        /// 京东开普勒 售后单审核通过
        /// </summary>
        /// <param name="refund3tpMapping"></param>
        /// <returns></returns>
        public int CheckJDCOTRefundOrder(Refund3TPMapping refund3tpMapping, long mallID)
        {

            CPT_GetAfsServiceDetailRequest serviceDetailRequest = new CPT_GetAfsServiceDetailRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                afsServiceDetailParam = new AfsServiceDetailParam()
                {
                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                    afsServiceId = Convert.ToInt64(refund3tpMapping.ServiceID)
                }
            };

            var response = GetAfsServiceDetailService.GetInstance.InvokeSync(serviceDetailRequest, mallID, refund3tpMapping.ServiceID, ShoppingMall.Enum.ThirdApiType.JDCPT);

            if (response.code != "0" || response.result.success == false)
            {
                throw new Exception("当前京东售后单查询失败，请重试");
            }

            if (response.result.data.afsServiceStep == 20)
            {
                throw new Exception("第三方售后单已经驳回，请驳回");
            }

            if (response.result.data.afsServiceStep == 60)
            {
                throw new Exception("第三方售后单已取消，请驳回");
            }

            if (response.result.data.afsServiceStep == 10)
            {
                throw new Exception("第三方售后单还未审核，请稍后处理");
            }

            return response.result.data.approveResult;
        }
    }
}
