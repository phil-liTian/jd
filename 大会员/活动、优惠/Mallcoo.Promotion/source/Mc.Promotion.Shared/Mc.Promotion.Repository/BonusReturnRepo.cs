using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    public class BonusReturnRepo : MallSPBaseRepository_Mongo<BonusReturn, string>
    {
        public BonusReturnRepo() { }
    }
}
