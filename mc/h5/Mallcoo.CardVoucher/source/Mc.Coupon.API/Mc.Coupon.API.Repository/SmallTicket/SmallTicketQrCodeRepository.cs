using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository.SmallTicket
{
    /// <summary>
    /// 小票二维码-异步仓储
    /// </summary>
    public class SmallTicketQrCodeRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<SmallTicketQrCode, long>
    {

    }
}
