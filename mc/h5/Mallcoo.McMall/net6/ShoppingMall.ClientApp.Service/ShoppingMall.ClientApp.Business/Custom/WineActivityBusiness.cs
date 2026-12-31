using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.ServiceModel;


namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 酒局活动
    /// </summary>
    public class WineActivityBusiness
    {
        #region GetInstance
        private static Lazy<WineActivityBusiness> _instance = new Lazy<WineActivityBusiness>(() => new WineActivityBusiness());

        public static WineActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        WineActivityRepository wineActivityRep => RepositoryContainer.Resolve<WineActivityRepository>();
        WineActParticipantRepository wineActParticipantRep => RepositoryContainer.Resolve<WineActParticipantRepository>();
        #endregion

      
    }
}
