using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.CMS.Repository.EF.BatchCustom.Model;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.BatchCustom
{
    public class BatchCustomOrderDetailRepository : EFRepository<BatchCustomOrderDetail, long>
    {
        public BatchCustomOrderDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        { }

        public bool UpdateQty(long id, int qty,long userId,string uname)
        {
            string sql = "  update `batch_custom_order_detail` set " +
                    "remain_quantity =remain_quantity+ @RemainQuantity," +
                    "updator_id = @updatorId,Updator = @updator,update_time = @updateTime " +
                    "where id = @id and remain_quantity>=-@RemainQuantity";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@RemainQuantity",qty),
                new MySqlParameter("@updatorId",userId),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",uname),
           };
            return  context.Database.ExecuteSqlCommand(sql, parms)>0;
        }

        /// <summary>
        /// 获取退单明细
        /// </summary>
        /// <param name="work"></param>
        /// <param name="returnOrderIDs"></param>
        /// <returns></returns>
        public List<BCReturnOrderDetailRepDto> GetList(UnitOfWork work, List<long> returnOrderIDs)
        {
            var query = from a in work.BCReturnOrderDetailRep.GetReadOnlyDbSet().AsNoTracking()
                        join b in work.BatchCustomOrderDetailRep.GetReadOnlyDbSet().AsNoTracking()
                        on a.BCOrderDetailID equals b.ID
                        select new BCReturnOrderDetailRepDto
                        {
                            BackPoints=a.ReturnBonus,
                            BackPrice=a.ReturnAmount,
                            ProductName=b.ProductName,
                            Quantity=a.Quantity,
                            SumPrice=b.SumPrice,
                            ReturnOrderID =a.BCReturnOrderID,
                            SkuName=b.PropertyValueNames,
                            TotalPrice=b.SubTotalPrice,
                            TotalPoints=b.SubTotalPoints,
                        };
            return query.ToList();
        }
    }
}
