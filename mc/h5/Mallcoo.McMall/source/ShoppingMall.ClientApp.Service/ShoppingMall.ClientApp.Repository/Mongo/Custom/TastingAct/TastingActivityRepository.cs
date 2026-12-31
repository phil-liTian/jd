using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.TastingAct
{
    /// <summary>
    /// 酉无忌品鉴会用户参与活动仓储
    /// </summary>
    public class TastingActivityRepository : ShoppingMallCustomBaseRep_Mongo<TastingActivity, long>
    {
        /// <summary>
        /// 获取我的酒局列表
        /// </summary>
        /// <param name="mallID">商场ID</param
        /// <param name="userID">用户ID</param>
        /// <param name="tacID">品鉴会活动ID</param>
        /// <returns></returns>
        public List<TastingActivity> GetListByMy(long mallID, long userID, string tacID)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.TacID == tacID && x.Status == Status.Normal);
            var sort = Sort.Descending(x => x.CreateTime);

            return GetList(filter, sort: sort, limit: 200);
        }

        /// <summary>
        /// 获取指定用户当前正在进行中的酒局
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="tacID">品鉴会活动ID</param>
        /// <returns></returns>
        public TastingActivity GetProgress(long userID, long mallID, string tacID)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.TacID == tacID && x.ActStatus == WineActivityStatus.InProgress && x.Status == Status.Normal);
            return Get(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity">酒局实体</param>
        public void Add(TastingActivity entity)
        {
            //防止主从库同步延迟导致的数据校验失败
            Insert(entity, WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 获取指定的酒局活动
        /// </summary>
        /// <param name="id">酒局ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="tacID">品鉴会活动ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public TastingActivity GetByID(long id, long mallID, string tacID, long userID = 0)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.TacID == tacID && x.Status == Status.Normal);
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
        /// <param name="tacID">品鉴会活动ID</param>
        /// <returns></returns>
        public TastingActivity GetNewByUser(long mallID, long userID, string tacID)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.TacID == tacID && x.Status == Status.Normal);
            var sort = Sort.Descending(x => x.CreateTime);

            return Get(filter, sort: sort);
        }


        /// <summary>
        /// 给指定酒局活动增加数量
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public TastingActivity IncCount(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(x => x.ParticipantCount, 1).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 合成酒瓶
        /// </summary>
        /// <param name="id">酒局ID</param>
        public TastingActivity Composed(long id)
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
        /// <param name="tacID">品鉴会活动ID</param>
        /// <returns></returns>
        public TastingActivity ConfirmGetCoupon(long userID, long mallID, string tacID)
        {
            var filter = Filter.Where(x => x.UID == userID && x.MallID == mallID && x.TacID == tacID
            && x.ActStatus == WineActivityStatus.Composed && !x.GetCoupon && x.Status == Status.Normal);
            var update = Update.Set(x => x.GetCoupon, true).Set(x => x.GetCouponTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);
            var sort = Sort.Descending(x => x.CreateTime);

            return FindOneAndUpdate(filter, update, sort: sort);
        }

        /// <summary>
        /// 确认下单
        /// </summary>
        /// <param name="taID"></param>
        public void ConfirmOrder(long taID)
        {
            var filter = Filter.Where(x => x.ID == taID && x.GetCoupon && !x.IsOrder);
            var update = Update.Set(x => x.IsOrder, true).Set(x => x.OrderTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 获取指定活动下指定唯一码对应的酒局参与记录
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="tacID">品鉴会活动ID</param>
        /// <param name="code">唯一码</param>
        /// <returns></returns>
        public TastingActivity GetByActAndCode(long mallID, string tacID, string code)
        {
            var filter = Filter.Where(x => x.Code == code && x.TacID == tacID && x.MallID == mallID);

            return Get(filter, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
