using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository.MsgPool;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 消息池
    /// </summary>
    public class MessagePoolBusiness
    {

        #region GetInstance

        private static Lazy<MessagePoolBusiness> _instance = new Lazy<MessagePoolBusiness>(() => new MessagePoolBusiness());
        public static MessagePoolBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private MsgSubConfigRepository MsgSubConfigRep => RepositoryContainer.Resolve<MsgSubConfigRepository>();


        /// <summary>
        /// 添加商场消息订阅配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productSource"></param>

        public string SetMallMsgSubcribe(long mallId, ProductSource3TP productSource) {
            if (productSource == 0) {
                return "fail";
            }
           var config= MsgSubConfigRep.Get(x => x.MallID == mallId && x.ProductSource == productSource);
            if (config != null) {
                return "ok";
            }
            config = new Entity.MsgPool.MsgSubConfig();
            config.MallID = mallId;
            config.ProductSource = productSource;

            MsgSubConfigRep.Insert(config);
            return "ok";
        }
    }
}
