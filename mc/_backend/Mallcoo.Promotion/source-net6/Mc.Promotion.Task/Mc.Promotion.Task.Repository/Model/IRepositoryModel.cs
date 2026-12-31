using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    public interface IRepositoryModel
    {
        string ConnString { get; set; }
        string DbName { get; set; }
        string CollectionName { get; set; }
        WriteConcern WriteConcern { get; set; }
        ReadPreference ReadPreference { get; set; }
        MongoSequence Sequence { get; set; }
    }
}
