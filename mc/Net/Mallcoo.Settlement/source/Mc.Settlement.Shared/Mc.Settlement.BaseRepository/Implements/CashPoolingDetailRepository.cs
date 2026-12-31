using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Repository.Implements
{
    public class CashPoolingDetailRepository : BaseRepository<CashPoolingDetail, long>
    {
        public CashPoolingDetailRepository(IRepositoryModel rModel) : base(rModel)
        {
        }



    }
}
