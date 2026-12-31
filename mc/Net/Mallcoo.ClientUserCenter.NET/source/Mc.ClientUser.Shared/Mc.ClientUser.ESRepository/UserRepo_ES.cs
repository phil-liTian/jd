using Mc.ClientUser.BaseRepository.ElasticSearch;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.Es;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.ESRepository
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserRepo_ES : ClientUserBaseRepository_ES<Mc.ClientUser.Entity.Es.User, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Mc.Mall.Entity.User>, long>> GetList(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Mall.Enum.Status? status, long? userid, long? sourceMallID, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, sourceMallID, true);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var data = await base.GetListAsync(filterFunc: t => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);
            data.Item2.ForEach(item => { item.Mobile = (item.Mobile_enc == null ? item.Mobile_enc : Mallcoo.Security.AES.Decrypt(item.Mobile_enc)); });
            //var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);
            List<Mc.Mall.Entity.User> userlist = new List<Mall.Entity.User>();
            userlist=ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Es.User>,List<Mc.Mall.Entity.User>>(data.Item2);
            return new Tuple<List<Mc.Mall.Entity.User>, long>(userlist, data.Item1);
        }

        public async Task<Tuple<List<Mc.Mall.Entity.User>, long>> GetListExport(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Mall.Enum.Status? status, long? userid, long? sourceMallID, int pageSize = 0)
        {
            QueryContainer filter;
            if (userid.HasValue)
            {
                filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, sourceMallID, false);
            }
            else
            {
                filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, null, sourceMallID, false);
            }
            //var filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, true);

            var data = await base.GetListAsync(filterFunc: t => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);
            data.Item2.ForEach(item => { item.Mobile = (item.Mobile_enc == null ? item.Mobile_enc : Mallcoo.Security.AES.Decrypt(item.Mobile_enc)); });

            List<Mc.Mall.Entity.User> userlist = new List<Mall.Entity.User>();
            userlist = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Es.User>, List<Mc.Mall.Entity.User>>(data.Item2);

            return new Tuple<List<Mc.Mall.Entity.User>, long>(userlist, data.Item1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallids"></param>
        /// <param name="nickName"></param>
        /// <param name="mobile"></param>
        /// <param name="applytimestart"></param>
        /// <param name="applytimeend"></param>
        /// <param name="status"></param>
        /// <param name="id"></param>
        /// <param name="isEquserid">为了和 id=LT 区分</param>
        /// <returns></returns>
        private QueryContainer GetFilter(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Mall.Enum.Status? status, long? id, long? sourceMallID, bool isEquserid = false)
        {
            QueryContainer allQuery = new QueryContainer();

            if (mallids != null && mallids.Count > 0)
            {
                allQuery = allQuery && new QueryContainerDescriptor<User>().Terms(t => t.Field(n => n.MallID).Terms(mallids));
            }
            if (!string.IsNullOrEmpty(nickName))
            {
                //allQuery = allQuery && new QueryContainer(new PrefixQuery() { Field = nameof(User.NickName) + _keyword, Value = nickName });
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(User.NickName) + _keyword, Value = "*" + nickName + "*" });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                mobile = Mallcoo.Security.AES.Encrypt(mobile);
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = "Mobile_enc" + _keyword, Value = mobile });
            }
            if (applytimestart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.CreateTime), GreaterThanOrEqualTo = applytimestart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (applytimeend.HasValue)
            {
                var endtime = applytimeend.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (status.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.Status), Value = status.Value });
            }
            else
            {
                var q = new QueryContainer(new TermQuery() { Field = nameof(User.Status), Value = Mall.Enum.Status.Deleted });
                allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { q } });
            }
            if (sourceMallID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.MallID), Value = sourceMallID.Value });
            }
            if (isEquserid)
            {
                if (id.HasValue)
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.ID), Value = id.Value });
                }
            }
            else
            {
                if (id.HasValue)
                {
                    allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.ID), LessThan = id.Value.ToString() });
                }
            }
            return allQuery;
        }

        #region 注销用户查询
        /// <summary>
        /// 注销用户列表
        /// </summary>
        /// <param name="mallids"></param>
        /// <param name="mobile"></param>
        /// <param name="applytimestart"></param>
        /// <param name="applytimeend"></param>
        /// <param name="loginOffTimeStart"></param>
        /// <param name="loginOffTimeEnd"></param>
        /// <param name="userid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Mc.Mall.Entity.User>, long>> GetLoginOffList(List<long> mallids, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, long? userid, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetLoginOffFilter(mallids, mobile, applytimestart, applytimeend, loginOffTimeStart, loginOffTimeEnd, userid);

            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var data = await base.GetListAsync(filterFunc: t => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);
            data.Item2.ForEach(item => { item.Mobile = (item.Mobile_enc == null ? item.Mobile_enc : Mallcoo.Security.AES.Decrypt(item.Mobile_enc)); });

            List<Mc.Mall.Entity.User> userlist = new List<Mall.Entity.User>();
            userlist = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Es.User>, List<Mc.Mall.Entity.User>>(data.Item2);

            return new Tuple<List<Mc.Mall.Entity.User>, long>(userlist, data.Item1);
        }
        /// <summary>
        /// 注销用户查询条件
        /// </summary>
        /// <param name="mallids"></param>
        /// <param name="mobile"></param>
        /// <param name="applytimestart"></param>
        /// <param name="applytimeend"></param>
        /// <param name="loginOffTimeStart"></param>
        /// <param name="loginOffTimeEnd"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private QueryContainer GetLoginOffFilter(List<long> mallids, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, long? id)
        {
            QueryContainer allQuery = new QueryContainer();

            if (mallids != null && mallids.Count > 0)
            {
                allQuery = allQuery && new QueryContainerDescriptor<User>().Terms(t => t.Field(n => n.MallID).Terms(mallids));
            }

            if (!string.IsNullOrEmpty(mobile))
            {
                mobile = Mallcoo.Security.AES.Encrypt(mobile);
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.Mobile_enc) + _keyword, Value = mobile });
            }
            if (applytimestart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.CreateTime), GreaterThanOrEqualTo = applytimestart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (applytimeend.HasValue)
            {
                var endtime = applytimeend.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (loginOffTimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.LoginOffTime), GreaterThanOrEqualTo = loginOffTimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (loginOffTimeEnd.HasValue)
            {
                var endtime = loginOffTimeEnd.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(User.LoginOffTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.ID), Value = id.Value });
            }
            allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.Status), Value = Mc.Mall.Enum.Status.Deleted });
            allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(User.IsUserLoginOff), Value = true });
            return allQuery;
        }
        #endregion
    }
}
