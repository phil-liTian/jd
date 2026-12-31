using Mc.Mall.Service.ContractModel;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    public class ProductLabelActivityService
    {

        /// <summary>
        /// 获取当前商品标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<GetProductLabelModel> GetProductLabel(GetProductLabelRequest request)
        {
            var result = new List<GetProductLabelModel>();
            if (request.ProductIds == null || request.ProductIds.Count == 0) {
                return result;
            }
            request.ProductIds = request.ProductIds.Distinct().ToList();
            var activities = ProductLabelActivityBusiness.GetInstance.GetCurrentActivties(request.MallId, request.ProductIds);
            if (activities.Count == 0) {
                return result;
            }
            var photoIds = activities.Select(x => x.LabelPhotoId).ToList();
            var photos = PhotoBusiness.GetInstance.GetListById(photoIds, Enum.PhotoType.ProductLabel);
            foreach (var item in request.ProductIds)
            {
                var activity = activities.FirstOrDefault(x => x.ItemIds.Contains(item));
                if (activity == null) {
                    continue;
                }
                var photo = photos.FirstOrDefault(x => x.ID == activity.LabelPhotoId);
                if (photo != null) {
                    //var url= ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling); 
                    result.Add(new GetProductLabelModel
                    {
                        ProductId = item,
                        LabelUrl = photo.Url
                    }); 
                }
            }
            return result;

        }

    }
}
