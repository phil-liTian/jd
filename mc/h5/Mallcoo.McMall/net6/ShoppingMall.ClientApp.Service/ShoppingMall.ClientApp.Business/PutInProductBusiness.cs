using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class PutInProductBusiness
    {
        #region GetInstance
        private static Lazy<PutInProductBusiness> _instance = new Lazy<PutInProductBusiness>(() => new PutInProductBusiness());

        public static PutInProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private PutInProductBusiness()
        { }
        #endregion
        /// <summary>
        /// 获取投放列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="thirdId"></param>
        /// <param name="putType"></param>
        /// <returns></returns>
        public IEnumerable<PutInProduct> GetPutInProducts(long mallId, List<long> putInIds, PutTypeEnum putType) {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.putInProductRep.GetPutInProducts(mallId, putInIds, putType).ToList();
            }
        }

    }
}
