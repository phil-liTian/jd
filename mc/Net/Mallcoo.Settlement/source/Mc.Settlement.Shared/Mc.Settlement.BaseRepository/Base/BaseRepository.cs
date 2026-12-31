using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Model;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Repository.Base
{
    public class BaseRepository<TEntity,TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
       // private IRepositoryModel _rModel

        public BaseRepository(IRepositoryModel rModel) : base(rModel.ConnString, rModel.DbName, rModel.CollectionName, rModel.WriteConcern,
            rModel.ReadPreference, rModel.Sequence)
        {
           // _rModel = rModel;
        }
    }
}
