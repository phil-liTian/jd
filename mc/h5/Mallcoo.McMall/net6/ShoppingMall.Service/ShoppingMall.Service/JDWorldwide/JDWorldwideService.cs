using ShoppingMall.ContractModel;
using ShoppingMallService.Business.JDWorldwide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.JDWorldwide
{
    /// <summary>
    /// 京东全球购Service
    /// </summary>
    public class JDWorldwideService
    {
        #region GetInstance
        private static Lazy<JDWorldwideService> lazy = new Lazy<JDWorldwideService>(() => { return new JDWorldwideService(); });
        private JDWorldwideService() { }
        public static JDWorldwideService GetInstance => lazy.Value;
        #endregion

        #region Init

        #endregion


        #region 京东全球购商品库存校验

        /// <summary>
        /// 京东全球购商品库存校验
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> StockVerify(string taskId)
        {
            return await JDWorldwideBusiness.GetInstance.StockVerify(taskId);
        }

        #endregion
    }
}
