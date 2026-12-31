using MongoDB.Driver;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom.YOD
{
    /// <summary>
    /// 分销单生成任务
    /// </summary>
    public class DrpOrderCreateTaskBusiness
    {
        #region GetInstance
        private static Lazy<DrpOrderCreateTaskBusiness> _instance = new Lazy<DrpOrderCreateTaskBusiness>(() => new DrpOrderCreateTaskBusiness());

        public static DrpOrderCreateTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();
        #endregion

    }
}
