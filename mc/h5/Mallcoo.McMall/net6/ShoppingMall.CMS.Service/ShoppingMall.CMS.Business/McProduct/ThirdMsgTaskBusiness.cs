using MongoDB.Driver;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.McProduct;
using ShoppingMall.Entity;
using ShoppingMall.Entity.McProduct;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.McProduct
{
    /// <summary>
    /// 第三方消息
    /// </summary>
    public class ThirdMsgTaskBusiness
    {
        #region GetInstance

        private static Lazy<ThirdMsgTaskBusiness> _instance = new Lazy<ThirdMsgTaskBusiness>(() => new ThirdMsgTaskBusiness());
        public static ThirdMsgTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        private ThirdMsgTaskRepository thirdMsgTaskRepo => RepositoryContainer.Resolve<ThirdMsgTaskRepository>();

        private ThirdSecretKeyRepository thirdSecretKeyRepo=>RepositoryContainer.Resolve<ThirdSecretKeyRepository>();

        #endregion


        public List<third_msg_task> GetList(DateTime lastTime,int limit=10)
        {
            return thirdMsgTaskRepo.GetList(lastTime, limit);
        }

        public void Instert(third_msg_task task)
        {
            thirdMsgTaskRepo.Insert(task);
        }

        public ThirdSecretKey GetKey() {
            return thirdSecretKeyRepo.GetKey(Enum.ThirdApiType.JDVOP);
        }

        public void Save(ThirdSecretKey model) {
            var info= thirdSecretKeyRepo.GetKey(Enum.ThirdApiType.JDVOP);
            thirdSecretKeyRepo.UpdateOne(x => x.ID == info.ID, x => x
            .Set(t => t.Access_Token, model.Access_Token)
            .Set(t => t.Refresh_Token, model.Refresh_Token)
            .Set(t => t.Expire_Time, model.Expire_Time)
            .Set(t=>t.UpdateTime,DateTime.Now));
        }
    }
}
