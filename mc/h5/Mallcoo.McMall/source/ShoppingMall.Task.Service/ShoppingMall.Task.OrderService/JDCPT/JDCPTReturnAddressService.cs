using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDCPT;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDCPT
{
    /// <summary>
    /// 京东开普勒售后单的退货地址补全任务
    /// </summary>
    public class JDCPTReturnAddressService
    {
        #region GetInstance
        private static Lazy<JDCPTReturnAddressService> lazy => new Lazy<JDCPTReturnAddressService>(() => { return new JDCPTReturnAddressService(); });
        public static JDCPTReturnAddressService GetInstance => lazy.Value;
        private JDCPTReturnAddressService() { }
        #endregion

        #region Init
        /// <summary>
        /// 抖店订单发货任务表 仓储
        /// </summary>
        private JDCPTReturnAddressTaskRepository jdcptReturnAddressTaskRep => RepositoryContainer.Resolve<JDCPTReturnAddressTaskRepository>();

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

        /// <summary>
        /// 售后回寄地址
        /// </summary>
        ReturnAddressRepository ReturnAddressRep { get { return RepositoryContainer.Resolve<ReturnAddressRepository>(); } }
        #endregion

        /// <summary>
        /// 待处理任务获取数量
        /// </summary>
        private const int TASK_WAIT_LIMIT = 10;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int TASK_MAX_COUNT = 3;

        /// <summary>
        /// 售后单退货地址补全任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> ReturnAddress()
        {
            #region 获取一批待处理任务
            List<JDCPTReturnAddressTask> taskList = jdcptReturnAddressTaskRep.GetBatchWait(TASK_WAIT_LIMIT, TASK_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            #endregion

            //单条任务处理
            foreach (JDCPTReturnAddressTask task in taskList)
            {
                HandleTask(task);
            }

            return JobResponse.Ok(null, $"处理完成，本次共处理 {taskList.Count} 条任务");
        }


        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private void HandleTask(JDCPTReturnAddressTask task)
        {
            #region 获取对应退单数据
            ReturnOrder returnOrder = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                returnOrder = work.ReturnOrderRep.GetById(task.ReturnOrderID);
            }
            if (returnOrder == null)
            {
                jdcptReturnAddressTaskRep.Finish(task.ID, false, $"未获取到对应退单信息，ReturnOrderID：{task.ReturnOrderID}");
                return;
            }
            List<Refund3TPMapping> r3tpList = refund3TPMappingRep.GetByReturnOrderID(task.ReturnOrderID);
            if (r3tpList.Count == 0)
            {
                jdcptReturnAddressTaskRep.Finish(task.ID, false, $"未获取到对应Refund3TPMapping信息，ReturnOrderID：{task.ReturnOrderID}");
                return;
            }

            //同一个商品一次退多个有可能会只有一条Refund3TPMapping有serviceID（只有一条售后单），所以此处要取一条有关联售后单的数据
            Refund3TPMapping r3tp = r3tpList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.ServiceID));
            if (r3tp == null || string.IsNullOrWhiteSpace(r3tp.ServiceID))
            {
                jdcptReturnAddressTaskRep.Finish(task.ID, false, $"对应Refund3TPMapping信息中的ServiceID全部为空，ReturnOrderID：{task.ReturnOrderID}");
                return;
            }
            #endregion

            //获取开普勒售后回寄地址
            JobResponse<string> createResponse = CreateReturnAddress(returnOrder, r3tp.ServiceID);
            jdcptReturnAddressTaskRep.Finish(task.ID, createResponse.Code == (int)Code.CodeEnum.Success, createResponse.Message);
        }


        /// <summary>
        /// 获取开普勒售后回寄地址
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="afsServiceId"></param>
        public JobResponse<string> CreateReturnAddress(ReturnOrder returnOrder, string afsServiceId)
        {
            var returnAddress = ReturnAddressRep.Get(x => x.ReturnOrderID == returnOrder.ID);

            if (returnAddress != null)
            {
                return JobResponse.Ok(null, "已经有退货地址，无需再处理");//近在第一个售后服务单时加入回寄地址
            }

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

            var response = GetLogisticsAddressService.GetInstance.InvokeSync(request, returnOrder.MallID, afsServiceId, ThirdApiType.JDCPT);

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

                return JobResponse.Ok(null, "创建商户退货地址成功");
            }

            #endregion

            return JobResponse.Bad(null, $"创建商户退货地址失败，错误：{response.result?.errMsg}");
        }
    }
}
