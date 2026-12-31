using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Repository.Implements
{
    public class BusinessCashPoolingRepository : BaseRepository<BusinessCashPooling, long>
    {
        public BusinessCashPoolingRepository(IRepositoryModel rModel):base(rModel)
        {
        }
    }
}
