using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ParkingReservation
{
    public interface ITrdParkingReservation
    {
        Task<FuncResult<bool>> NotifyParking(long mallId, ParkingReservationNotifyType type, ParkingArea parkArea, ParkingReservationOrder order);
    }
}
