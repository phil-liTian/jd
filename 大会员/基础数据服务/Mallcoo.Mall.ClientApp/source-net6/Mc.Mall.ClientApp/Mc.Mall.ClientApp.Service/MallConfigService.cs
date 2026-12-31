using MallCoo.Framework.MongoDB;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 商场配置表-异步服务
    /// </summary>
    public class MallConfigService
    {
        private readonly MallConfigRepo mcRepo;
        private readonly ShopRepo shopRepo;
        private readonly InternationalMobileCodeRepo imcRepo;

        public MallConfigService(MallConfigRepo mcRepo, ShopRepo shopRepo, InternationalMobileCodeRepo imcRepo)
        {
            this.mcRepo = mcRepo;
            this.shopRepo = shopRepo;
            this.imcRepo = imcRepo;
        }

        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<MallConfig> Get(long mallID)
        {
            return mcRepo.GetAsync(x => x.MallID == mallID);
        }


        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<GetMallConfigResponse> GetByMallID(GetMallConfigRequest request)
        {
            GetMallConfigResponse result = new GetMallConfigResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var item = await mcRepo.GetByMallID(request.MallID);
            if (item == null)
            {
                result.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                result.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return result;
            }

            var mcModel = ModelConverter.ConvertObject<MallConfig, MallConfigModel>(item);
            result.Data = mcModel;
            //国际手机号
            if (result.Data.IsInternationalMobileNumber)
            {
                result.Data.InternationalMobileCodeList = new List<InternationalMobileCodeModel>();
                var internationalMobileCodeList = await imcRepo.GetListAsync(t => item.InternationalMobileIDList.Contains(t.ID), null, o => o.Order, SortType.Descending);
                item.InternationalMobileIDList.ForEach(x =>
                {
                    var mobileCode = internationalMobileCodeList.Find(p => p.ID == x);
                    if (mobileCode != null)
                    {
                        InternationalMobileCodeModel imcModel = new InternationalMobileCodeModel();
                        imcModel.ID = mobileCode.ID;
                        imcModel.Code = mobileCode.Code;
                        imcModel.Name = mobileCode.Name;

                        result.Data.InternationalMobileCodeList.Add(new InternationalMobileCodeModel()
                        {
                            ID = imcModel.ID,
                            Code = imcModel.Code,
                            Name = imcModel.Name
                        });
                    }
                });
            }

            //result.Data.InternationalMobileCodeList = item.MobileCodeList; promotionIds.Contains(x.ID) 

            var proList = item.ProductModuleList;
            if (proList != null)
            {
                foreach(var pro in proList)
                {
                    if (pro.ModuleCode == "Restaurant")
                    {
                        result.Data.HasFood = true;
                    }
                }
            }

            if (result.Data.ShopCollateList != null)
            {
                result.Data.ShopCollateList = result.Data.ShopCollateList.Where(x => x.IsChecked == true).ToList();
                foreach(var sc in result.Data.ShopCollateList)
                {
                    if (string.IsNullOrWhiteSpace(sc.Name))
                    {
                        sc.Name = sc.ShopSort.GetDesc();
                    }
                }
            }
            else
            {
                List<ShopCollateModel> shopCollateList = new List<ShopCollateModel>();
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.Default, Name = Enum.ShopSort.Default.GetDesc() });
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.LaudMost, Name = Enum.ShopSort.LaudMost.GetDesc() });
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.DiscountFirst, Name = Enum.ShopSort.DiscountFirst.GetDesc() });
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.GrouponFirst, Name = Enum.ShopSort.GrouponFirst.GetDesc() });
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.ActivityFirst, Name = Enum.ShopSort.ActivityFirst.GetDesc() });
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.PinYinAscending, Name = Enum.ShopSort.PinYinAscending.GetDesc() });
                shopCollateList.Add(new ShopCollateModel() { ShopSort = Enum.ShopSort.PinYinDescending, Name = Enum.ShopSort.PinYinDescending.GetDesc() });
                result.Data.ShopCollateList = shopCollateList;
            }
            var shopList = new List<Shop>();
            if (item.RecommendShopList!=null) {
                shopList = await shopRepo.GetListByShopIdList(request.MallID, item.RecommendShopList);
            }
            List<shop> slist = new List<shop>();
            if (shopList != null && shopList.Count > 0)
            {
                foreach (var itemShop in shopList)
                {
                    var shop = new shop() {
                        ID = itemShop.ID,
                        Name = itemShop.Name,
                        SecondaryName = itemShop.SecondaryName,
                        Logo = itemShop.Logo,
                        Photo = itemShop.Logo
                    };
                    slist.Add(shop);
                }
            }
            result.Data.ShopConfigExt = new ShopConfigExt() {
                IsBranWallEnable = item.IsBranWallEnable,
                BranWallPhoto = item.BranWallPhoto,
                RecommendShopList = slist,
                ShopListDisplayType = item.ShopListDisplayType
            };

            return result;
        }
    }
}
