using Mc.Custom.Entity.ITC;
using Mc.Custom.MP.Repository.ITC;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.ITC
{
    public class ITCShopConsumeVoucherBusiness : BaseBusiness
    {
        private static ITCShopConsumeVoucherRepository ShopConsumeVoucherRepository => RepositoryContainer.Resolve<ITCShopConsumeVoucherRepository>();

        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> AddITCShopConsumeVoucher(ITCShopConsumeVoucher shopConsumeVoucher)
        {
            Mc.Custom.ClientApp.Service.ContractModel.ResponseModel response = new ClientApp.Service.ContractModel.ResponseModel();
            try
            {
                await ShopConsumeVoucherRepository.AddITCShopConsumeVoucher(shopConsumeVoucher);
                response.Code = 1;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UpdateITCShopConsumeVoucher(long id, ITCShopConsumeVoucher shopConsumeVoucher)
        {
            Mc.Custom.ClientApp.Service.ContractModel.ResponseModel response = new ClientApp.Service.ContractModel.ResponseModel()
            {
                Code = 1
            };
            try
            {
                var consumeVoucher = await ShopConsumeVoucherRepository.GetITCShopConsumeVoucherByID(id);
                if (consumeVoucher == null)
                {
                    response.Code = -1;
                    response.Message = "修改数据不存在";
                    return response;
                }
                consumeVoucher.Shops = shopConsumeVoucher.Shops;
                await ShopConsumeVoucherRepository.UpdateITCShopConsumeVoucher(id, consumeVoucher);
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> DelITCShopConsumeVoucher(long id)
        {
            Mc.Custom.ClientApp.Service.ContractModel.ResponseModel response = new ClientApp.Service.ContractModel.ResponseModel()
            {
                Code = 1
            };
            try
            {
                var consumeVoucher = await ShopConsumeVoucherRepository.GetITCShopConsumeVoucherByID(id);
                if (consumeVoucher == null)
                {
                    response.Code = -1;
                    response.Message = "修改数据不存在";
                    return response;
                }
                consumeVoucher.IsDel = true;
                await ShopConsumeVoucherRepository.UpdateITCShopConsumeVoucher(id, consumeVoucher);
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 500;
                response.Message = ex.Message;
                return response;
            }
        }

        public static async Task<Tuple<List<ITCShopConsumeVoucher>, long>> GetITCShopConsumeVoucherList(long mallID, string shopid, string shopname, int pageindex, int pagesize)
        {
            return await ShopConsumeVoucherRepository.GetITCShopConsumeVoucherList(mallID, shopid, shopname, pageindex, pagesize);
        }

        public static async Task<ITCShopConsumeVoucher> GetITCShopConsumeVoucherByID(long id)
        {
            return await ShopConsumeVoucherRepository.GetITCShopConsumeVoucherByID(id);
        }
    }
}
