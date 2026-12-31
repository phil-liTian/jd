using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Parking
{
    public static class ParkingExtention
    {
        public static void Log(this ParkingReservationOrder entity, string Operator, string operationInfo, long updatorId, string updator)
        {
            if (entity.Logs == null)
            {
                entity.Logs = new List<ParkingReservationOrderLog>();
            }
            entity.Logs.Add(new ParkingReservationOrderLog()
            {
                Operation = $"{Operator} ---> {operationInfo}",
                UpdatorID = updatorId,
                Updator = updator,
                UpdateTime = DateTime.Now
            });
        }
    }
}
