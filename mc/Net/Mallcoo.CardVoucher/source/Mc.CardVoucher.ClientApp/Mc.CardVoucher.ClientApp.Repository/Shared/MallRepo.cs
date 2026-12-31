using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Repository.Shared
{
    /// <summary>
    /// 商场(MallSPBaseRepository_Mongo)
    /// </summary>
    public class MallRepo : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.Mall, long>
    {

    }
}
