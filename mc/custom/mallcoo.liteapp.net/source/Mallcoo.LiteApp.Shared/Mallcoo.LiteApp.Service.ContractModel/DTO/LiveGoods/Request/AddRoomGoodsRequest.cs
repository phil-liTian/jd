using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class AddRoomGoodsRequest : RequestBase
    {
        public long[] GoodsIds { get; set; }

        public long RoomId { get; set; }
    }
}
