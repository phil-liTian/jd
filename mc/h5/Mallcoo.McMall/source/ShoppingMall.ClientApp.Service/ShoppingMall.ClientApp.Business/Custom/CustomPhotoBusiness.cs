using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 定制3d相关图片
    /// </summary>
    public class CustomPhotoBusiness
    {
        #region GetInstance
        private static Lazy<CustomPhotoBusiness> _instance = new Lazy<CustomPhotoBusiness>(() => new CustomPhotoBusiness());

        public static CustomPhotoBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 商品定制活动 -  仓储
        /// </summary>
        CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();
        #endregion


        /// <summary>
        /// 保存图片 批量
        /// </summary>
        /// <param name="photos"></param>
        public void InsertBatch(List<CustomPhoto> photos)
        {
            if (photos == null || photos.Count == 0) { return; }
            customPhotoRep.InsertBatch(photos);
        }

        /// <summary>
        /// 保存图片
        /// </summary>
        /// <param name="photos"></param>
        public void Insert(CustomPhoto photo)
        {
            if (photo == null) { return; }
            customPhotoRep.Insert(photo);
        }

        /// <summary>
        /// 获取图片集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rid"></param>
        /// <returns></returns>
        public List<CustomPhoto> GetPhotos(long mallID,long rid,List<CustomPhotoType> photoTypes){
            return customPhotoRep.GetList(x => x.MallID == mallID && x.RID == rid  && photoTypes.Contains(x.Type) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 根据rid集合获取图片
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rids"></param>
        /// <param name="photoTypes"></param>
        /// <returns></returns>
        public List<CustomPhoto> GetPhotos(long mallID, List<long> rids, List<CustomPhotoType> photoTypes)
        {
            return customPhotoRep.GetList(x => x.MallID == mallID && rids.Contains(x.RID) && photoTypes.Contains(x.Type) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }


        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="url"></param>
        /// <param name="type"></param>
        public void UpdatePhoto(long rid,string url , CustomPhotoType type) {
            customPhotoRep.UpdateOne(x => x.RID == rid && x.Type == type, x => x.Set(t => t.Url, url));
        }
    }
}
