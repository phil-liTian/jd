using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.AuctionPayment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.AuctionPayment
{
    public class AuctionPaymentRepo : CustomBaseRepository_Mongo<AuctionPaymentOrder, long>
    {

    }

}
