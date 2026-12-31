using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 首页滚屏与分类
    /// </summary>
    public class FocusPhotosCategory
    {
        public FocusPhotos FocusPhotoEntity { get; set; }

        public List<CustomerCategory> CustomerCategoryList { get; set; }

        public FocusPhotosCategory()
        {
            FocusPhotoEntity = new FocusPhotos();
            CustomerCategoryList = new List<CustomerCategory>();
        }
    }
}
