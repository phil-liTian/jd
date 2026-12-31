using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class PhotoRepository : ShoppingMallBaseRepository_Mongo<Photo, long>
    {
        #region 查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="ridList"></param>
        /// <param name="isDefault"></param>
        /// <param name="pt"></param>
        /// <returns></returns>
        public List<Photo> GetPhotoList(List<long> ridList, bool isDefault = true, PhotoType? pt = null)
        {
            var filterList = new List<FilterDefinition<Photo>>();
            filterList.Add(PhotoRepository.Filter.Where(x => x.IsDefault == isDefault && x.Status == Status.Normal));
            if (ridList != null && ridList.Count > 0)
            {
                filterList.Add(PhotoRepository.Filter.Where(r => ridList.Contains(r.RID)));
            }
            if (pt.HasValue)
            {
                filterList.Add(PhotoRepository.Filter.Where(x => x.Type == pt.Value));
            }
            var filter = PhotoRepository.Filter.And(filterList);
            return this.GetPageList(filter, 1, 999);
        }

        #endregion
    }
}
