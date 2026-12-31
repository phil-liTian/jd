using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class TemplateBusiness
    {
        #region GetInstance
        private static Lazy<TemplateBusiness> _instance = new Lazy<TemplateBusiness>(() => new TemplateBusiness());

        public static TemplateBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private TemplateBusiness()
        { }

        TemplateRepository FocusPhotosRep
        {
            get { return RepositoryContainer.Resolve<TemplateRepository>(); }
        }

        /// <summary>
        /// 获取当前商场下的所有滚屏图片（正常的、没有下线时间或下线时间大于等于当前时间的）
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="sid">ShopID</param>
        /// <param name="fpType">商户层的滚屏区分</param>
        /// <returns></returns>
        public FocusPhotos Get(long mid, long? sid = 0, Enum.FocusPhotosType fpType = Enum.FocusPhotosType.Index)
        {
            FocusPhotos fp = null;
            if (sid.HasValue && sid.Value > 0)
            {
                //商户层的滚屏
                fp = FocusPhotosRep.Get(x => x.MallID == mid && x.ShopID == sid.Value && x.FocusPhotosType == fpType && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            }
            else
            {
                var filter = TemplateRepository.Filter.Where(x => x.MallID == mid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (fpType == Enum.FocusPhotosType.Index || fpType == Enum.FocusPhotosType.None)
                {
                    filter &= TemplateRepository.Filter.Where(x => x.FocusPhotosType == Enum.FocusPhotosType.None || x.FocusPhotosType == Enum.FocusPhotosType.Index);
                }
                else { 
                    filter &= TemplateRepository.Filter.Where(x => x.FocusPhotosType == fpType);
                }
                //商场层的滚屏(兼容老数据)
                fp = FocusPhotosRep.Get(filter);
                var fpList = FocusPhotosRep.GetList(filter);
                if (fpList != null && fpList.Count > 0)
                {
                    fp = fpList.FirstOrDefault(x => x.FocusPhotosType == fpType || x.FocusPhotosType == Enum.FocusPhotosType.None);
                }
            }
            if (fp != null && fp.PhotoInfoList != null)
            {
                fp.PhotoInfoList = fp.PhotoInfoList.Where(x => x.OfflineTime == null || (x.OfflineTime != null && x.OfflineTime >= DateTime.Now)).ToList();
            }
            return fp;
        }
    }
}
