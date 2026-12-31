using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    public class PhotoService
    {
        ///// <summary>
        ///// 根据关联ID
        ///// </summary>
        ///// <param name="rid"></param>
        ///// <returns></returns>
        //public PhotoResponse GetList(long rid)
        //{
        //    List<ShoppingMall.Entity.Photo> list = PhotoBusiness.GetInstance.GetPhotoList(rid);

        //    PhotoResponse data = new PhotoResponse();
        //    data.PhotoList = list.Select(x => ModelConverter.ConvertObject<Photo, PhotoSModel>(x)).ToList();
        //    return data;
        //}
    }
}
