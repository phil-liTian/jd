using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.ModelConfiguration;
using Mc.Tuan.Config;
//using static Google.Protobuf.Collections.MapField<TKey, TValue>;

namespace Mc.Tuan.BaseRepository.EntityFramework
{

    //public class EFContext<TEntity, TEntityConfig> : EFContextBase<TEntity, TEntityConfig>
    //     where TEntityConfig : EntityTypeConfiguration<TEntity>, new(),
    //     TEntity : class
    //{
    //    public Microsoft.EntityFrameworkCore.DbSet<TEntity> EntitySet { get; set; }



    //}

    //public class EFContextBase<TEntity, TEntityConfig> : Microsoft.EntityFrameworkCore.DbContext
    //    where where TEntityConfig : EntityTypeConfiguration<TEntity>, new()
    //{


    //    protected override void OnConfiguring(DbContextOptionsBuilder options)
    // => options.UseMySQL($"Data Source=master-t.mysql;port=3306;Initial Catalog=tuan;user id=mallcoo;password=09.oikjmN;Compress=false;Pooling=true;Min Pool Size=0;Max Pool Size=500;");


    //    protected override void OnModelCreating(ModelBuilder modelBuilder)
    //    {
    //        modelBuilder.ApplyConfiguration<TEntityConfig>(new TEntityConfig());
    //        base.OnModelCreating(modelBuilder);
    //    }


    //}


    public class EFContext<TEntity, TEntityConfig> : Microsoft.EntityFrameworkCore.DbContext
        where TEntity : class
        where TEntityConfig :class, IEntityTypeConfiguration<TEntity>, new()
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

         optionsBuilder.UseMySQL(ConfigContainer.TuanMySqlDB);
        }

        public Microsoft.EntityFrameworkCore.DbSet<TEntity> EntitySet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<TEntity>(new TEntityConfig());
            base.OnModelCreating(modelBuilder);
        }
    }
}
