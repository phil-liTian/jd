using Mallcoo.BzLog.AOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.MP.Repository
{
    public class BzLogImplAttribute: BzLogAdviceAsync
    {

        public BzLogImplAttribute()
        {
            BzType = 5;
            ConnName = "MongoDB_Tuan";
            DBName = "Tuan";
            EntityName = "Mc.Tuan.Entity.TuanOffer";
        }

    }
}
