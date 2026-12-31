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

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class OrderDetailRepository : EFRepository<OrderDetail, long>
    {
        public OrderDetailRepository(DbContext context) : base(context)
        { }

        /// <summary>
        /// 申请退单时，更新原订单明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public int ApplyRefundOrderDetail(long uid, string uName, long orderDetailId, int BackQuantity, double BackPrice, double BackPoints, double SubTotalPrice2, double SubTotalPoints2, decimal backParkingFee, bool isAllProgress = false)
        {
            string sqlUpdate = string.Format(@"  update `order_detail` set IsRefund = 1,IsRefunding = 1,IsAllRefund = 0,BackQuantity={0}, BackPrice={1}, BackPoints={2}, SubTotalPrice2={3}, SubTotalPoints2={4},
            UpdatorID = {5},Updator = '{6}',UpdateTime = '{7}',backParkingFee='{8}' where UID = {9} and ID = {10} and (OrderDetailStatus = {11} or {12}) ",
            BackQuantity, BackPrice, BackPoints, SubTotalPrice2, SubTotalPoints2, uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now,backParkingFee, uid, orderDetailId, (int)OrderDetailStatus.Normal, isAllProgress);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 新增订单详细对象
        /// </summary>
        /// <param name="orderDetail">订单详细实体</param>
        /// <returns></returns>
        public OrderDetail Add(OrderDetail orderDetail)
        {
            return base.Insert(orderDetail);
        }

        public IQueryable<OrderDetail> GetListOrderDetailByOrderTradeId(long orderTradeId)
        {
            return base.GetList(x => x.OrderTradeID == orderTradeId && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderMode == OrderMode.Order);
        }
    }
}
