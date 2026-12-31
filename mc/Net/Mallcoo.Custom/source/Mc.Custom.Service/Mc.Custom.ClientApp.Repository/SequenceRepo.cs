using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Witness;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    public class SequenceRepo : CustomBaseRepository_Mongo<Sequence, string>
    {
        public async Task<long> Next(long mallID, string id)
        {
            //isUpsert为true时，需要在ID和MallID字段上加唯一索引，才能保证唯一插入
            var sequence = await FindOneAndUpdateAsync(Filter.Where(s => s.ID == id && s.MallID == mallID), Builders<Sequence>.Update.Inc(s => s.IncID, 1), true);
            if (sequence == null)
            {
                return 0L;
            }
            return sequence.IncID;
        }

    }
}
