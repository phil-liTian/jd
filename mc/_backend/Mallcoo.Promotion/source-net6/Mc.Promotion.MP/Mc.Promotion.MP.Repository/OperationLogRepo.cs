using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    public class OperationLogRepo : MallSPBaseRepository_Mongo<OperationLog, string>
    {
        public async Task AddLog(long mallID, long updatorID, string updator, string tablename, int operationType, object contentBe, object contentAf)
        {
            OperationLog log = new OperationLog()
            {
                MallID = mallID,
                OperatingID = updatorID,
                OperatingName = updator,
                OperationType = operationType,
                TableName = tablename,
                ContentAfter = contentAf,
                ContentBefore = contentBe
            };
            await InsertAsync(log);

        }
    }
}
