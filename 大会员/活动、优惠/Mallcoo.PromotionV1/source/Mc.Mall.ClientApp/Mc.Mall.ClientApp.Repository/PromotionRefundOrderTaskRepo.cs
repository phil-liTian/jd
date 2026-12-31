using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    public class PromotionRefundOrderTaskRepo : MallSPBaseRepository_Mongo<SPEntity.Promotion.PromotionRefundOrderTask, long>
    {
    }
}
