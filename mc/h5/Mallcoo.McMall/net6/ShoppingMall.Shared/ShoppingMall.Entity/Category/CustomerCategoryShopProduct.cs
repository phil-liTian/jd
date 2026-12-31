using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class CustomerCategoryShopProduct : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }


        public long CustomerCategoryID { get; set; }
        
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long ShopID { get; set; }

        public long ProductID { get; set; }

        public int Rank { get; set; }

        public CustomerCategoryShopProduct()
        {
            
        }
    }
}
