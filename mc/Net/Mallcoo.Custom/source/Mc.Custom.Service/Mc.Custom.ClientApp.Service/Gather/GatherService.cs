using Mc.Custom.ClientApp.Repository.WHHJ;
using Mc.Custom.ClientApp.Service.ContractModel.WHHJ;
using Mc.Custom.Entity.WHHJ;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service.Gather
{
    /// <summary>
    /// 
    /// </summary>
    public class GatherService
    {
        private static WHHJShopRepo _WHHJShopRepo => RepositoryContainer.Resolve<WHHJShopRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<WHHJShopResponse> GetGatherShop(GatherShopRequest request)
        {
            try
            {
                var shop = await _WHHJShopRepo.GetAsync(s => s.MallID == request.MallID && s.ShopID == request.ShopID && s.IsDel == false);
                if (shop == null)
                {
                    return new WHHJShopResponse() { Code = 0, Message = "未查询到数据" };
                }
                WHHJShopModel model = new WHHJShopModel()
                {
                    CategoryID = shop.CategoryID,
                    CategoryTitle = shop.CategoryTitle,
                    FloorID = shop.FloorID,
                    FloorName = shop.FloorName,
                    ImagePath = shop.ImagePath,
                    Rank = shop.Rank,
                    ShopIcon = shop.ShopIcon,
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    Goods = new List<Service.ContractModel.WHHJ.Goods>()
                };
                if (shop.Goods != null)
                {
                    model.Goods = shop.Goods.Select(s => new Service.ContractModel.WHHJ.Goods()
                    {
                        ImageUrl = s.ImageUrl,
                        Rank = s.Rank,
                        SubTitle = s.SubTitle,
                        Title = s.Title
                    }).ToList();
                }
                return new WHHJShopResponse() { Code = 1, Data = model };
            }
            catch (Exception ex)
            {
                return new WHHJShopResponse() { Code = 0, Message = ex.Message };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task InsertGatherShop(InertGatherShopRequest request)
        {
            try
            {
                var hHJShop = await _WHHJShopRepo.GetAsync(s => s.ShopID == request.ShopID && s.MallID == request.MallID && s.IsDel == false);
                string categoryID = "", categoryTitle = "";
                var getShopInfo = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID
                });
                if (getShopInfo.Code == 1 && getShopInfo.Data != null)
                {
                    categoryID = getShopInfo.Data.CommercialTypeID.ToString();
                    categoryTitle = getShopInfo.Data.CommercialTypeName;
                }
                if (hHJShop == null)
                {
                    WHHJShop shop = new WHHJShop()
                    {
                        CategoryID = categoryID,
                        CategoryTitle = categoryTitle,
                        Goods = request.Products.Select(s => new Entity.WHHJ.Goods()
                        {
                            ImageUrl = s.ProductImg,
                            Rank = s.ProductWeight,
                            SubTitle = s.ProductDesc,
                            Title = s.ProductTitle
                        }).ToList(),
                        IsDel = false,
                        MallID = request.MallID,
                        CreateTime = DateTime.Now,
                        Creator = request.Creator,
                        CreatorID = request.CreatorID,
                        ImagePath = request.HeadDiagram,
                        ShopIcon = request.LogoDiagram,
                        IsPopular = false,
                        ShopID = request.ShopID,
                        ShopName = request.ShopName,
                        UpdateTime = DateTime.Now,
                        Updator = request.Updator,
                        UpdatorID = request.UpdatorID,
                        Rank = 0
                    };
                    await _WHHJShopRepo.InsertAsync(shop);
                }
                else
                {
                    hHJShop.CategoryID = categoryID;
                    hHJShop.CategoryTitle = categoryTitle;
                    hHJShop.Goods = request.Products.Select(s => new Entity.WHHJ.Goods()
                    {
                        ImageUrl = s.ProductImg,
                        Rank = s.ProductWeight,
                        SubTitle = s.ProductDesc,
                        Title = s.ProductTitle
                    }).ToList();
                    hHJShop.IsDel = false;
                    hHJShop.MallID = request.MallID;
                    hHJShop.ImagePath = request.HeadDiagram;
                    hHJShop.ShopIcon = request.LogoDiagram;
                    hHJShop.IsPopular = false;
                    hHJShop.ShopID = request.ShopID;
                    hHJShop.ShopName = request.ShopName;
                    hHJShop.UpdateTime = DateTime.Now;
                    hHJShop.Updator = request.Updator;
                    hHJShop.UpdatorID = request.UpdatorID;
                    hHJShop.Rank = 0;
                    await _WHHJShopRepo.UpdateOneAsync(s => s.ID == hHJShop.ID, hHJShop);
                }
                if (getShopInfo.Code == 1)
                {
                    if (!getShopInfo.Data.TelphoneList.Any(s => s.Phone == request.Phone))
                    {
                        getShopInfo.Data.TelphoneList.Add(new Mall.Service.ContractModel.TelPhone() { Phone = request.Phone, PhoneRemark = "" });
                    }
                    await Mc.Mall.Client.APIClient.GetInstance.UpdateShopFieldV2(new Mall.Service.ContractModel.UpdateShopFieldRequest()
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID,
                        Name = request.ShopName,
                        Logo = request.LogoDiagram,
                        Photo = request.HeadDiagram,
                        PinYin = request.PinYin,
                        SecondaryName = request.SecondaryName,
                        TelphoneList = getShopInfo.Data.TelphoneList,
                        Desc = HttpUtility.UrlDecode(request.Desc),
                        Updator = request.Updator,
                        UpdatorID = request.UpdatorID
                    });
                }
            }
            catch (Exception)
            {
            }
        }

    }
}
