using EntityFramework.Repository;
using ShoppingMall.CMS.Repository.EF.BatchCustom.Model;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom
{
    /// <summary>
    /// 批量下单退单
    /// </summary>
    public class BatchCustomReturnOrderRepository : EFRepository<BatchCustomReturnOrder, long>
    {
        public BatchCustomReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
         : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 获取退款列表
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="bCOrderNo"></param>
        /// <param name="bCReturnStatus"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="completeStartTime"></param>
        /// <param name="completeEndTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<int, List<BacthCustomReturnOrderRepDto>> GetPageList(UnitOfWork work, long mallID, string mobile, string bCOrderNo, BCReturnStatus bCReturnStatus, DateTime? applyStartTime, DateTime? applyEndTime, DateTime? completeStartTime, DateTime? completeEndTime, int pageIndex, int pageSize)
        {
            var query = from a in work.BatchCustomReturnOrderRep.GetReadOnlyDbSet()
                        join b in work.BatchCustomOrderRep.GetReadOnlyDbSet().AsNoTracking()
                        on a.BCOrderID equals b.ID
                        where a.MallID == mallID && a.Status == Mallcoo.Lib.Enum.Status.Normal
                        && (mobile=="" || mobile==null || b.Mobile == mobile)
                        && (bCOrderNo=="" || bCOrderNo==null || b.BCOrderNo == bCOrderNo)
                        && (bCReturnStatus == 0 || a.ReturnStatus == bCReturnStatus)
                        && (!applyStartTime.HasValue || a.ApplyTime >= applyStartTime.Value)
                        && (!applyEndTime.HasValue || a.ApplyTime <= applyEndTime.Value)
                        && (!completeStartTime.HasValue || (a.ReturnStatus == BCReturnStatus.Returned && a.CompleteTime >= completeStartTime.Value))
                        && (!completeEndTime.HasValue || (a.ReturnStatus == BCReturnStatus.Returned && a.CompleteTime <= completeEndTime.Value))
                        select new BacthCustomReturnOrderRepDto
                        {
                            ID = a.ID,
                            ShopID=a.ShopID,
                            ReturnOrderNo=a.RefundNo,
                            ApplyTime = a.ApplyTime,
                            CheckTime = a.CheckTime,
                            CompleteTime = a.CompleteTime,
                            Mobile = b.Mobile,
                            OrderNo = b.BCOrderNo,
                            OrderTime = b.CreateTime,
                            PayType = a.PayType,
                            RejectReason = a.RejectReason,
                            ReturnNote = a.ReturnNote,
                            ReturnOrderStatus = a.ReturnStatus,
                            ReturnReason = a.ReturnReason,
                            UpdateTime = a.UpdateTime,
                            Updator = a.Updator,
                            UserName = b.UserName,
                            RejectTime=a.RejectTime
                        };
            return new Tuple<int, List<BacthCustomReturnOrderRepDto>>(query.Select(x => x.ID).Count(), query.OrderByDescending(x => x.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList());
        }
    }
}
