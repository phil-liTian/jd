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

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    public class WineBlessActivityDetailsRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActivityDetails, string>
    {
        public WineBlessActivityDetails GetByBlessCode(long mallID, string blessCode)
        {
            return Get(x => x.BlessCode == blessCode && x.MallID == mallID);
        }

        /// <summary>
        /// 查询券数量
        /// </summary>
        public int GetCouponCount(long mallID, string roundNo, long uid)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.Status == Mallcoo.Lib.Enum.Status.Normal && (x.UID == uid && x.IsGetCoupon || x.AcceptUID == uid && x.IsAcceptBless));
            var list = GetList(filter);
            if (list == null || list.Count == 0)
            {
                return 0;
            }

            return list.Count;
        }

        /// <summary>
        /// 收下祝福
        /// </summary>
        public WineBlessActivityDetails UpdateAcceptInfo(string id, long acceptUID, string acceptNickName, string acceptHeadImg, string acceptMobile, bool isAcceptBless)
        {
            var filter = Filter.Where(x => x.ID == id && !x.IsAccetpBless);
            var update = Update.Set(x => x.AcceptUID, acceptUID)
                .Set(x => x.AcceptUserName, acceptNickName)
                .Set(x => x.AcceptHeadImg, acceptHeadImg)
                .Set(x => x.AcceptMobile, acceptMobile)
                .Set(x => x.IsAccetpBless, true)
                .Set(x => x.IsAcceptBless, isAcceptBless)
                .Set(x => x.FirstAcceptTime, DateTime.Now)
                .Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 我的祝福列表
        /// </summary>
        public List<WineBlessActivityDetails> GetPageList(long mallID, string roundNo, long uid, MyBlessType myBlessType, int pi, int ps)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.Status == Status.Normal);
            if (myBlessType == MyBlessType.Send)
            {
                filter &= Filter.Where(x => x.UID == uid);
            }
            else if (myBlessType == MyBlessType.Accept)
            {
                filter &= Filter.Where(x => x.AcceptUID == uid);
            }

            SortDefinition<WineBlessActivityDetails> sort = Sort.Descending(o => o.CreateTime).Descending(o => o.UpdateTime);

            return GetList(filter, null, sort: sort, limit: ps, skip: (pi - 1) * ps);
        }

        /// <summary>
        /// 确认送出祝福
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public WineBlessActivityDetails Enable(string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.Status == Status.Freezed);
            var update = Update.Set(x => x.Status, Status.Normal)
                .Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        public bool Exists(long mallID, string roundNo, long uid, long acceptUID)
        {
            return Exists(t => t.MallID == mallID && t.ActConfigRoundNo == roundNo && t.UID == uid && t.AcceptUID == acceptUID && t.Status == Status.Normal);
        }

        /// <summary>
        /// 更新祝福发起人获得券
        /// </summary>
        /// <param name="id"></param>
        public void UpdateGetCoupon(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsGetCoupon, true)
                .Set(x => x.UpdateTime, DateTime.Now);

            FindOneAndUpdate(filter, update);
        }
    }
}
