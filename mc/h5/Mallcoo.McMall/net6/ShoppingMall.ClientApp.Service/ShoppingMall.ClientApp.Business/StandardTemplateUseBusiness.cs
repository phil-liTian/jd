using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class StandardTemplateUseBusiness
    {

        #region GetInstance
        private static Lazy<StandardTemplateUseBusiness> _instance = new Lazy<StandardTemplateUseBusiness>(() => new StandardTemplateUseBusiness());

        public static StandardTemplateUseBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private StandardTemplateUseBusiness() { }
        StandardTemplateUseRepository stuRep
        {
            get { return RepositoryContainer.Resolve<StandardTemplateUseRepository>(); }
        }

        /// <summary>
        /// 获取商场或商户下面的所有配置的可用模板
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public List<StandardTemplateUse> GetTemplateUseList(long mallId, long? sid = 0)
        {
            return stuRep.GetTemplateUseList(mallId, sid);
        }
    }
}
