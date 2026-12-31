
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    public class PhotoRepository : ShoppingMallBaseRepository_Mongo<Photo, long>
    {
        public List<Photo> GetPhotos(List<long>rids, PhotoType photoType) {
            var filter = Filter.Where(x => rids.Contains(x.RID) && x.Type == photoType && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.RID).Include(x => x.Url);
            return this.GetList(filter: filter, projection: project);
        }
    }
}
