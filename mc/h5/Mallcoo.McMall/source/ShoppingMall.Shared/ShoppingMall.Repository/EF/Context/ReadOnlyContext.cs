using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository
{
    /// <summary>
    /// 从库EF上下文【只读】
    /// </summary>
    public class ReadOnlyContext : BaseContext
    {
        public ReadOnlyContext() : base("name=MySQLContext_ReadOnly")
        {

        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
