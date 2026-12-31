using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Repository.Implements
{
    public class SaleManageProductSubRepository : BaseRepository<SaleManageProductSub, long>
    {
        public SaleManageProductSubRepository(IRepositoryModel rModel):base(rModel)
        {
        }
    }
}
