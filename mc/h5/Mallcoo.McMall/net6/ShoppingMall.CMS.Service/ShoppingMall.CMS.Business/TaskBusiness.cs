using MongoDB.Driver;
using ShoppingMall.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class TaskBusiness
    {
        #region GetInstance

        private static Lazy<TaskBusiness> _instance = new Lazy<TaskBusiness>(() => new TaskBusiness());
        public static TaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        MPMessageTaskRepository mpMessageTaskRep
        {
            get { return RepositoryContainer.Resolve<MPMessageTaskRepository>(); }
        }

        [Obsolete("废弃")]
        public void UpdateHistory()
        {
            mpMessageTaskRep.UpdateMany(x => x.Status == Mc.Mall.Enum.Status.Normal, 
                x => x
                .Set(t => t.Status, Mc.Mall.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t=>t.Msg,"过期任务手动处理"));


        }
    }
}
