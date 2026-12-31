using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 加企微送券活动
    /// </summary>
    public class WeChatActService
    {
        #region GetInstance

        private static Lazy<WeChatActService> _instance = new Lazy<WeChatActService>(() => new WeChatActService());
        public static WeChatActService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private WeChatActService() { }

        #endregion

        /// <summary>
        /// 推送奖励
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel PushAward(long mallId, long uid) {
            if (mallId <= 0 || uid <= 0) {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误");
            }

            return WeChatActBusiness.GetInstance.SavePushAwardTask(mallId, uid);
        } 
        
        /// <summary>
        /// 推送奖励
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel PushAwardForJD(long mallId, long uid) {
            if (mallId <= 0 || uid <= 0) {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误");
            }

            return WeChatActBusiness.GetInstance.SaveJDPushAwardTask(mallId, uid);
        }
    }
}
