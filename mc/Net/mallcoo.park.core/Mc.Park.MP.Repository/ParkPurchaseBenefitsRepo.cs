using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.BaseRepository.Mongo;
using MongoDB.Driver;
using Mc.Park.BaseRepository;

using Mc.Park.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace Mc.Park.MP.Repository
{
    public class ParkPurchaseBenefitsRepo : ParkBaseRepository_Mongo<Mc.Park.Entity.ParkPurchaseBenefits, long>
    {
    }
}
