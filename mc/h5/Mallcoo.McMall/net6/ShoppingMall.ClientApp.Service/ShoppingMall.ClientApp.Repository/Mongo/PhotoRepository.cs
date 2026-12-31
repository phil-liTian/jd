using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Enum;
using Mc.Mall.Enum;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 照片仓储
    /// </summary>
    public class PhotoRepository : ShoppingMallBaseRepository_Mongo<Photo, long>
    {
        /// <summary>
        /// 根据关联ID获取图片列表
        /// </summary>
        /// <param name="rid">关联ID</param>
        /// <param name="photoType">图片类别</param>
        /// <returns></returns>
        public IEnumerable<Photo> GetList(long rid, ShoppingMall.Enum.PhotoType photoType)
        {
            return base.GetList(x => x.RID == rid && x.Status == Status.Normal && x.Type == photoType && !string.IsNullOrEmpty(x.Url));
        }

        /// <summary>
        /// 根据关联ID获取封面图片
        /// </summary>
        /// <param name="rid">关联Id</param>
        /// <param name="photoType">图片类型</param>
        /// <returns></returns>
        public Photo GetDefault(long rid, ShoppingMall.Enum.PhotoType photoType)
        {
            return base.Get(x => x.RID == rid && x.IsDefault == true && x.Type == photoType && !string.IsNullOrEmpty(x.Url));
        }

        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetListByDefaultAndIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type,Status statu = Status.Normal) 
        {
            return base.GetList(x => ids.Contains(x.RID) && x.IsDefault == true && x.Type == type && x.Status == statu && !string.IsNullOrEmpty(x.Url));
        }

        /// <summary>
        /// 根据关联id获取其对应的所有图片集合
        /// </summary>
        /// <param name="ids">关联id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">图片状态</param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetListByIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            return base.GetList(x => ids.Contains(x.RID) && x.Type == type && x.Status == statu && !string.IsNullOrEmpty(x.Url));
        }

        /// <summary>
        /// 根据Id获取图片集合
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="type"></param>
        /// <param name="statu"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetListById(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal) {
            return base.GetList(x => ids.Contains(x.ID) && x.Type == type && x.Status == statu && !string.IsNullOrEmpty(x.Url));
        }

    }
}
