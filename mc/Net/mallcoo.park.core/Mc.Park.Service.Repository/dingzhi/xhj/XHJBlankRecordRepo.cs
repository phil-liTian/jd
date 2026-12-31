using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    public class XHJBlankRecordRepo : BaseRepository<XHJBlankRecord, string>
    {
        public XHJBlankRecordRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<XHJBlankRecord> GetModel(string mobile, long mallID, long parkID, int recordType)
        {
            var mobileBlank = await GetAsync(x => x.Mobile == mobile && x.MallID == mallID && x.ParkID == parkID && x.RecordType == recordType && x.Status == Enum.Status.Normal);
            return mobileBlank;
        }

    }
}
