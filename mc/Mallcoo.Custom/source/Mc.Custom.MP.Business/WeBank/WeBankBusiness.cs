using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeBank;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.WeBank
{
    public class WeBankBusiness:BaseBusiness
    {
        private MLong_CustomRepostory<EncryptFile> encryptFileRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<EncryptFile>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="StartNotifyTime"></param>
        /// <param name="EndNotifyTime"></param>
        /// <returns></returns>
        public async Task<Tuple<List<EncryptFile>, long>> GetEncryptFileList(long? mallid, DateTime? StartNotifyTime, DateTime? EndNotifyTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Builders<EncryptFile>.Filter.Where(e => e.MallID > 0);
            if (mallid.HasValue)
            {
                filter = Builders<EncryptFile>.Filter.And(filter, Builders<EncryptFile>.Filter.Where(x => x.MallID == mallid));
            }
            if (StartNotifyTime.HasValue)
            {
                filter = Builders<EncryptFile>.Filter.And(filter, Builders<EncryptFile>.Filter.Where(x => x.NotifyTime > StartNotifyTime));
            }
            if (EndNotifyTime.HasValue)
            {
                filter = Builders<EncryptFile>.Filter.And(filter, Builders<EncryptFile>.Filter.Where(x => x.NotifyTime <= EndNotifyTime));
            };
            var result = await encryptFileRepository.TupleList(filter, sort: Builders<EncryptFile>.Sort.Descending(x => x.NotifyTime), pageSize: pageSize, pageIndex: pageIndex);
            return result;

        }
    }
}
