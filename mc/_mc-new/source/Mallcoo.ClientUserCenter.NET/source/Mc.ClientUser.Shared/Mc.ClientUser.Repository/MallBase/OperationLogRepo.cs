

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class OperationLogRepo : MallSPBaseRepository_Mongo<OperationLog, string>
    {

        public async Task AddLog(long mallID,long updatorID, string updator, string tablename ,int operationType, object contentBe,object contentAf)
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
            await  InsertAsync(log);

        }
        
    }
}
