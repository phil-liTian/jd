using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.CMS.Repository.EF.BatchCustom.Model;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom
{
    /// <summary>
    /// 批量定制订单
    /// </summary>
    public class BatchCustomOrderRepository : EFRepository<BatchCustomOrder, long>
    {
        public BatchCustomOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }


        /// <summary>
        /// 获取批量定制单列表
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="productName"></param>
        /// <param name="bCOrderStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<int, List<BacthCustomOrderRepDto>> GetPageList(UnitOfWork work, long mallId, string productName, BCOrderStatus bCOrderStatus
            , string bcOrderNo, string userName, string mobile, int payType, int pageIndex = 1, int pageSize = 10, int bCReturnStatus = 0)
        {
            var bcOrderStatusList = new List<BCOrderStatus>();
            bcOrderStatusList.Add(bCOrderStatus);
            if (bCOrderStatus == BCOrderStatus.CancelBySystem)
            {
                bcOrderStatusList.Add(BCOrderStatus.CancelByUser);
            }

            var payTypeList = new List<PayType>();

            var query = from a in work.BatchCustomOrderRep.GetReadOnlyDbSet().AsNoTracking()
                        join b in work.BatchCustomOrderDetailRep.GetReadOnlyDbSet().AsNoTracking()
                        on a.ID equals b.BCOrderID
                        where a.MallID == mallId
                        && (bCOrderStatus == 0 || bcOrderStatusList.Contains(a.BCOrderStatus))
                        && (string.IsNullOrEmpty(productName) || b.ProductName.Contains(productName))
                        && (string.IsNullOrEmpty(bcOrderNo) || a.BCOrderNo.Contains(bcOrderNo))
                        && (string.IsNullOrEmpty(userName) || a.UserName.Contains(userName))
                        && (string.IsNullOrEmpty(mobile) || a.Mobile.Contains(mobile))
                        && (payType == 0 || (payType == 1 && a.PayType !=PayType.OfflineRemit) || (payType == 2 && a.PayType == PayType.OfflineRemit))
                        && (bCReturnStatus == 0 || (bCReturnStatus == 1 && a.HasRefunding)|| (bCReturnStatus == 10 && a.AllRefund))
                        group new { a, b } by a.ID into gp
                        select new BacthCustomOrderRepDto
                        {
                            ID = gp.Key,
                            Mobile = gp.FirstOrDefault().a.Mobile,
                            OrderNo = gp.FirstOrDefault().a.BCOrderNo,
                            OrderTradeID=gp.FirstOrDefault().a.OrderTradeID,
                            OrderStatus = gp.FirstOrDefault().a.BCOrderStatus,
                            PayType = gp.FirstOrDefault().a.PayType,
                            RemitStatus = gp.FirstOrDefault().a.RemitStatus,
                            ProductList = gp.Select(x => new BCOrderProductRepDto
                            {
                                ID=x.b.ID,
                                ProductName = x.b.ProductName,
                                Quantity = x.b.Quantity,
                                RemainQuantity=x.b.RemainQuantity,
                                SkuName = x.b.PropertyValueNames,
                                TotalPrice=x.b.SalePrice * x.b.Quantity,
                                SubTotalPrice2 = x.b.SubTotalPrice2,
                            }).OrderBy(t=>t.ID).ToList(),

                            UpdateTime = gp.FirstOrDefault().a.UpdateTime,
                            Updator = gp.FirstOrDefault().a.Updator,
                            UserName = gp.FirstOrDefault().a.UserName,
                            CreateTime = gp.FirstOrDefault().a.CreateTime
                        };
            return new Tuple<int, List<BacthCustomOrderRepDto>>(query.Select(x => x.ID).Count(), query.OrderByDescending(x => x.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList());
        }

        /// <summary>
        /// 更新订单状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="orderStatus"></param>
        /// <param name="uname"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool UpdateStatus(long id, BCOrderStatus orderStatus, string uname, long uid)
        {
            string sql = "  update `batch_custom_order` set " +
                   "bc_order_status = @bc_order_status," +
                   "updator_id = @updatorId,Updator = @updator,update_time = @updateTime " +
                   "where id = @id and bc_order_status!=@bc_order_status;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@bc_order_status",(int)orderStatus),
                new MySqlParameter("@updatorId",uid),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",uname),
           };
            return context.Database.ExecuteSqlCommand(sql, parms) > 0;
        }

      /// <summary>
      /// 线下支付时确认收款更新
      /// </summary>
      /// <param name="id"></param>
      /// <param name="orderStatus"></param>
      /// <param name="uname"></param>
      /// <param name="uid"></param>
      /// <returns></returns>
        public bool UpdateWhenRemitConfirm(long orderTradeID, RemitStatusEnum remitStatus, string uname, long uid)
        {
            string sql = "  update `batch_custom_order` set " +
                   "remit_status = @remitStatus," +
                   "updator_id = @updatorId,Updator = @updator,update_time = @updateTime " +
                   "where order_trade_id = @orderTradeID;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderTradeID",orderTradeID),
                new MySqlParameter("@remitStatus",(int)remitStatus),
                new MySqlParameter("@updatorId",uid),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",uname),
           };
            return context.Database.ExecuteSqlCommand(sql, parms) > 0;
        }

    }
}
