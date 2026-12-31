using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 酒局活动
    /// </summary>
    public class WineActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineActivity, long>
    {
        /// <summary>
        /// 获取我的酒局列表
        /// </summary>
        /// <param name="mallID">商场ID</param
        /// <param name="userID">用户ID</param>
        /// <param name="actNo">酒局批次号</param>
        /// <returns></returns>
        public List<WineActivity> GetListByMy(long mallID, long userID, string actNo)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.ActNo == actNo && x.Status == Status.Normal);
            var sort = Sort.Descending(x => x.CreateTime);

            return GetList(filter, sort: sort, limit: 200);
        }

        /// <summary>
        /// 获取指定用户当前正在进行中的酒局
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="actNo">酒局批次号</param>
        /// <returns></returns>
        public WineActivity GetProgress(long userID, long mallID, string actNo)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.ActNo == actNo && x.ActStatus == WineActivityStatus.InProgress && x.Status == Status.Normal);
            return Get(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity">酒局实体</param>
        public void Add(WineActivity entity)
        {
            //防止主从库同步延迟导致的数据校验失败
            Insert(entity, WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 获取指定的酒局活动
        /// </summary>
        /// <param name="id">酒局ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="actNo">酒局批次号</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public WineActivity GetByID(long id, long mallID, string actNo, long userID = 0)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.ActNo == actNo && x.Status == Status.Normal);
            if (userID > 0)
            {
                filter &= Filter.Where(x => x.UID == userID);
            }

            return Get(filter);
        }

        /// <summary>
        /// 获取指定用户的最新一个局
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public WineActivity GetNewByUser(long mallID, long userID, string actNo)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.ActNo == actNo && x.Status == Status.Normal);
            var sort = Sort.Descending(x => x.CreateTime);

            return Get(filter, sort: sort);
        }


        /// <summary>
        /// 给指定酒局活动增加数量
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public WineActivity IncCount(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ParticipantCount, 1).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 合成酒瓶
        /// </summary>
        /// <param name="id">酒局ID</param>
        public WineActivity Composed(long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.ActStatus == WineActivityStatus.InProgress && x.Status == Status.Normal);
            var update = Update.Set(x => x.ActStatus, WineActivityStatus.Composed).Set(x => x.ComposedTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 合成动画
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="id">酒局ID</param>
        public void ComposedAnimation(long mallID, long userID, long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.UID == userID && !x.ComposedAnimate && x.Status == Status.Normal);
            var update = Update.Set(x => x.ComposedAnimate, true).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }


        /// <summary>
        /// 确认领券
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="actNo">酒局批次号</param>
        /// <returns></returns>
        public WineActivity ConfirmGetCoupon(long userID, long mallID, string actNo)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.ActNo == actNo
            && x.ActStatus == WineActivityStatus.Composed && !x.GetCoupon && x.Status == Status.Normal);
            var update = Update.Set(x => x.GetCoupon, true).Set(x => x.GetCouponTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);
            var sort = Sort.Descending(x => x.CreateTime);

            return FindOneAndUpdate(filter, update, sort: sort);
        }
    }
}
