using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 自增表
    /// </summary>
    public class AutoIncrementedRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.AutoIncremented, string>
    {
    }
}
