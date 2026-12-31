using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    public class WineBlessActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActivity, long>
    {
        public WineBlessActivity UpdateLastTime(long mallID, string roundNo, long UID, DateTime time)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.UID == UID);
            var update = Update.Set(x => x.LastTime, time).Set(x => x.UpdateTime, time);
            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 查询祝福榜列表
        /// </summary>
        public List<WineBlessActivity> GetSortList(long mallID, string roundNo, int limit)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.Status == Status.Normal && x.BlessSortNum > 0);
            var sort = Sort.Ascending(x => x.BlessSortNum).Ascending(x => x.LastAcceptTime);
            return GetList(filter, sort: sort, limit: limit);
        }

        public List<WineBlessActivity> GetInUIDList(long mallID, string roundNo, List<long> uids)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && uids.Contains(x.UID) && x.Status == Status.Normal);
            return GetList(filter);
        }

        public WineBlessActivity GetByUID(long mallID, string roundNo, long uid)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.UID == uid && x.Status == Status.Normal);
            return Get(filter);
        }

        /// <summary>
        /// 更新祝福接收时间和数量
        /// </summary>
        /// <param name="uid"></param>
        public void UpdateAcceptInfo(long mallID, string roundNo, long uid)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.UID == uid && x.Status == Status.Normal);

            DateTime now = DateTime.Now;
            var update = Update.Inc(x => x.AcceptSum, 1).Set(x => x.LastAcceptTime, now).Set(x => x.UpdateTime, now);
            FindOneAndUpdate(filter, update);
        }


        /// <summary>
        /// 更新券数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public WineBlessActivity UpdateCouponCount(long mallID, string roundNo, long uid, int couponCount)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.UID == uid && x.Status == Status.Normal);
            var update = Update.Set(x => x.GetCouponSum, couponCount);
            return FindOneAndUpdate(filter, update);
        }

        public bool Exists(long mallID, string roundNo, long uid)
        {
            return Exists(t => t.MallID == mallID && t.ActConfigRoundNo == roundNo && t.UID == uid && t.Status == Status.Normal);
        }

        public WineBlessActivity UpdateSendUserInfo(long id, string nickName, string headImg, bool isDistributor)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.NickName, nickName).Set(x => x.HeadImg, headImg).Set(x => x.IsDistributor, isDistributor);
            return FindOneAndUpdate(filter, update);
        }
    }
}
