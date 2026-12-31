using Mallcoo.Mall.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Repository
{
    /// <summary>
    /// 异步仓储
    /// </summary>
    public class SmallTicketQrCodeRepository : MallSPBaseRepository_Mongo<SmallTicketQrCode, long>
    {
    }


    /// <summary>
    /// 同步仓储
    /// </summary>
    public class SmallTicketQrCodeRepositorySync : MallSPBaseRepositorySync_Mongo<SmallTicketQrCode, long>
    {
    }

}
