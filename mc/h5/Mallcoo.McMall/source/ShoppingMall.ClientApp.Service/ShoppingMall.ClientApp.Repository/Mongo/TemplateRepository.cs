using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 首页滚屏
    /// </summary>
    public class TemplateRepository : ShoppingMallBaseRepository_Mongo<FocusPhotos, long>
    {
        //public IEnumerable<FocusPhotos> GetList(long mid)
        //{
        //    return base.GetList(x => x.MallID == mid);
        //}
    }
}
