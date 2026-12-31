using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.DFXTD
{
    [BsonIgnoreExtraElements]
    public class DFXTDShop : LBaseMPEntity
    {
        public string ShopID { get; set; }
        public string ShopName { get; set; }
        public string CategoryID { get; set; }
        public string CategoryTitle { get; set; }
        public string ImagePath { get; set; }
        public int Rank { get; set; }
    }

}
