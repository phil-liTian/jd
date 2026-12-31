using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using System.Data.Entity;
using MySqlEFConfigruration = MySql.Data.MySqlClient.MySqlConfiguration;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 订单
    /// </summary>
    [DependencyIoc(typeof(OrderRepository))]
    public class OrderRepository : EFRepositoryBase<Order, OrderConfig>
    {

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Order> Get(string id)
        {

            using (var context = CreateContext())
            {
                var order =  context.EntitySet.FirstOrDefault(x => x.ID == id);

                return order;
            }
        }

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Order>, long>> GetList(long mallID, string beginCreateTime, string endCreateTime, string beginPayTime, string endPayTime, string id, string tuanId, string orderStatus, string payType, string keyword, string orderName, string tuanType, int pageIndex, int pageSize, string groupStatus, string scoreStatus, string activityId, string groupId, string userId, string sendCouponStatus = "")
        {
            //long count = await GetFilter(MallId, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword);

            //var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //return new Tuple<List<Order>, long>(list, count);
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;

                var iQueryable = await GetFilter(dbSet, mallID, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword, orderName, tuanType, groupStatus, scoreStatus, activityId, groupId, userId, sendCouponStatus);
                //var iQueryable = context.EntitySet.Where(x =>
                //    (!bd.HasValue || x.CreateTime >= bd.Value)// &&
                //    //(string.IsNullOrEmpty(endCreateTime) || x.CreateTime <= DateTime.Parse(endCreateTime + " 23:59:59")) &&
                //    //(string.IsNullOrEmpty(beginPayTime) || x.PayTime >= DateTime.Parse(beginPayTime + " 00:00:00")) &&
                //    //(string.IsNullOrEmpty(endPayTime) || x.PayTime <= DateTime.Parse(endPayTime + " 23:59:59")) &&
                //    //(string.IsNullOrEmpty(id) || x.ID == id) &&
                //    //(string.IsNullOrEmpty(tuanId) || x.TuanId == long.Parse(tuanId)) &&
                //    //(string.IsNullOrEmpty(orderStatus) || x.OrderStatus == (OrderStatus)int.Parse(orderStatus)) &&
                //    //(string.IsNullOrEmpty(payType) || x.PayChannel == (PayType)int.Parse(payType)) &&
                //    //(string.IsNullOrEmpty(keyword) || x.UserMobile.Contains(keyword))
                //);
                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.CreateTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<Order>, long>(list, count);
            }
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<IQueryable<Order>> GetFilter(Microsoft.EntityFrameworkCore.DbSet<Order> dbSet, long mallID, string beginCreateTime = "", string endCreateTime = "", string beginPayTime = "", string endPayTime = "", string id = "", string tuanId = "", string orderStatus = "", string payType = "", string keyword = "", string orderName = "", string tuanType = "", string groupStatus = "", string scoreStatus = "", string activityId = "", string groupId = "", string userId = "", string sendCouponStatus = "")
        {
            IQueryable<Order> iQueryable = dbSet.Where(x => x.MallId == mallID);
            if (!string.IsNullOrEmpty(beginCreateTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(beginCreateTime + " 00:00:00", out beginTime))
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime >= beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime + " 23:59:59", out endTime))
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime <= endTime);
                }
            }
            if (!string.IsNullOrEmpty(beginPayTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(beginPayTime + " 00:00:00", out beginTime))
                {
                    iQueryable = iQueryable.Where(x => x.PayTime >= beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endPayTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endPayTime + " 23:59:59", out endTime))
                {
                    iQueryable = iQueryable.Where(x => x.PayTime <= endTime);
                }
            }
            if (!string.IsNullOrEmpty(id))
            {
                iQueryable = iQueryable.Where(x => x.ID.Contains(id));
            }
            if (!string.IsNullOrEmpty(tuanId))
            {
                long tid = long.Parse(tuanId);
                iQueryable = iQueryable.Where(x => x.TuanId == tid);
            }
            if (!string.IsNullOrEmpty(orderStatus))
            {
                OrderStatus os = (OrderStatus)int.Parse(orderStatus);
                switch (os)
                {
                    case OrderStatus.Created:
                        iQueryable = iQueryable.Where(x => x.OrderStatus == OrderStatus.Created);
                        break;
                    case OrderStatus.UserCanceled:
                        iQueryable = iQueryable.Where(x => x.OrderStatus == OrderStatus.UserCanceled || x.OrderStatus == OrderStatus.Expire || x.OrderStatus == OrderStatus.ScoreDeductFailed || x.OrderStatus == OrderStatus.GroupExpire);
                        break;
                    case OrderStatus.Payed:
                        iQueryable = iQueryable.Where(x => x.OrderStatus == OrderStatus.Payed || x.OrderStatus == OrderStatus.WaitDelivery || x.OrderStatus == OrderStatus.Deliveried || x.OrderStatus == OrderStatus.DeliveryFailed);
                        break;
                    default:
                        break;
                }
                //iQueryable = iQueryable.Where(x => x.OrderStatus == os);
            }
            if (!string.IsNullOrEmpty(payType))
            {
                int pt = int.Parse(payType);
                iQueryable = iQueryable.Where(x => x.PayChannel == pt);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                iQueryable = iQueryable.Where(x => x.UserMobile == keyword);
            }
            if (!string.IsNullOrEmpty(orderName))
            {
                iQueryable = iQueryable.Where(x => x.TuanName.Contains(orderName));
            }
            if (!string.IsNullOrEmpty(tuanType))
            {
                TuanType tt = (TuanType)int.Parse(tuanType);
                iQueryable = iQueryable.Where(x => x.TuanType == tt);
            }

            if (!string.IsNullOrEmpty(groupStatus))
            {
                GroupStatus gs = (GroupStatus)int.Parse(groupStatus);
                switch (gs)
                {
                    case GroupStatus.SpellSuccess:
                        iQueryable = iQueryable.Where(x => x.GroupStatus == GroupStatus.SpellSuccess);
                        break;
                    case GroupStatus.SpellFailed:
                        iQueryable = iQueryable.Where(x => x.GroupStatus == GroupStatus.SpellFailed);
                        break;
                    case GroupStatus.Spelling:
                        iQueryable = iQueryable.Where(x => x.GroupStatus == GroupStatus.Spelling || x.GroupStatus == GroupStatus.WaitOpen);
                        break;
                    default:
                        break;
                }
            }
            if (!string.IsNullOrEmpty(scoreStatus))
            {
                OrderResourceStatus ss = (OrderResourceStatus)int.Parse(scoreStatus);
                iQueryable = iQueryable.Where(x => x.ScoreStatus == ss);
            }
            //活动id
            if (!string.IsNullOrEmpty(activityId))
            {
                string activityInfo = "#" + activityId + "#";
                iQueryable = iQueryable.Where(x => x.ActivityInfo.Contains(activityInfo));
            }
            //拼团id
            if (!string.IsNullOrEmpty(groupId))
            {
                long gid = long.Parse(groupId);
                iQueryable = iQueryable.Where(x => x.GroupId == gid);
            }

            //用户id
            if (!string.IsNullOrEmpty(userId))
            {
                long uid = long.Parse(userId);
                iQueryable = iQueryable.Where(x => x.UserId == uid);
            }
            //发券状态
            if (!string.IsNullOrEmpty(sendCouponStatus))
            {
                SendCouponStatus ss = (SendCouponStatus)int.Parse(sendCouponStatus);
                iQueryable = iQueryable.Where(x => x.SendCouponStatus == ss);
            }
            return iQueryable;
        }



        /// <summary>
        /// 获取云闪付异常订单
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<TuanOrderViewModel>> GetYunShanFuOrders(DateTime startTime, DateTime endTime)
        {
            var paramers = new List<MySqlParameter>();
            paramers.Add(new MySqlParameter("@StartTime", startTime));
            paramers.Add(new MySqlParameter("@EndTime", endTime));

            string queryString = @"select
              a.Id,
              a.MallId,
              a.TuanId,
              a.CreateTime,
              a.UserMobile,
              a.BuyCount
            from
              `order` as a
              join orderitem as b on a.Id = b.OrderId
            WHERE
            a.TuanId in (201047,201048
              )
              AND a.CreateTime >= @StartTime
              AND a.CreateTime <= @EndTime
              and a.OrderStatus = 40
              AND b.OrderStatus = 61";


            using (var context = CreateContext())
            {
                //列表
                var list =  context.Database.SqlQueryRaw<TuanOrderViewModel>(queryString, paramers.ToArray()).ToList();
                return list;
            }
        }


        /// <summary>
        /// 获取云闪付异常订单
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<TuanOrderViewModel>> GetYunShanFuOrders2(DateTime startTime, DateTime endTime)
        {
            var paramers = new List<MySqlParameter>();
            paramers.Add(new MySqlParameter("@StartTime", startTime));
            paramers.Add(new MySqlParameter("@EndTime", endTime));

            string queryString = @"select
  a.Id,
  a.MallId,
  a.TuanId,
  a.CreateTime,
  a.UserMobile,
  a.BuyCount
from
  `order` as a
  join orderitem as b on a.Id = b.OrderId
WHERE
a.TuanId in (
187144,187143,183030,183029
  )
  AND a.CreateTime >= @StartTime
  AND a.CreateTime <= @EndTime
  and a.OrderStatus = 40
  AND b.OrderStatus = 61";


            using (var context = CreateContext())
            {
                //列表
                var list = context.Database.SqlQueryRaw<TuanOrderViewModel>(queryString, paramers.ToArray()).ToList();
                return list;
            }
        }




        /// <summary>
        /// 根据TuanId获取云闪付异常订单
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<TuanOrderViewModel>> GetYunShanFuOrdersByTuanId(DateTime startTime, DateTime endTime, long tuanId)
        {
            var paramers = new List<MySqlParameter>();
            paramers.Add(new MySqlParameter("@StartTime", startTime));
            paramers.Add(new MySqlParameter("@EndTime", endTime));
            paramers.Add(new MySqlParameter("@TuanId", tuanId));

            string queryString = @"select
  a.Id,
  a.MallId,
  a.TuanId,
  a.CreateTime,
  a.UserMobile,
  a.BuyCount
from
  `order` as a
  join orderitem as b on a.Id = b.OrderId
WHERE
a.TuanId in (
    @TuanId
  )
  AND a.CreateTime >= @StartTime
  AND a.CreateTime <= @EndTime
  and a.OrderStatus = 40
  AND b.OrderStatus = 61";


            using (var context = CreateContext())
            {
                //列表
                var list =  context.Database.SqlQueryRaw<TuanOrderViewModel>(queryString, paramers.ToArray()).ToList();
                return list;
            }
        }




        /// <summary>
        /// 根据ids获取订单表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Order>> GetByIds(IEnumerable<string> ids)
        {
            using (var context = CreateContext())
            {
                return  context.EntitySet.Where(x => ids.Contains(x.ID)).ToList();
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public bool Update(Order order)
        {
            order.Version++;
            using (var context = CreateContext())
            {
                context.Entry(order).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return context.SaveChanges() == 1;
            }
        }

        /// <summary>
        /// 获取云闪付订单
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<TuanOrderViewModel>> GetYunShanFuOrders3(DateTime startTime, DateTime endTime)
        {
            var paramers = new List<MySqlParameter>();
            paramers.Add(new MySqlParameter("@StartTime", startTime));
            paramers.Add(new MySqlParameter("@EndTime", endTime));

            string queryString = @"select
  a.Id,
  a.MallId,
  a.TuanId,
  a.CreateTime,
  a.UserMobile,
  a.BuyCount
from
  `order` as a
  join orderitem as b on a.Id = b.OrderId
WHERE
a.TuanId in (
    218933,
    218937,
    219273,
    218968,
    219068,
    219069,
    218889,
    218955,
    219102,
    217966
  )
  AND a.CreateTime >= @StartTime
  AND a.CreateTime <= @EndTime
  and a.OrderStatus = 40
  and a.sendcouponstatus = 50
  AND b.OrderStatus = 61";

            using (var context = CreateContext())
            {
                //列表
                var list = context.Database.SqlQueryRaw<TuanOrderViewModel>(queryString, paramers.ToArray()).ToList();
                return list;
            }
        }

    }
}
