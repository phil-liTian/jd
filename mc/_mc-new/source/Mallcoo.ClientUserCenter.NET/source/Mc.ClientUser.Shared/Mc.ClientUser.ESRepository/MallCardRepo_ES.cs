
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Mc.ClientUser.BaseRepository.ElasticSearch;
using NEST.Repository;
using Nest;
using MongoDB.Driver;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.ESRepository
{
    /// <summary>
    /// 商场会员卡-es-异步仓储
    /// </summary>
    public class MallCardRepo_ES : ClientUserBaseRepository_ES<Mc.ClientUser.Entity.Es.MallCard, long>
    {
        public async Task<Tuple<List<Mc.ClientUser.Entity.MallCard>, long>> GetList(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Mall.Enum.Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd, long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetQueryContainer(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID, activeTimeStart, activeTimeEnd, null);
            //QueryContainer filter = new QueryContainer();
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            //count = await CountAsync(filter);
            data.Item2.ForEach(item =>
            {
                item.Mobile = (item.Mobile == null ? item.Mobile_enc : Mallcoo.Security.AES.Decrypt(item.Mobile_enc));
                item.UserName = (item.UserName == null ? item.UserName_enc : Mallcoo.Security.AES.Decrypt(item.UserName_enc));
                item.IDNum = (item.IDNum == null ? item.IDNum_enc : Mallcoo.Security.AES.Decrypt(item.IDNum_enc));
                item.Address = (item.Address == null ? item.Address_enc : Mallcoo.Security.AES.Decrypt(item.Address_enc));
            });

            List<Mc.ClientUser.Entity.MallCard> mallcardlist = new List<Mc.ClientUser.Entity.MallCard>();
            mallcardlist = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Es.MallCard>, List<Mc.ClientUser.Entity.MallCard>>(data.Item2);

            return new Tuple<List<Mc.ClientUser.Entity.MallCard>, long>(mallcardlist, data.Item1);
        }

        public async Task<Tuple<List<Mc.ClientUser.Entity.MallCard>, long>> GetListExport(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Mall.Enum.Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd, long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, int pageSize = 10000, long? id = null)
        {
            QueryContainer filter;
            if (id.HasValue)
            {
                filter = GetQueryContainer(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID, activeTimeStart, activeTimeEnd, id);
            }
            else
            {
                filter = GetQueryContainer(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID, activeTimeStart, activeTimeEnd, null);
            }

            //var filter = GetQueryContainer(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, null);

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, sortExp: p => p.ID, sortType: SortOrder.Descending);
            data.Item2.ForEach(item =>
            {
                item.Mobile = (item.Mobile == null ? item.Mobile_enc : Mallcoo.Security.AES.Decrypt(item.Mobile_enc));
                item.UserName = (item.UserName == null ? item.UserName_enc : Mallcoo.Security.AES.Decrypt(item.UserName_enc));
                item.IDNum = (item.IDNum == null ? item.IDNum_enc : Mallcoo.Security.AES.Decrypt(item.IDNum_enc));
                item.Address = (item.Address == null ? item.Address_enc : Mallcoo.Security.AES.Decrypt(item.Address_enc));
            });

            List<Mc.ClientUser.Entity.MallCard> mallcardlist = new List<Mc.ClientUser.Entity.MallCard>();
            mallcardlist = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Es.MallCard>, List<Mc.ClientUser.Entity.MallCard>>(data.Item2);

            return new Tuple<List<Mc.ClientUser.Entity.MallCard>, long>(mallcardlist, data.Item1);
        }

        private QueryContainer GetQueryContainer(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Mall.Enum.Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd, long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, long? id)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.MallID), Value = mallID.Value });
            }
            if (uid.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.UID), Value = uid.Value });
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(MallCard.CardNo) + _keyword, Value = "*" + cardno + "*" });
                //allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.CardNo) + _keyword, Value = cardno });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                mobile = Mallcoo.Security.AES.Encrypt(mobile);
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = "Mobile_enc" + _keyword, Value = mobile });
            }
            if (cardtypeid.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.CardTypeID), Value = cardtypeid.Value });
            }
            if (applytimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.ApplyTime), GreaterThanOrEqualTo = applytimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                //filterList.Add(Filter.Lte(x => x.ApplyTime, endtime));
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.ApplyTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (bonusstart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.Bonus), GreaterThanOrEqualTo = bonusstart.Value.ToString() });
            }
            if (bonusend.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.Bonus), LessThanOrEqualTo = bonusend.Value.ToString() });
            }
            if (isbinduser.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.IsBindUser), Value = isbinduser.Value });
            }
            if (status.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.Status), Value = status.Value });
            }
            else
            {
                var q = new QueryContainer(new TermQuery() { Field = nameof(MallCard.Status), Value = Mall.Enum.Status.Deleted });
                allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { q } });
            }
            if (dataSource.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.DataSource), Value = dataSource.Value });
            }
            if (!string.IsNullOrEmpty(refid))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.RefID) + _keyword, Value = refid });
            }
            if (createtimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.CreateTime), GreaterThanOrEqualTo = createtimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (createtimeEnd.HasValue)
            {
                var endtime = createtimeEnd.Value.AddDays(1).AddSeconds(-1);
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.CreateTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (id.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.ID), LessThan = id.Value.ToString() });
            }
            if (sourceMallID.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(MallCard.SourceMallID), Value = sourceMallID.Value });
            }
            if (activeTimeStart.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.BISyncTime), GreaterThanOrEqualTo = activeTimeStart.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (activeTimeEnd.HasValue)
            {
                //var endtime = activeTimeEnd.Value.AddDays(1).AddSeconds(-1);
                //allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.BISyncTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
                //BISyncTime字段不存在或者BISyncTime=null或者BISyncTime大于等于DateTime
                QueryContainer existsq = new QueryContainer(new ExistsQuery() { Field = nameof(MallCard.BISyncTime) });
                QueryContainer mq = new QueryContainer(new TermQuery() { Field = nameof(MallCard.BISyncTime), Value = null });
                var endtime = activeTimeEnd.Value.AddDays(1).AddSeconds(-1);
                QueryContainer sq = new QueryContainer(new TermRangeQuery() { Field = nameof(MallCard.BISyncTime), LessThanOrEqualTo = endtime.ToUniversalTime().ToString(_dateTimeFormat) });
                //!existsq为不存在BISyncTime字段的数据
                QueryContainer msq = mq || sq || !existsq;
                allQuery = allQuery && msq;
            }
            return allQuery;
        }
    }
}
