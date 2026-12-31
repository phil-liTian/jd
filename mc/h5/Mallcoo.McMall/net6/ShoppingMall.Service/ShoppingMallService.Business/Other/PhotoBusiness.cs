using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Other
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

        #region repo
        PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        #endregion

        /// <summary>
        /// 根据关联id集合获取对应的封面图片集合
        /// </summary>
        /// <param name="ids">关联Id集合</param>
        /// <param name="type">图片类型</param>
        /// <param name="statu">状态</param>
        /// <returns></returns>
        public List<Photo> GetListByDefaultAndIDs(IEnumerable<long> ids, ShoppingMall.Enum.PhotoType type, Status statu = Status.Normal)
        {
            return photoRep.GetList(x => ids.Contains(x.RID) && x.IsDefault == true && x.Type == type && x.Status == statu && !string.IsNullOrEmpty(x.Url));
        }
    }
}
