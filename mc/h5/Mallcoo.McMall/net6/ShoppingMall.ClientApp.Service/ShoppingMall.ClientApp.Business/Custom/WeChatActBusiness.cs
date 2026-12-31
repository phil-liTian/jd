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
    /// 加企微送券活动
    /// </summary>
    public class WeChatActBusiness
    {
        #region GetInstance

        private static Lazy<WeChatActBusiness> _instance = new Lazy<WeChatActBusiness>(() => new WeChatActBusiness());
        public static WeChatActBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private WeChatActBusiness() { }

        #endregion

        #region 仓储

        private WeChatActRuleRepository weChatActRuleRep => RepositoryContainer.Resolve<WeChatActRuleRepository>();

        private WCActAddedInformTaskRepository wcActAddedInformTaskRep => RepositoryContainer.Resolve<WCActAddedInformTaskRepository>();
        private JDActRuleRepository jDActRuleRep => RepositoryContainer.Resolve<JDActRuleRepository>();

        private JDActAddedInformTaskRepository jDActAddedInformTaskRep=> RepositoryContainer.Resolve<JDActAddedInformTaskRepository>();
        #endregion

        /// <summary>
        ///  添加推送奖励任务 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel SavePushAwardTask(long mallId, long uid)
        {
            //var entity = weChatActRuleRep.GetByUId(mallId, uid);
            //if (entity == null)
            //{
            //    return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您暂不符合活动要求，感谢您的支持");
            //}
            if (wcActAddedInformTaskRep.IsExist(mallId, uid))
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您已参与过活动，感谢您的支持");
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, mallId)??new Mall.Entity.User();
            wcActAddedInformTaskRep.Add(mallId, uid, user.NickName, user.Mobile);
            return ResponseModel.Success("恭喜您获得酒鬼私定福利券，下单时可抵扣使用");
        }

        /// <summary>
        ///  添加推送奖励任务 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel SaveJDPushAwardTask(long mallId, long uid)
        {
            var user= UserBusiness.GetInstance.GetByUID(uid,mallId);
            if (user == null) {
                return ResponseModel.Error(Code.CodeEnum.Error, "获取用户信息失败");
            }
            var entity = jDActRuleRep.GetByUId(mallId, user.Mobile);
            if (entity == null)
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您暂不符合活动要求，感谢您的支持");
            }
            if (jDActAddedInformTaskRep.IsExist(mallId, uid))
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，您已参与过活动，感谢您的支持");
            }
            jDActAddedInformTaskRep.Add(mallId, uid, user.NickName, user.Mobile);
            return ResponseModel.Success("恭喜您获得酒鬼私定酒品鉴装和88元优惠券，可至券包查看和使用");
        }
    }
}
