using ShoppingMall.Entity;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralService
{
    /// <summary>
    /// 抖音小程序
    /// </summary>
    public class TiktokAppletGeneralService
    {
        #region GetInstance
        private static Lazy<TiktokAppletGeneralService> lazy = new Lazy<TiktokAppletGeneralService>(() => { return new TiktokAppletGeneralService(); });
        private TiktokAppletGeneralService() { }
        public static TiktokAppletGeneralService GetInstance => lazy.Value;
        #endregion

        #region 仓储
        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();
        #endregion


        /// <summary>
        /// 获取接口凭证
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public TiktokAppletConfig GetClientToken(long mallId)
        {
            return tiktokAppletConfigRep.Get(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<TiktokAppletConfig> GetList(int limit)
        {
            return tiktokAppletConfigRep.GetList(limit);
        }
    }
}
