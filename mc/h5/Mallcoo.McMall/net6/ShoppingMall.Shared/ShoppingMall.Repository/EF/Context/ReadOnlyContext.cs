using System;
using System.Collections.Generic;
using System.Configuration;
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
        private static string connString = ConfigurationManager.AppSettings["MySQLContext_ReadOnly"] ?? "";
        public ReadOnlyContext() : base(connString)
        {

        }
        //public ReadOnlyContext() : base("name=MySQLContext_ReadOnly")
        //{

        //}

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
