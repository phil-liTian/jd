using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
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

        private PhotoBusiness()
        { }



        #region repo
        PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        #endregion

        ///// <summary>
        ///// 获取图片数据
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //public Photo GetById(long id)
        //{
        //    return photoRep.Get(x => x.ID == id);
        //}


        ///// <summary>
        ///// 新增或者修改Photo
        ///// </summary>
        ///// <param name="photo"></param>
        //public void AddOrUpdate(Photo photo)
        //{
        //    if (photo.ID == 0)
        //    {
        //        photo.CreateTime = DateTime.Now;
        //        photo.Status = Mc.Mall.Enum.Status.Normal;
        //        photoRep.Insert(photo);
        //    }
        //    else
        //    {
        //        var m = photoRep.Get(x => x.ID == photo.ID);
        //        if (m != null)
        //        {

        //            photoRep.UpdateOne(x => x.ID == photo.ID,
        //                t => t.Set(o => o.Type, photo.Type)
        //                .Set(o => o.Url, photo.Url)
        //                .Set(o => o.RID, photo.RID)
        //                .Set(o => o.Width, photo.Width)
        //                .Set(o => o.Height, photo.Height)
        //                .Set(o => o.IsDefault, photo.IsDefault)
        //                );
        //        }
        //    }
        //}

        ///// <summary>
        ///// 删除
        ///// </summary>
        ///// <param name="id"></param>
        //public void DelById(long id)
        //{
        //    photoRep.UpdateOne(x => x.ID == id,
        //                  t => t.Set(o => o.Status, Mc.Mall.Enum.Status.Deleted));
        //}

        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<Photo> GetListByDefaultAndIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            //防止默认图片有多张，导致报错
            var photoList = photoRep.GetListByDefaultAndIDs(ids, type, statu).OrderByDescending(x => x.Rank).ToList();
            photoList = (from a in photoList
                         group a by a.RID into gp
                         select new Photo
                         {
                             RID = gp.Key,
                             ID = gp.FirstOrDefault().ID,
                             IsDefault = gp.FirstOrDefault().IsDefault,
                             Url = gp.FirstOrDefault().Url,
                             Type = gp.FirstOrDefault().Type,
                             Rank = gp.FirstOrDefault().Rank,
                             Width = gp.FirstOrDefault().Width,
                             Height = gp.FirstOrDefault().Height,
                             Status = gp.FirstOrDefault().Status,
                             CreateTime = gp.FirstOrDefault().CreateTime
                         }).ToList();
            return photoList;
        }

        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<Photo> GetListByIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            return photoRep.GetListByIDs(ids.ToList(), type).OrderByDescending(x => x.Rank).ToList();
        }
    }
}
