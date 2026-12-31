using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using MongoDB.Repository;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo.JDWorldwide;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;

namespace ShoppingMallService.Business.JDWorldwide
{
    /// <summary>
    /// 京东全球购Business
    /// </summary>
    public class JDWorldwideBusiness
    {
        #region GetInstance
        private static Lazy<JDWorldwideBusiness> lazy = new Lazy<JDWorldwideBusiness>(() => { return new JDWorldwideBusiness(); });
        private JDWorldwideBusiness() { }
        public static JDWorldwideBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 京东全球购库存校验任务
        /// </summary>
        private JDWorldwideStockVerifyTaskRepository JDWorldwideStockVerifyTaskRep => RepositoryContainer.Resolve<JDWorldwideStockVerifyTaskRepository>();
        #endregion


        /// <summary>
        /// 京东全球购商品库存校验
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> StockVerify(string taskId)
        {
            ResponseModel result = new ResponseModel();

            var task = JDWorldwideStockVerifyTaskRep.Get(taskId);
            if (task == null)
            {
                return result;
            }

            return await JDCPTBusiness.GetInstance.HandleStockVerify(task.SpecID, task.SpecCode, ProductSource3TP.JDWorldwide);
        }
    }
}
