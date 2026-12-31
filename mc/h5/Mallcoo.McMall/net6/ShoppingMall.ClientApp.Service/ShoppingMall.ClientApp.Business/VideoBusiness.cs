using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class VideoBusiness
    {
        #region GetInstance
        private static Lazy<VideoBusiness> _instance = new Lazy<VideoBusiness>(() => new VideoBusiness());

        public static VideoBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        VideoRepository VideooRep
        {
            get { return RepositoryContainer.Resolve<VideoRepository>(); }
        }
        public Video GetVideoByRefId(long refId,VideoType videoType) {
            return VideooRep.Get(o => o.RID == refId && o.Type == videoType&&o.Status==Mc.Mall.Enum.Status.Normal);
        }

    }
}
