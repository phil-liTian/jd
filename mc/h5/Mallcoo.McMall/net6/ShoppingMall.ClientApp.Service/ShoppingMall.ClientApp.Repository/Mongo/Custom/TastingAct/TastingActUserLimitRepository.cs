using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.TastingAct
{
    /// <summary>
    /// 用户创建酒局次数限制表 仓储
    /// </summary>
    public class TastingActUserLimitRepository : ShoppingMallCustomBaseRep_Mongo<TastingActUserLimit, string>
    {
        #region 获取指定用户的领取数量
        /// <summary>
        /// 获取指定用户的领取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="tacID"></param>
        /// <returns></returns>
        public TastingActUserLimit GetByUser(long mallID, long uid, string tacID)
        {
            var filter = Filter.Where(x => x.UID == uid && x.TacID == tacID && x.MallID == mallID);
            return Get(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 获取指定用户的领取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="tacID"></param>
        /// <returns></returns>
        public TastingActUserLimit GetByUser(long mallID, string mobile, string tacID)
        {
            var filter = Filter.Where(x => x.Mobile == mobile && x.TacID == tacID && x.MallID == mallID);
            return Get(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 更新用户创建数量（+1 操作）
        /// <summary>
        /// 更新用户创建数量（+1 操作）
        /// 相比上面注释的逻辑，此处无需做MaxCount判断（在创建酒局时会判断，在完成酒局时此处才会加1）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="tacID"></param>
        /// <returns></returns>
        public TastingActUserLimit AddGetCount(long mallID, long uid, string mobile, string tacID)
        {
            var baseFilter = Filter.Where(x => x.MallID == mallID && x.TacID == tacID);
            var uidFilter = baseFilter & Filter.Where(x => x.UID == uid);
            var data = Get(uidFilter);

            #region 当前没有时，新增一条领取记录
            if (data == null)
            {
                data = new TastingActUserLimit { MallID = mallID, UID = uid, Mobile = mobile, TacID = tacID, Count = 1 };
                try
                {
                    Insert(data, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    return data;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    data = Get(uidFilter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    //如果根据UID没获取到用户，再根据Mobile获取一次
                    if (data == null)
                    {
                        var mobileFilter = baseFilter & Filter.Where(x => x.Mobile == mobile);
                        data = Get(mobileFilter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                }
            }
            if (data == null) { return null; }
            #endregion

            #region 当前有时，更新这条领取记录的数量
            //需要maxCount当作查询条件
            var incFilter = Filter.Where(x => x.ID == data.ID);
            var update = Update.Inc(nameof(WineActivityUserLimit.Count), 1);
            return FindOneAndUpdate(incFilter, update);
            #endregion
        }
        #endregion

        #region 重置用户统计数量(-1操作)
        /// <summary>
        /// 重置每日统计数量(-1操作)
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="count">领取数量</param>
        /// <returns></returns>
        public TastingActUserLimit ReduceGetCount(string id, int count = 1)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Inc(nameof(WineActivityUserLimit.Count), -Math.Abs(count));
            return FindOneAndUpdate(filter, update);
        }
        #endregion
    }
}
