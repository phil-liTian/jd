using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB.DouDian;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.DouDian
{
    /// <summary>
    /// 抖店配置Business
    /// </summary>
    public class DouDianConfigBusiness
    {
        #region GetInstance
        private static Lazy<DouDianConfigBusiness> _instance = new Lazy<DouDianConfigBusiness>(() => new DouDianConfigBusiness());
        public static DouDianConfigBusiness GetInstance => _instance.Value;
        private DouDianConfigBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 抖音的抖店配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();
        #endregion

        /// <summary>
        /// 保存抖店配置数据
        /// </summary>
        /// <param name="douDianConfig"></param>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public Result Save(DouDianConfig douDianConfig, CMSUserSModel cmsUser)
        {
            if (douDianConfig == null || douDianConfig.MallID <= 0 || douDianConfig.DouDianShopID <= 0)
            {
                return new Result(CodeEnum.ParamError, "入参错误");
            }

            DouDianConfig config = douDianConfigRep.GetByDouDianShop(douDianConfig.MallID, douDianConfig.DouDianShopID);
            if (config != null)
            {
                return new Result(CodeEnum.ParamError, "相关配置已经存在");
            }

            douDianConfig.CreatorID = douDianConfig.UpdatorID = cmsUser.CreatorID;
            douDianConfig.Creator = douDianConfig.Updator = cmsUser.Creator;
            douDianConfig.CreateTime = douDianConfig.UpdateTime = DateTime.Now;
            douDianConfigRep.Add(douDianConfig);

            return new Result() { Message = "保存成功" };
        }
    }
}
