using Mc.Mall.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 图片
    /// </summary>
    public class PhotoBusiness
    {
        #region GetInstance
        private static Lazy<PhotoBusiness> _instance = new Lazy<PhotoBusiness>(() => new PhotoBusiness());

        public static PhotoBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private PhotoBusiness() { }

        PhotoRepository PhotoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 根据关联ID获取图片列表
        /// </summary>
        /// <param name="rid">关联ID</param>
        /// <param name="photoType">图片类别</param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetPhotoList(long rid,ShoppingMall.Enum.PhotoType photoType)
        {
            List<ShoppingMall.Entity.Photo> list = null;
            list = PhotoRep.GetList(rid, photoType).OrderBy(o => o.Rank).ToList();
            if (list != null)
            {
                foreach (var item in list)
                {
                    item.Url = ImageUtility.GetPhotoUrl(item.Url);
                }
            }
            return list;
            //return PhotoRep.GetList(rid).ToList();
        }

        /// <summary>
        /// 根据关联ID获取封面图片
        /// </summary>
        /// <param name="rid">关联Id</param>
        /// <param name="photoType">图片类型</param>
        /// <returns></returns>
        public Photo GetPhotoDefault(long rid, ShoppingMall.Enum.PhotoType photoType)
        {
            Photo p = null;
            p = PhotoRep.GetDefault(rid,photoType);
            if (p != null)
            {
                p.Url = ImageUtility.GetPhotoUrl(p.Url);
            }
            return p;
        }
        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetListByDefaultAndIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            //防止默认图片有多张，导致报错
            var photoList = PhotoRep.GetListByDefaultAndIDs(ids, type, statu).OrderByDescending(x => x.Rank).ToList();
            photoList = (from a in photoList
                         group a by a.RID into gp
                         select new Photo
                         {
                             RID = gp.Key,
                             ID=gp.FirstOrDefault().ID,
                             IsDefault=gp.FirstOrDefault().IsDefault,
                             Url=gp.FirstOrDefault().Url,
                             Type=gp.FirstOrDefault().Type,
                             Rank=gp.FirstOrDefault().Rank,
                             Width=gp.FirstOrDefault().Width,
                             Height=gp.FirstOrDefault().Height,
                             Status=gp.FirstOrDefault().Status,
                             CreateTime= gp.FirstOrDefault().CreateTime
                         }).ToList();
            return photoList;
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
            return PhotoRep.GetListByIDs(ids, type, statu).OrderByDescending(o => o.Rank).ToList();
        }

        /// <summary>
        /// 根据Id获取图片集合
        /// </summary>
        /// <param name="ids">关联id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">图片状态</param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetListById(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            return PhotoRep.GetListById(ids, type, statu).OrderByDescending(o => o.Rank).ToList();
        }
        /// <summary>
        /// 批量新增多张图片
        /// </summary>
        /// <param name="photos"></param>
        public void InsertPhotos(List<ShoppingMall.Entity.Photo> photos) {

            PhotoRep.InsertBatch(photos);
        }

        /// <summary>
        /// 获取所有图片
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Photo> GetPhotos(long id, ShoppingMall.Enum.PhotoType type, Status status = Status.Normal) {
            return PhotoRep.GetList(x=>x.RID== id && x.Type == type && x.Status == status && !string.IsNullOrEmpty(x.Url)).OrderByDescending(o => o.IsDefault).ThenByDescending(x=>x.Rank).ToList();
        }

        /// <summary>
        /// 根据关联ID获取封面图片 不返回全链接
        /// </summary>
        /// <param name="rid">关联Id</param>
        /// <param name="photoType">图片类型</param>
        /// <returns></returns>
        public Photo GetDefaultPhoto(long rid, ShoppingMall.Enum.PhotoType photoType)
        {
            return PhotoRep.GetDefault(rid, photoType);
        }
    }
}
