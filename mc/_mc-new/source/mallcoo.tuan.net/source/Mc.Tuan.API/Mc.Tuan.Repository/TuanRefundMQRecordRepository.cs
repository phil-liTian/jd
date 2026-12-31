using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanRefundMQRecordRepository))]
    public class TuanRefundMQRecordRepository: BaseRepository_Mongo<TuanRefundMQRecord, long>, ITuanRefundMQRecordRepository
    {
        class TuanRefundMQRecordRepositorySync : BaseSyncRepository<TuanRefundMQRecord, long>
        {
            public void InsertSync(TuanRefundMQRecord record)
            {
                base.Insert(record);
            }
        }


        TuanRefundMQRecordRepositorySync _syncRepository = null;
        TuanRefundMQRecordRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new TuanRefundMQRecordRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }

        public void InsertSync(TuanRefundMQRecord entity)
        {
            SyncRepository.InsertSync(entity);
        }

        public async Task Insert(TuanRefundMQRecord entity)
        {
            await base.InsertAsync(entity);
        }


    }
}
