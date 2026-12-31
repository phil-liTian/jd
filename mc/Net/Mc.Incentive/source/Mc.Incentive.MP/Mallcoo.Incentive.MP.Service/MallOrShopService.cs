using Mc.Incentive.MP.Repository;
using Mc.Mall.Entity;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Incentive.MP;
using Mc.Incentive.Entity;

namespace Mc.Incentive.MP.Service
{
    /// <summary>
    /// 查询商场或商家信息
    /// </summary>
    public class MallOrShopService
    {
        /// <summary>
        /// 商场配置表-异步仓储
        /// </summary>
        private MallConfigRepositoryReaderAsync mallConfigRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepositoryReaderAsync>();
            }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync srRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
            }
        }

        /// <summary>
        /// 商户配置表-异步仓储
        /// </summary>
        private ShopConfigRepositoryAsync shopConfigRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ShopConfigRepositoryAsync>();
            }
        }

        /// <summary>
        /// 业态表 - 异步仓储
        /// </summary>
        private MallCategoryRepositoryAsync mallCategoryRepAsync => RepositoryContainer.Resolve<MallCategoryRepositoryAsync>();

        /// <summary>
        /// 商场信息
        /// </summary>
        private MallRepository mallRep => RepositoryContainer.Resolve<MallRepository>();

        #region 获取商户验证控件相关数据

        /// <summary>
        /// 获取商户验证控件相关数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<Tuple<List<ContractModel.MP.Shop>, List<ContractModel.MP.MallCommercialType>, List<ContractModel.MP.MallBlockModel>, bool?>> GetShopVerificationData(long mallID)
        {
            if (mallID < 1)
            {
                return new Tuple<List<ContractModel.MP.Shop>, List<ContractModel.MP.MallCommercialType>, List<ContractModel.MP.MallBlockModel>, bool?>(null, null, null, null);
            }

            var mallConfig = await mallConfigRepAsync.GetAsync(x => x.MallID == mallID);
            mallConfig = mallConfig == null ? new Mall.Entity.MallConfig() { HasPasswordForVerify = false } : mallConfig;


            var shopList = await srRepAsync.GetList(mallID);
            var shopIds = shopList.Select(x => x.ID).Distinct().ToArray();
            var shopConfigList = await shopConfigRepAsync.GetListAsync(x => x.MallID == mallID && shopIds.Contains(x.ShopID));
            //根据ShopID去重
            shopConfigList = shopConfigList.Where((x, i) => shopConfigList.FindIndex(z => z.ShopID == x.ShopID) == i).ToList();
            var shopConfigDict = shopConfigList.Distinct().ToDictionary(x => x.ShopID);

            //判断业态数据是否为独有业态和商户数据是否存在
            if (shopList != null)
            {
                #region 独有业态
                List<MallCategory> mcListRaw = await mallCategoryRepAsync.GetParenList(mallID);
                List<ContractModel.MP.MallCommercialType> MCList = new List<ContractModel.MP.MallCommercialType>();
                foreach (var item in mcListRaw)
                {
                    MCList.Add(new ContractModel.MP.MallCommercialType() { ID = item.Code, ParentId = 0, Name = item.Name });
                }
                List<ContractModel.MP.Shop> SList = new List<ContractModel.MP.Shop>();
                //循环生成传输实体
                foreach (var item in shopList)
                {
                    bool hasPasswordForVerify = false;

                    if (shopConfigDict.ContainsKey(item.ID))
                    {
                        hasPasswordForVerify = !string.IsNullOrWhiteSpace(shopConfigDict[item.ID].PasswordForVerify);
                    }

                    SList.Add(new ContractModel.MP.Shop() { ID = item.ID, Name = item.Name, Logo = item.Logo, MCT = new ContractModel.MP.MallCommercialType() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 }, HasPasswordForVerify = hasPasswordForVerify, FunModuleList = null });
                }
                var blockList = (await mallRep.GetAsync(x => x.ID == mallID))?.BlockList?.Select(t => new ContractModel.MP.MallBlockModel
                {
                    ID = t.ID,
                    Name = t.Name
                }).ToList() ?? new List<ContractModel.MP.MallBlockModel>();

                return new Tuple<List<ContractModel.MP.Shop>, List<ContractModel.MP.MallCommercialType>, List<ContractModel.MP.MallBlockModel>, bool?>(SList, MCList, blockList, mallConfig.HasPasswordForVerify);

                #endregion
            }
            else
            {
                return new Tuple<List<ContractModel.MP.Shop>, List<ContractModel.MP.MallCommercialType>, List<ContractModel.MP.MallBlockModel>, bool?>(null, null, null, mallConfig.HasPasswordForVerify);
            }
        }

        #endregion

        #region 满赠基础规则中的适用商户去除状态异常的商户（复制满赠时）
        /// <summary>
        /// 满赠基础规则中的适用商户去除状态异常的商户（复制满赠时）
        /// </summary>
        /// <param name="joinShopList"></param>
        /// <returns></returns>
        public async Task<List<JoinShop>> JoinShopStatusNormal(List<JoinShop> joinShopList)
        {
            if (joinShopList == null || joinShopList.Count == 0)
            {
                return joinShopList;
            }

            var shopIDs = joinShopList.Select(x => x.ID);
            List<Shop> shopList = await srRepAsync.GetListByIDsAndNormal(shopIDs);

            //剔除异常状态的商户
            List<JoinShop> newJoinShopList = new List<JoinShop>(joinShopList.Count);
            foreach (JoinShop joinShop in joinShopList)
            {
                if (!shopList.Exists(x => x.ID == joinShop.ID))
                {
                    continue;
                }

                newJoinShopList.Add(joinShop);
            }

            return newJoinShopList;
        }
        #endregion

    }
}
