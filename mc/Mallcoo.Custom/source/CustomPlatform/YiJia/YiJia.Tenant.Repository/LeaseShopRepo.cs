using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiJia.Tenant.Entity;
using YiJia.Tenant.Repository.Mongo;

namespace YiJia.Tenant.Repository
{
    public class LeaseShopRepo : CustomBaseRepository_Mongo<LeaseShop, long>
    {
    }
}
