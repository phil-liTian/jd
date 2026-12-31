using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity.Tuan;

namespace Mc.Tuan.Repository.Abstract
{
    public interface ICouponExpiredRepository
    {
        Task Save(CouponExpired couponExpired);
        Task<bool> Exists(string id);
        List<CouponExpired> GetListByOrderItemId(string orderItemId);
    }
}
