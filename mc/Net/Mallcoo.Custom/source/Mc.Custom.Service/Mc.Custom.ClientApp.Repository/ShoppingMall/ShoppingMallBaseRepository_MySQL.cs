using Mc.Custom.MySQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.ShoppingMall
{
    public class ShoppingMallBaseRepository_MySQL<TEntity, TKey> : BaseRepository_MySQL<TEntity, TKey>
        where TEntity : class, new()
    {
        //private readonly string  System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ShoppingMall"].ConnectionString
        public ShoppingMallBaseRepository_MySQL(string collectionName = null) : base(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ShoppingMall"].ConnectionString, collectionName)
        {

        }
    }
}
