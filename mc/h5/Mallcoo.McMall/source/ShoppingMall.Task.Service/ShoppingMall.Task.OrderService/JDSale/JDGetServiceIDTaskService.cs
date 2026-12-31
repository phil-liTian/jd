using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.Enum;
using ShoppingMall.Task.OrderService.Group;

namespace ShoppingMall.Task.OrderService
{
    public class JDGetServiceIDTaskService
    {
        #region GetInstance
        private static Lazy<JDGetServiceIDTaskService> _instance = new Lazy<JDGetServiceIDTaskService>(() => new JDGetServiceIDTaskService());
        public static JDGetServiceIDTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;
        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 300;

        #region 仓储
        static JDGetServiceIDTaskRepository JDGetServiceIDTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<JDGetServiceIDTaskRepository>();

        /// <summary>
        /// 第三方退款单关联关系表
        /// </summary>
        static Refund3TPMappingRepository refund3TPMappingRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<Refund3TPMappingRepository>();
            }
        }
        #endregion
        /// <summary>
        /// 刷新获取JD售后单ID任务
        /// </summary>
        public void JDGetServiceIDTask()
        {
            var list = JDGetServiceIDTaskRep.GetList(filterExp:o=>o.ExcuteCount< ExcuteCount,limit: _pageSize);
            if (list != null && list.Count > 0) {
                foreach (var item in list)
                {
                    #region 根据订单号查询服务单-可查询审核中的服务单

                    GetAfsServiceRequest getAfsServiceRequest = new GetAfsServiceRequest(item.UID)
                    {
                        orderNo = item.ThirdPartyOrderNo
                    };

                    var getAfsServiceRes = JDOrderService.GetInstance.InvokeJDAPI<List<GetAfsServiceResponse>>(getAfsServiceRequest, JDUrlConfig.SaleGetAfsService);

                    if (getAfsServiceRes.success == false || getAfsServiceRes.value.Count <= 0)
                    {
                        UpdateTaskRecord(item,"京东接口报错："+ getAfsServiceRes.resultMsg);
                        continue;
                    }
                    #endregion

                    #region 找到符合条件的售后单，可能找不到，因为JD那边会有延迟

                    var jdAfSales = getAfsServiceRes.value.Where(x => Convert.ToDateTime(x.afsApplyTime) > item.ApplyTime.ToUniversalTime().AddHours(8)).ToList();

                    if (jdAfSales == null || jdAfSales.Count<=0)
                    {
                        UpdateTaskRecord(item,"未找到符合条件的售后单");
                        continue;
                    }

                    #endregion

                    //if (jdAfSales.Count != item.JDSaleItems.Count)
                    //{
                    //    UpdateTaskRecord(item,"查询到的京东售后单数量与实际退款单数量不符");
                    //    continue;
                    //}

                    #region 生成Refund3TPMapping数据，用于关联第三方售后单
                    List<Refund3TPMapping> refund3TPMappings = new List<Refund3TPMapping>();

                    foreach (var afSales in jdAfSales)
                    {
                        refund3TPMappings.Add(new Refund3TPMapping()
                        {
                            OrderID = item.OrderID,
                            ReturnOrderID = item.ReturnOrderID,
                            OrderDetailID = item.OrderDetailID,
                            ReturnOrderDetailID = item.ReturnOrderDetailID,
                            ThirdPartyOrderNo = item.ThirdPartyOrderNo,
                            ThirdPartySkuID = Convert.ToInt64(item.ThirdPartySkuID),
                            ServiceID = afSales.afsServiceId,
                            ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request
                        });
                    }

                    refund3TPMappingRep.InsertBatch(refund3TPMappings);

                    #endregion

                    deleteTaskRecord(item);
                }
            }
        }
        private  void deleteTaskRecord(JDGetServiceIDTask task)
        {
            JDGetServiceIDTaskRep.DeleteOne(o => o.ID == task.ID);
        }
        private  void UpdateTaskRecord(JDGetServiceIDTask task, string msg="") {
            task.ExcuteCount += 1;

            if (string.IsNullOrEmpty(msg) == false)
            {
                task.ExcuteMessage = msg;
            }

            JDGetServiceIDTaskRep.UpdateOne(o => o.ID == task.ID, task);
        }
    }
}
