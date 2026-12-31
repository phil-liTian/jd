using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MinFa;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class MinFaBusiness : BaseBusiness
    {
        #region 大会员同步记录
        private  MLong_CustomRepostory<MinFaMemberSyncRecord> minfaMemberSyncRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<MinFaMemberSyncRecord>>(); }
        }

        /// <summary>
        /// 绑定建行廿享卡会员记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<MinFaMemberSyncRecord>, long>> GetMinFaMemberSyncRecordList(long mallID, string mobile, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<MinFaMemberSyncRecord>.Filter.Where(x => x.MallID == mallID&&!x.IsDel);
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Builders<MinFaMemberSyncRecord>.Filter.And(filter, Builders<MinFaMemberSyncRecord>.Filter.Where(x => x.Mobile == mobile));
            }
            var sort = Builders<MinFaMemberSyncRecord>.Sort.Descending(x => x.CreateTime);
            var xtdBankMember = await minfaMemberSyncRecordRepository.TupleList(filter, sort, pageIndex, pageSize);

            return xtdBankMember;
        }
        #endregion
    }
}
