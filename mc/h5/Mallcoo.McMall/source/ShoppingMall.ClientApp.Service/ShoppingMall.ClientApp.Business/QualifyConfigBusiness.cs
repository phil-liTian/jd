using MongoDB.Driver;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class QualifyConfigBusiness
    {
        #region GetInstance

        private static Lazy<QualifyConfigBusiness> _instance = new Lazy<QualifyConfigBusiness>(() => new QualifyConfigBusiness());
        public static QualifyConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private QualifyConfigBusiness() { }
        #endregion

        #region 仓储
        QualifyConfigRepository qualifyConfigRep => RepositoryContainer.Resolve<QualifyConfigRepository>();
        #endregion

        /// <summary>
        /// 获取资质信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public QualifyConfig GetInfo(long mallId, long shopId,QualifyType qualifyType)
        {
            return qualifyConfigRep.Get(filter:QualifyConfigRepository.Filter.Where(x => x.MallId == mallId && x.ShopId == shopId && x.Type == qualifyType && x.Status == Mallcoo.Lib.Enum.Status.Normal),
                projection: QualifyConfigRepository.Projection.Include(x=>x.IsOpen).Include(x=>x.Desc));
        }
    }
}
