using Mc.CatCoupon.ContractModel.CMS;
using Mc.CatCoupon.MP.Repository.Shared;
using Mc.CatCoupon.Util;
using Mc.Mall.Entity;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    [DependencyIoc(typeof(CMSService))]
    public class CMSService
    {
        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync srRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<ShopRepositoryReaderAsync>();
            }
        }

        /// <summary>
        /// 商户配置表-异步仓储
        /// </summary>
        private ShopConfigRepositoryAsync shopConfigRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<ShopConfigRepositoryAsync>();
            }
        }

        /// <summary>
        /// 商场配置表-异步仓储
        /// </summary>
        private MallConfigRepositoryReaderAsync mallConfigRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<MallConfigRepositoryReaderAsync>();
            }
        }
        /// <summary>
        /// 获取商户验证控件相关数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>> GetShopVerificationData(long mallID)
        {
            if (mallID < 1)
            {
                return new Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>(null, null, null);
            }

            // Mall.Entity.Mall mall = null; // await mrRepAsync.GetByHaveCustCommercial(mallID);
            //mall = await mrRepAsync.GetAsync(mallID);
            var mallConfig = await mallConfigRepAsync.GetAsync(x => x.MallID == mallID);
            mallConfig = mallConfig == null ? new Mall.Entity.MallConfig() { HasPasswordForVerify = false } : mallConfig;
            //if (mall == null)
            //{
            //    return new Tuple<List<Shop>, List<MallCommercialType>, bool?>(null, null, null);
            //}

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

                List<MallCommercialType> MCList = new List<MallCommercialType>();
                List<ContractModel.CMS.Shop> SList = new List<ContractModel.CMS.Shop>();
                //通过一级业态ID分组
                var query = shopList.GroupBy(p => p.CommercialTypeID);

                //循环取得分组后的业态数据
                foreach (var item in query)
                {
                    MCList.Add(new MallCommercialType() { ID = item.ToList()[0].CommercialTypeID, ParentId = 0, Name = item.ToList()[0].CommercialTypeName });
                }
                //循环生成传输实体
                foreach (var item in shopList)
                {
                    bool hasPasswordForVerify = false;

                    if (shopConfigDict.ContainsKey(item.ID))
                    {
                        hasPasswordForVerify = !string.IsNullOrWhiteSpace(shopConfigDict[item.ID].PasswordForVerify);
                    }

                    SList.Add(new ContractModel.CMS.Shop() { ID = item.ID, Name = item.Name, Logo = item.Logo, MCT = new MallCommercialType() { ID = item.CommercialTypeID, Name = item.CommercialTypeName, ParentId = 0 }, HasPasswordForVerify = hasPasswordForVerify, FunModuleList = null });
                }

                return new Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>(SList, MCList, mallConfig.HasPasswordForVerify);

                #endregion
            }
            else
            {
                return new Tuple<List<ContractModel.CMS.Shop>, List<MallCommercialType>, bool?>(null, null, mallConfig.HasPasswordForVerify);
            }
        }

        /// <summary>
        /// 通过商场ID查询商场信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public MallConfig GetMallConfig(long mallID)
        {
            return mallConfigRepAsync.GetAsync(x => x.MallID == mallID).Result;
        }

        /// <summary>
        /// 商户自动完成数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="fieldName"></param>
        /// <param name="fieldValue"></param>
        /// <param name="maxSelectSize"></param>
        /// <returns></returns>
        public async Task<List<Object>> GetAutoCompleteShopNameData(long mallID, string fieldName, string fieldValue, int maxSelectSize, List<string> userNameList)
        {
            if (maxSelectSize > 100) maxSelectSize = 100;
            var shops = await srRepAsync.GetAutoCompleteShopNameData(mallID, fieldName, fieldValue, maxSelectSize);
            var tempRules = from c in shops
                            select new { id = c.ID,  name = c.Name };
            List<Object> rules = tempRules.ToList<Object>();
           if(userNameList != null && userNameList.Count > 0 && rules.Count < maxSelectSize-1)
            {
                userNameList = userNameList.Where(x => x.IndexOf(fieldValue) >= 0).ToList();
                if(userNameList != null && userNameList.Count > 0)
                {
                    foreach(var userName in userNameList)
                    {
                        if(rules.Count < maxSelectSize - 1)
                        {
                            rules.Add(new { id = -11, name = userName });
                        }
                    }
                }
            }
           
            rules.Insert(0, new { id = -1,  name = fieldValue });//加默认值，默认值是id=-1
            return rules.ToList<Object>();
        }

    }
}
