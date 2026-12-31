using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.BatchCustom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.BatchCustom
{
    /// <summary>
    /// 批量定制相关
    /// </summary>
    public class BatchCustomBussiness
    {
        #region GetInstance
        private static Lazy<BatchCustomBussiness> _instance = new Lazy<BatchCustomBussiness>(() => new BatchCustomBussiness());

        public static BatchCustomBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private BatchCustomBussiness()
        { }

        #region  仓储
        /// <summary>
        /// 批量定制配置
        /// </summary>
        private BatchCustomConfigRepository BatchCustomConfigRep => RepositoryContainer.Resolve<BatchCustomConfigRepository>();

        #endregion

      /// <summary>
      /// 获取批量定制的配置
      /// </summary>
      /// <param name="mallId"></param>
      /// <returns></returns>
        public BatchCustomConfig GetConfig(long mallId)
        {
            return BatchCustomConfigRep.GetConfig(mallId);

        }
    }
}
