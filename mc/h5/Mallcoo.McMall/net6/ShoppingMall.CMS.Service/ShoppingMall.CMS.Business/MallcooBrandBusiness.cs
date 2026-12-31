using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// Mallcoo中的品牌
    /// </summary>
    public class MallcooBrandBusiness
    {
        #region GetInstance

        private static Lazy<MallcooBrandBusiness> _instance = new Lazy<MallcooBrandBusiness>(() => new MallcooBrandBusiness());
        public static MallcooBrandBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ///// <summary>
        ///// Suggest获取品牌列表数据
        ///// </summary>
        ///// <param name="name"></param>
        ///// <returns></returns>
        //public Result GetSuggests(MallcooBrandSearch search)
        //{
        //    var result = new Result<MallcooBrandDomain>() { Data = new MallcooBrandDomain() };
        //    try
        //    {
        //        result.Data.Brands = new MallcooBrandRepository().GetSuggests(search.Key,search.PageSize);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}


        //public Result Get(long id)
        //{
        //    var result = new Result<Brand>() { Data = new Brand() };
        //    try
        //    {
        //        result.Data = new MallcooBrandRepository().Get(id);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}
    }
}
