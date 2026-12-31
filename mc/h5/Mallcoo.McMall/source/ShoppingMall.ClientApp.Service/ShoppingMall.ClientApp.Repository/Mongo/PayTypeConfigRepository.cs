using Mall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Repository.Mongo;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 支付类型配置
    /// </summary>
    public class PayTypeConfigRepository
    {
        private _PayTypeConfigRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public PayTypeConfigRepository()
        {
            _repository = new _PayTypeConfigRepository();
        }

        /// <summary>
        /// 获取该商场的支付类型
        /// </summary>
        /// <param name="mallID">商场Id</param>
        /// <returns></returns>
        public List<PayTypeConfig> GetByMallID(long mallID){
            return _repository.GetList(x => x.MallID == mallID && x.ConfigType == PayConfigType.Mall);
        }

        private class _PayTypeConfigRepository : MallBaseRepository_Mongo<PayTypeConfig, string>
        { 
        }
    }
}
