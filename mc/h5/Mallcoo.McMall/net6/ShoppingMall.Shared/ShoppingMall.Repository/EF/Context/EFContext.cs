using ShoppingMall.Repository.EF.Config;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace ShoppingMall.Repository
{
    /// <summary>
    /// 主库EF上下文
    /// </summary>
    public class EFContext : BaseContext
    {
        private static string connString = ConfigurationManager.AppSettings["MySQLContext"] ?? "";
        public EFContext()
            : base(connString)
        {
            //this.Database.Log = Console.WriteLine;
        }
        //public EFContext()
        //    : base("name=MySQLContext")
        //{

        //}

        static EFContext()
        {
            //Database.SetInitializer<EFContext>(new CreateDatabaseIfNotExists<EFContext>());
        }




        public void Update<Entity>(Entity entity) where Entity : class
        {
            this.Set<Entity>().Attach(entity);
            this.Entry<Entity>(entity).State = EntityState.Modified;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
