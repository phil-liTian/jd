using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 集团公共商品库刷数据
    /// </summary>
    public class GroupPubProducFlushtBusiness
    {
        #region GetInstance
        private static Lazy<GroupPubProducFlushtBusiness> _lazy = new Lazy<GroupPubProducFlushtBusiness>(() => { return new GroupPubProducFlushtBusiness(); });
        public static GroupPubProducFlushtBusiness GetInstance => _lazy.Value;
        private GroupPubProducFlushtBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 商场基础配置
        /// </summary>
        private MallConfigRepository MallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();
        #endregion

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            //MallConfig 数据处理
            MallConfigFlush();
        }


        #region MallConfig 数据处理
        /// <summary>
        /// MallConfig 数据处理
        /// </summary>
        private void MallConfigFlush()
        {
            //获取所有 积分商城中的商场
            List<MallConfig> mallConfigList = MallConfigRep.GetList(x => x.IsPointMall);
            if (mallConfigList == null || mallConfigList.Count == 0)
            {
                Console.WriteLine("未获取到 属于积分商城的商场");
                return;
            }
            Console.WriteLine("共获取到“{0}”个商场的基础配置，开始处理数据", mallConfigList.Count);

            int successCount = 0;
            foreach (var mallConfig in mallConfigList)
            {
                if (mallConfig.GroupID > 0) { continue; }

                mallConfig.GroupID = GetGroupIDByMall(mallConfig.MallID);

                UpdateDefinition<MallConfig> update = new UpdateDefinitionBuilder<MallConfig>().Set(x => x.GroupID, mallConfig.GroupID);
                MallConfigRep.UpdateOne(x => x.ID == mallConfig.ID, update);

                successCount++;
            }

            Console.WriteLine($"恭喜，全部处理完成，本次共成功处理 {successCount} 个商场");
        }

        /// <summary>
        /// 获取指定商场对应的集团ID
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private long GetGroupIDByMall(long mallID)
        {
            var getMallRequest = new GetMallInfoRequest() { MallID = mallID };
            var getMallResponse = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(getMallRequest);
            if (getMallResponse.Code != (int)Code.CodeEnum.Success)
            {
                Console.WriteLine("GetGroupIDByMall Code is not 1，msg：" + getMallResponse.Message);
                return 0;
            }
            if (getMallResponse.Data == null)
            {
                return 0;
            }
            if (!getMallResponse.Data.GroupID.HasValue)
            {
                return 0;
            }
            return getMallResponse.Data.GroupID.Value;
        }
        #endregion
    }
}
