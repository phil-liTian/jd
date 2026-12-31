using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制3d相关图片
    /// </summary>
    public class CustomPhotoRepository : ShoppingMallCustomBaseRep_Mongo<CustomPhoto, long>
    {
        /// <summary>
        /// 获取定制寄语相关图片信息集合
        /// </summary>
        /// <param name="cOrderDetailID"></param>
        /// <returns></returns>
        public List<CustomPhoto> GetListByOrderDetailAndWish(long cOrderDetailID)
        {
            var filter = Filter.Where(x => x.RID == cOrderDetailID && (x.Type == CustomPhotoType.Order_WishContent || x.Type == CustomPhotoType.Order_WishTitle));
            return GetList(filter);
        }

        /// <summary>
        /// 获取定制寄语相关图片信息集合
        /// </summary>
        /// <param name="cOrderDetailID"></param>
        /// <returns></returns>
        public List<CustomPhoto> GetListByDeliveryDetailAndWish(long deliveryID)
        {
            var filter = Filter.Where(x => x.RID == deliveryID && (x.Type == CustomPhotoType.Delivery_WishContent || x.Type == CustomPhotoType.Delivery_WishTitle));
            return GetList(filter);
        }

        /// <summary>
        /// 更新指定数据图片
        /// </summary>
        /// <param name="id"></param>
        /// <param name="url"></param>
        public void UpdateByID(long id, string url)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Url, url);

            UpdateOne(filter, update);
        }
    }
}
