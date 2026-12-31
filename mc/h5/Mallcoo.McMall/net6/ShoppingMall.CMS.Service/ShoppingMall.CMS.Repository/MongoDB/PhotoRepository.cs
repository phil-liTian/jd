using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 照片仓储
    /// </summary>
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
        public List<Photo> GetPhotoList(List<long> ridList, bool isDefault = true, ShoppingMall.Enum.PhotoType? pt = null)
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

        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<Photo> GetListByDefaultAndIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            return base.GetList(x => ids.Contains(x.RID) && x.IsDefault == true && x.Type == type && x.Status == statu && !string.IsNullOrEmpty(x.Url));
        }


        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<Photo> GetListByIDs(List<long> ids, ShoppingMall.Enum.PhotoType type)
        {
            return base.GetList(x => ids.Contains(x.RID)  && x.Type == type && x.Status == Status.Normal && !string.IsNullOrEmpty(x.Url));
        }

        #endregion


        #region  修改

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void UpdateEntity(Photo entity)
        {
            base.UpdateOne((x => x.ID == entity.ID),
                u => u.Set(x => x.Height, entity.Height)
                    .Set(x => x.IsDefault, entity.IsDefault)
                    .Set(x => x.Rank, entity.Rank)
                    .Set(x => x.RID, entity.RID)
                    .Set(x => x.Status, entity.Status)
                    .Set(x => x.Type, entity.Type)
                    .Set(x => x.Url, entity.Url)
                    .Set(x => x.Width, entity.Width)
                );
        }
        #endregion

    }
}
