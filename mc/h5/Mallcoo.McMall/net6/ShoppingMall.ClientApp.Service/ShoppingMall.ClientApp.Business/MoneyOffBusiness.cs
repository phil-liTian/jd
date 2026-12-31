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
    public class MoneyOffBusiness
    {
        #region GetInstance

        private static Lazy<MoneyOffBusiness> _instance = new Lazy<MoneyOffBusiness>(() => new MoneyOffBusiness());
        public static MoneyOffBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        MoneyOffRepository moneyOffRep=> RepositoryContainer.Resolve<MoneyOffRepository>();

        #endregion

        /// <summary>
        /// 获取当前可用的 满减活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<MoneyOff> GetCurrent(long mallId) {
            var CurrentTime = DateTime.Now.ToUniversalTime();
            return moneyOffRep.GetList(o => o.MallID == mallId && o.IsOnline && o.Status == Mc.Mall.Enum.Status.Normal && o.BeginTime <= CurrentTime && o.EndTime >= CurrentTime);
        }
      
    }
}
