using Mc.ClientUser.BaseRepository.Mongo;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ProductPackageRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.ProductPackage, long>
    {

    }
}
