using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 退单申请表
    /// </summary>
    public class ReturnOrderRepository : EFRepository<ReturnOrder, long>
    {
        public ReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context,readOnlyContextList)
        {

        }

        /// <summary>
        /// 添加一条退单申请信息
        /// </summary>
        /// <param name="returnOrder">退单申请表实体</param>
        /// <returns></returns>
        public ReturnOrder Add(ReturnOrder returnOrder)
        {
            return base.Insert(returnOrder);
        }

        /// <summary>
        /// 根据订单Id集合获取对应的退单集合
        /// </summary>
        /// <param name="orderIds">订单Id集合</param>
        /// <returns></returns>
        public IQueryable<ReturnOrder> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            return base.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据订单Id获取其对应的最新一条退款申请信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ReturnOrder GetByOrderId(long mallID,long uid,long orderId) 
        {
            return base.GetList(x => x.MallID == mallID && x.UID == uid && x.OrderID == orderId && x.Status == Status.Normal).OrderByDescending(x => x.ID).FirstOrDefault();
        }

        /// <summary>
        /// 根据订单明细Id获取其对应的最新一条退款申请信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ReturnOrder GetByOrderDetailId(long mallID, long uid, long returnOrderId)
        {
            return base.Get(x => x.MallID == mallID && x.UID == uid && x.ID == returnOrderId);
        }
       
        /// <summary>
        /// 用户-C端退款时发货，更新退款单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="eCompany"></param>
        /// <param name="eNumber"></param>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public int UserDelivered(long uid, string uName, long eCompany, string eNumber,long returnOrderID)
        {
            string sqlUpdate = string.Format(@"update `order_return` set 
            UpdatorID = {0},Updator = '{1}',UpdateTime = '{2}',ECompany='{3}',ENumber='{4}',ReturnOrderStatus={5},UserDeliveryTime='{6}'
            where UID = {7} and ID = {8} ",
            uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now,eCompany, eNumber,(int)ReturnOrderStatus.Delivering, DateTime.Now,uid, returnOrderID);

            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }
        
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public int CancelReturnOrder(long uid, string uName, long returnOrderID)
        {
            string sqlUpdate = string.Format(@"update `order_return` set 
            UpdatorID = {0},Updator = '{1}',UpdateTime = '{2}',ReturnOrderStatus={3},UserCancelTime='{4}'
            where UID = {5} and ID = {6} ",
            uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now, (int)ReturnOrderStatus.Canceled, DateTime.Now, uid, returnOrderID);

            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }
        
    }
}
