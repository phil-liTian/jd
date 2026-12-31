using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.BaseRepository.Model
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
