using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Lease
{
    public static class LeaseOrderExtention
    {
        public static void Log(this LeaseOrder entity, string Operator, string operationInfo, long updatorId, string updator)
        {
            if (entity.Logs == null)
            {
                entity.Logs = new List<LeaseOrderRecordLog>();
            }
            entity.Logs.Add(new LeaseOrderRecordLog()
            {
                Operation = $"{Operator} ---> {operationInfo}",
                UpdatorID = updatorId,
                Updator = updator,
                UpdateTime = DateTime.Now
            });
        }
    }
}
