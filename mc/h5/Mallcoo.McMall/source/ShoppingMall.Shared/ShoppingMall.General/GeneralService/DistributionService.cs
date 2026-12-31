using Mallcoo.Lib.Enum;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository.Distribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralService
{
    /// <summary>
    /// 分销service
    /// </summary>
    public class DistributionService
    {
        #region GetInstance
        private static Lazy<DistributionService> lazy = new Lazy<DistributionService>(() => { return new DistributionService(); });
        private DistributionService() { }
        public static DistributionService GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 分销员表仓储
        /// </summary>
        private DistributerRepository distributerRep => RepositoryContainer.Resolve<DistributerRepository>();

        /// <summary>
        /// 分销配置表仓储
        /// </summary>
        private DistributionConfigRepository distributionConfigRep => RepositoryContainer.Resolve<DistributionConfigRepository>();

        /// <summary>
        /// 分销客户表仓储
        /// </summary>
        private DistributionCustomerRepository distributionCustomerRep => RepositoryContainer.Resolve<DistributionCustomerRepository>();
        #endregion

        #region 获取指定商场的分销配置信息
        /// <summary>
        /// 获取指定商场的分销配置信息
        /// 一定会返回一个实体
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public DistributionConfig GetConfigByMall(long mallID)
        {
            DistributionConfig config = distributionConfigRep.GetByMall(mallID);
            if (config == null)
            {
                config = new DistributionConfig()
                {
                    BindingType = Enum.Distribution.DistributionBindingType.NoBinding,
                    MallID = mallID,
                    SelfBuyingBrokerage = false
                };
            }

            return config;
        }
        #endregion

        #region 分销员永久绑定（主动绑定）
        /// <summary>
        /// 分销员永久绑定（主动绑定）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="distributerNo">分销员标识</param>
        /// <returns></returns>
        public ResponseModel DisPermanentBinding(long mallID, long userID, string distributerNo)
        {
            if (mallID <= 0 || userID <= 0 || string.IsNullOrWhiteSpace(distributerNo))
            {
                return new ResponseModel() { Code = (int)CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取分销配置
            DistributionConfig disConfig = GetConfigByMall(mallID);
            //不是永久绑定的话就不需要处理
            if (disConfig.BindingType != Enum.Distribution.DistributionBindingType.Forever)
            {
                return new ResponseModel();
            }

            //获取其对应的已经绑定的分销员，如果已经有绑定了也不需要处理
            DistributionCustomer disCustomer = distributionCustomerRep.GetByUserBinding(userID);
            if (disCustomer != null)
            {
                return new ResponseModel() { Message = $"已经与 分销员编号：{disCustomer.DistributerNo} 绑定了，无法再绑定其他人" };
            }

            //将对应用户和分销员永久绑定（如果未空则表示没有找到对应的分销员信息）
            disCustomer = distributionCustomerRep.Bingding(userID, distributerNo, 1, "永久绑定");
            if (disCustomer != null)
            {
                return new ResponseModel();
            }

            //新增一条对应的绑定关系
            disCustomer = new DistributionCustomer()
            {
                UID = userID,
                DistributerNo = distributerNo,
                DataSource = DisCustomerSource.MiniWeixin,
                BindingStartTime = DateTime.Now,
                BindingStatus = Enum.Distribution.DisBindingStatus.Binding,
                Status = Status.Normal
            };
            disCustomer.CreatorID = disCustomer.UpdatorID = 1;
            disCustomer.Creator = disCustomer.Updator = "永久绑定";
            disCustomer.CreateTime = disCustomer.UpdateTime = DateTime.Now;
            distributionCustomerRep.Add(disCustomer);

            //分销客户数量+1
            distributerRep.IncTotalCustomer(mallID, distributerNo);

            return new ResponseModel();
        }
        #endregion
    }
}
