using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 第三方接口 秘钥
    /// </summary>
    public class ThirdSecretKeyBusiness
    {
        #region GetInstance

        private static Lazy<ThirdSecretKeyBusiness> _instance = new Lazy<ThirdSecretKeyBusiness>(() => new ThirdSecretKeyBusiness());
        public static ThirdSecretKeyBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        ThirdSecretKeyRepository thirdSecretKeyRep=> RepositoryContainer.Resolve<ThirdSecretKeyRepository>();


        /// <summary>
        /// 获取秘钥
        /// </summary>
        /// <param name="apiType"></param>
        /// <returns></returns>
        public Result<ThirdSecretKey> Get(ThirdApiType apiType) {
            Result<ThirdSecretKey> result = new Result<ThirdSecretKey>();
            result.Data= thirdSecretKeyRep.GetKey(apiType);
            return result;
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public Result Save(ThirdSecretKey m) {
            Result result = new Result();
            if (m.ApiType==0||string.IsNullOrWhiteSpace(m.Pub_Key) || string.IsNullOrWhiteSpace(m.Pri_Key)) {
                result.SetError("参数错误");
                return result;
            }
            thirdSecretKeyRep.SaveKey(m);
            return result;
        }
    }
}
