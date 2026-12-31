using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.ClientApp.Repository.DTO;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class OrderDetailRepository : EFRepository<OrderDetail, long>
    {

        private readonly Expression<Func<OrderDetail, OrderDetailRepModel>> fieldPredicate = t => new OrderDetailRepModel
        {
            ID = t.ID,
            OrderID = t.OrderID,
            BackQuantity = t.BackQuantity,
            ProductCode = t.ProductCode,
            ProductID = t.ProductID,
            ProductName = t.ProductName,
            ProductSpecCode = t.ProductSpecCode,
            PropertyValueIds = t.PropertyValueIds,
            PropertyValueNames = t.PropertyValueNames,
            Quantity = t.Quantity,
            SalePrice = t.SalePrice,
            ShopID = t.ShopID,
            SubTotalPoints = t.SubTotalPoints,
            SubTotalPoints2 = t.SubTotalPoints2,
            SubTotalPrice = t.SubTotalPrice,
            SubTotalPrice2 = t.SubTotalPrice2
        };

        public OrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 根据订单ID获取该订单下的订单详情集合
        /// </summary>
        /// <param name="oid">OrderID</param>
        /// <returns></returns>
        public IEnumerable<OrderDetail> GetList(long oid)
        {
            IEnumerable<OrderDetail> orderDetailListMogoCursor = base.GetList(x => x.OrderID == oid && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderMode == OrderMode.Order);

            orderDetailListMogoCursor = orderDetailListMogoCursor.OrderByDescending(o => o.ID);
            return orderDetailListMogoCursor.ToList();
        }

        /// <summary>
        /// 根据Id获取订单详细的实体对象
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public OrderDetail GetOrderDetail(long id)
        {
            return base.Get(id);
        }

        /// <summary>
        /// 根据Ids集合获取对应的订单详细实体集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IQueryable<OrderDetail> GetListByIds(IList<long> ids)
        {
            return base.GetList(x => ids.Contains(x.ID) && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
        }

        /// <summary>
        /// 根据主订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public IQueryable<OrderDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            return base.GetList(x => orderIds.Contains(x.OrderID) && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderMode == OrderMode.Order);
        }
        /// <summary>
        /// 根据主退款订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public IQueryable<OrderDetail> GetListByRetrunOrderIds(IEnumerable<long> returnOrderDetailIds)
        {
            return base.GetList(x => returnOrderDetailIds.Contains(x.ID) && x.Status == Status.Normal && x.OrderMode == OrderMode.ReplenishOrder);
        }
        /// <summary>
        /// 根据订单交易Id集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderTradeIds"></param>
        /// <returns></returns>
        public IQueryable<OrderDetail> GetListOrderDetailByOrderTradeIds(IEnumerable<long> orderTradeIds)
        {
            return base.GetList(x => orderTradeIds.Contains(x.OrderTradeID) && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderMode == OrderMode.Order);
        }

        /// <summary>
        /// 根据订单交易Id获取对应的订单详细集合
        /// </summary>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        public IQueryable<OrderDetail> GetListOrderDetailByOrderTradeId(long orderTradeId)
        {
            return base.GetList(x => x.OrderTradeID == orderTradeId && x.Status == Status.Normal && x.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes) && x.OrderMode == OrderMode.Order);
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

        /// <summary>
        /// 更新订单详情数据状态（批量更新）
        /// </summary>
        /// <param name="idsStr"></param>
        /// <param name="orderProcessState"></param>
        public int UpdateOrderStatus(string idsStr, OrderProcessState orderProcessState)
        {
            string sqlUpdate = string.Format(" update order_detail set OrderProcessState = {0} where ID in ({1}) ", (int)orderProcessState, idsStr);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 申请退单时，更新原订单明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public int ApplyRefundOrderDetail(long uid, string uName, long orderDetailId, int BackQuantity, double BackPrice, double BackPoints, double SubTotalPrice2, double SubTotalPoints2, decimal backServiceFee, decimal backParkingFee)
        {
            string sqlUpdate = @"  update `order_detail` set IsRefund = 1,IsRefunding = 1,IsAllRefund = 0,BackQuantity=@BackQuatity, BackPrice=@BakcPrice, BackPoints=@BackPoints, SubTotalPrice2=@SubTotalPrice2, SubTotalPoints2=@SubTotalPoints2,
            backServiceFee=@backServiceFee,backParkingFee=@backParkingFee,
            UpdatorID = @UID,Updator = @UName,UpdateTime = @NowTime where UID = @UID and ID = @OrderDetailId and OrderDetailStatus = @OrderDetailStatus ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@BackQuatity",BackQuantity),
                new MySqlParameter("@BakcPrice",BackPrice),
                new MySqlParameter("@BackPoints",BackPoints),
                new MySqlParameter("@SubTotalPrice2",SubTotalPrice2),
                new MySqlParameter("@SubTotalPoints2",SubTotalPoints2),
                new MySqlParameter("@backServiceFee",backServiceFee),
                new MySqlParameter("@backParkingFee",backParkingFee),
                new MySqlParameter("@UID",uid),
                new MySqlParameter("@UName",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@NowTime",DateTime.Now),
                new MySqlParameter("@OrderDetailId",orderDetailId),
                new MySqlParameter("@OrderDetailStatus",(int)OrderDetailStatus.Normal),
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 用户取消退款时，更新订单明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public int CancelReturnOrder(long uid, string uName, long orderDetailId)
        {
            string sqlUpdate = string.Format(@"  update `order_detail` set IsRefund = 0,IsRefunding = 0,IsAllRefund = 0,
            UpdatorID = {0},Updator = '{1}',UpdateTime = '{2}' where UID = {3} and ID = {4} and OrderDetailStatus = {5} and IsRefunding = 1 ",
            uid, uName, DateTime.Now, uid, orderDetailId, (int)OrderDetailStatus.Normal);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 用户取消退款时，删除退单明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="returnOrderDetailId"></param>
        /// <returns></returns>
        public int DeleteReturnOrderDetail(long uid, string uName, long returnOrderDetailId)
        {
            string sqlUpdate = string.Format(@"  update `order_detail` set OrderDetailStatus={0},Status={1},
            UpdatorID = {2},Updator = '{3}',UpdateTime = '{4}' where UID = {5} and ID = {6}"
            , OrderDetailStatus.SystemClose, Status.Deleted, uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now, uid, returnOrderDetailId);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }


        /// <summary>
        /// 更新订单详情数据状态（批量且一条条更新）
        /// </summary>
        /// <param name="idsStr"></param>
        /// <param name="orderProcessState"></param>
        public int UpdateOrderStatus(List<Tuple<long, OrderProcessState>> odTupList)
        {
            int excuteCount = 0;
            foreach (var tup in odTupList)
            {
                string sqlUpdate = string.Format(" update order_detail set OrderProcessState = {0} where ID = {1} ", tup.Item2, tup.Item1);
                var resCount = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                excuteCount += resCount;
            }
            return excuteCount;
        }


        /// <summary>
        /// 取消未支付订单详细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public int CancelOrderDetail(long uid, string uName, long orderTradeId)
        {
            string sqlUpdate = string.Format(" update order_detail set Status = {0},UpdatorID = {1},Updator = '{2}',UpdateTime = '{3}' where OrderTradeID = {4} "
                , (int)Status.Deleted, uid, RepositoryConfig.GetEnCodeParam(uName), DateTime.Now, orderTradeId);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 订单详细表的支付（会员积分支付使用）
        /// </summary>
        /// <param name="orderProcessState">订单详细的处理状态</param>
        /// <param name="orderTradeId">所属订单交易Id</param>
        /// <param name="orderTradeNo">所属订单交易编号</param>
        /// <returns></returns>
        public int PayOrderDetail(OrderProcessState orderProcessState, long orderTradeId, string orderTradeNo)
        {
            string sqlUpdate = string.Format(" update order_detail set OrderProcessState = {0} where OrderTradeID = {1} and OrderTradeNo = '{2}' ", orderProcessState, orderTradeId, orderTradeNo);
            return context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
        }

        /// <summary>
        /// 获取订单详情并返回指定字段
        /// </summary>
        /// <param name="filterPredicate"></param>
        /// <param name="readPreference"></param>
        /// <returns></returns>
        public async Task<List<OrderDetailRepModel>> GetOrderDetailAsync(Expression<Func<OrderDetail, bool>> filterPredicate, ReadPreference readPreference = null)
        {
            return await GetList(filterPredicate, fieldPredicate, readPreference: readPreference).ToListAsync();
        }

        /// <summary>
        /// 退款时修改订单明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderDetailId"></param>
        /// <param name="BackQuantity"></param>
        /// <param name="BackPrice"></param>
        /// <param name="BackPoints"></param>
        /// <param name="SubTotalPrice2"></param>
        /// <param name="SubTotalPoints2"></param>
        /// <param name="backServiceFee"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public int ApplyRefundOrderDetail(long uid, string uName, long orderDetailId, int BackQuantity, double BackPrice, double BackPoints, double SubTotalPrice2, double SubTotalPoints2, decimal backServiceFee, UnitOfWork work)
        {
            string sqlUpdate = @"  update `order_detail` set IsRefund = 1,IsRefunding = 1,IsAllRefund = 0,BackQuantity=@BackQuatity, BackPrice=@BakcPrice, BackPoints=@BackPoints, SubTotalPrice2=@SubTotalPrice2, SubTotalPoints2=@SubTotalPoints2,
            backServiceFee=@backServiceFee,
            UpdatorID = @UID,Updator = @UName,UpdateTime = @NowTime where UID = @UID and ID = @OrderDetailId and OrderDetailStatus = @OrderDetailStatus ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@BackQuatity",BackQuantity),
                new MySqlParameter("@BakcPrice",BackPrice),
                new MySqlParameter("@BackPoints",BackPoints),
                new MySqlParameter("@SubTotalPrice2",SubTotalPrice2),
                new MySqlParameter("@SubTotalPoints2",SubTotalPoints2),
                new MySqlParameter("@backServiceFee",backServiceFee),
                new MySqlParameter("@UID",uid),
                new MySqlParameter("@UName",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@NowTime",DateTime.Now),
                new MySqlParameter("@OrderDetailId",orderDetailId),
                new MySqlParameter("@OrderDetailStatus",(int)OrderDetailStatus.Normal),
           };
            return work.context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

    }
}
