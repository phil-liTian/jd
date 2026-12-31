using Mc.ClientUser.Entity.Receipt;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 店铺小票模板服务
    /// </summary>
    public static class ReceiptTemplateService
    {
        #region 仓储
        private static ShopReceiptTemplateRepo shopReceiptTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopReceiptTemplateRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 批量获取指定店铺的小票模板配置（仅有效数据）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ReceiptTemplateGetListResponse> GetShopReceiptTemplateList(ReceiptTemplateGetListRequest request)
        {
            ReceiptTemplateGetListResponse res = new ReceiptTemplateGetListResponse();
            if (request == null || request.MallID <= 0
                || request.ShopIDList == null || request.ShopIDList.Count == 0 || request.ShopIDList.Count > 20)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            List<ReceiptTemplateInfoCModel> dataList = new List<ReceiptTemplateInfoCModel>();
            var list = await shopReceiptTemplateRepo.GetListByShopIDsAsync(request.MallID, request.ShopIDList);
            if (list != null && list.Count > 0)
            {
                foreach (var entity in list)
                {
                    dataList.Add(new ReceiptTemplateInfoCModel
                    {
                        ID = entity.ID,
                        MallID = entity.MallID,
                        ShopID = entity.ShopID,
                        ShopName = entity.ShopName,
                        ShopCode = entity.ShopCode,
                        IsMallReceipt = entity.IsMallReceipt,
                        InnerTemplatePhoto = entity.InnerTemplatePhoto,
                        InnerRemark = entity.InnerRemark,
                        CustomerTemplatePhoto = entity.CustomerTemplatePhoto,
                        CustomerRemark = entity.CustomerRemark,
                        CreatorID = entity.CreatorID,
                        Creator = entity.Creator,
                        UpdatorID = entity.UpdatorID,
                        Updator = entity.Updator,
                        CreateTime = entity.CreateTime,
                        UpdateTime = entity.UpdateTime,
                        Status = entity.Status
                    });
                }
            }
            res.Data = dataList;
            return res;
        }
    }
}
