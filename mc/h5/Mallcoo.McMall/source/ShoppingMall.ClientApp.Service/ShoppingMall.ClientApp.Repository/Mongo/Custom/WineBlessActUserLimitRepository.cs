using ShoppingMall.Entity.Custom.WineBlessAct;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    public class WineBlessActUserLimitRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActUserLimit, string>
    {
        #region 获取指定用户的领取数量
        /// <summary>
        /// 获取指定用户的领取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="roundNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public WineBlessActUserLimit GetByUser(long mallID, string roundNo, string mobile)
        {
            var filter = Filter.Where(x => x.Mobile == mobile && x.MallID == mallID && x.RoundNo == roundNo);
            return Get(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 更新用户创建数量（+1 操作）

        /// <summary>
        /// 更新用户创建数量（+1 操作）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="roundNo">活动期数</param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="maxCount">该用户当前批次的最大可领取数量</param>
        /// <returns></returns>
        public WineBlessActUserLimit AddGetCount(long mallID, string roundNo, string mobile, int maxCount)
        {
            var baseFilter = Filter.Where(x => x.MallID == mallID && x.RoundNo == roundNo);
            var mobileFilter = baseFilter & Filter.Where(x => x.Mobile == mobile);
            var data = Get(mobileFilter);

            #region 当前没有时，新增一条领取记录
            if (data == null)
            {
                data = new WineBlessActUserLimit { MallID = mallID, RoundNo = roundNo, Mobile = mobile, Count = 1 };
                try
                {
                    Insert(data, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    return data;
                }
                catch
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    data = Get(mobileFilter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    ////如果根据UID没获取到用户，再根据Mobile获取一次
                    //if (data == null)
                    //{
                    //    var mobileFilter = baseFilter & Filter.Where(x => x.Mobile == mobile);
                    //    data = Get(mobileFilter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    //}
                }
            }
            if (data == null) { return null; }
            #endregion

            #region 当前有时，更新这条领取记录的数量
            if (data.Count >= maxCount) { return null; }
            //需要maxCount当作查询条件
            var incFilter = Filter.Where(x => x.ID == data.ID && x.Count < maxCount);
            var update = Update.Inc(nameof(WineBlessActUserLimit.Count), 1);
            return FindOneAndUpdate(incFilter, update);
            #endregion
        }
        #endregion
    }
}
