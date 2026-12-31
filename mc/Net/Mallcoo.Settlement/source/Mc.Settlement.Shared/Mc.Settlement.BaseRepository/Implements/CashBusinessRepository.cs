using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Repository.Implements
{
    public class CashBusinessRepository : BaseRepository<CashBusiness, long>
    {
        public CashBusinessRepository(IRepositoryModel rModel):base(rModel)
        {
        }
    }
}
