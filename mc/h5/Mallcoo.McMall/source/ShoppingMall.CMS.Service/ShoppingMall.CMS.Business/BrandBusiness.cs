using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class BrandBusiness
    {
        #region GetInstance

        private static Lazy<BrandBusiness> _instance = new Lazy<BrandBusiness>(() => new BrandBusiness());
        public static BrandBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        BrandRepository brandRep
        {
            get { return RepositoryContainer.Resolve<BrandRepository>(); }
        }


        private BrandBusiness()
        {

        }

        #region 获取品牌

        public Result<List<Brand>> GetBandList(long productTypeID)
        {
            var result = new Result<List<Brand>>();
            try
            {
                result.Data = brandRep.GetList(x => x.ProductTypeBasicID == productTypeID && x.Status == Status.Normal).ToList();
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion 


    }
}
