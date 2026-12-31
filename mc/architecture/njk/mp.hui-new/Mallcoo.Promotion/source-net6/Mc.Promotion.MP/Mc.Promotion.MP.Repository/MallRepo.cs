using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallRepo: MallSPBaseRepository_Mongo<Mc.Mall.Entity.Mall,long>
    {
    }
}
