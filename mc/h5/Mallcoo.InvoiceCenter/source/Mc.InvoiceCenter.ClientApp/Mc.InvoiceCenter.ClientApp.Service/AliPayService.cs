using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel.AliPay;
using Mc.InvoiceCenter.Code;
using Mc.InvoiceCenter.Enum;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class AliPayService
    {
        public static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        /// <summary>
        /// 查询指定用户所有的有效抬头列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QueryInvoiceTitleResponse> QueryInvoiceTitle(QueryInvoiceTitleRequest request)
        {
            try
            {
                var jsonData = new
                {
                    bar_code = request.Dynamic
                }.ToJson();
                var response = await Mc.OPService.Client.APIClient.GetInstance.InvoiceTitleDynamicGetAsync(new OPService.ContractModel.Ali.AliRequest()
                {
                    AppId = request.AppID,
                    BizContent = jsonData,
                    MallID = request.MallID,
                    PlatForm = OPService.Enum.PlatForm.Ali
                });
                if (response.Code == OPService.Code.CodeEnum.Success && response.Data != null)
                {
                    var models = new InvoiceTitleModel()
                    {
                        IsDefault = response.Data.IsDefault,
                        LogonId = response.Data.LogonId,
                        OpenBankAccount = response.Data.OpenBankAccount,
                        OpenBankName = response.Data.OpenBankName,
                        TaxRegisterNo = response.Data.TaxRegisterNo,
                        TitleName = response.Data.TitleName,
                        TitleType = response.Data.TitleType,
                        UserAddress = response.Data.UserAddress,
                        UserEmail = response.Data.UserEmail,
                        UserId = response.Data.UserId,
                        UserMobile = response.Data.UserMobile
                    };
                    return new QueryInvoiceTitleResponse() { Data = models };
                }
                return new QueryInvoiceTitleResponse() { Code = 0, Message = response.Message };
            }
            catch (Exception ex)
            {
                return new QueryInvoiceTitleResponse() { Code = 0, Message = ex.Message };
            }
        }

        /// <summary>
        /// 简单模式发票回传接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<InvoiceSyncResponse> InvoiceSync(InvoiceSyncRequest request)
        {
            try
            {
                InvoiceSyncResponse response = new InvoiceSyncResponse();
                var invoiceOrder = await invoiceOrderRepo.GetAsync(s => s.MallID == request.MallID && s.InvoiceOrderNo == request.InvoiceOrderNo);
                if (invoiceOrder == null)
                {
                    response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
                    response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
                    return response;
                }
                var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == invoiceOrder.ID);
                var aliCardStatus = AliCardStatus.InsertingCard;
                if (invoiceOrder.AliCardDetail == null)
                {
                    invoiceOrder.AliCardDetail = new Entity.AliCardDetail()
                    {
                        UserID = request.UserID
                    };
                }
                else
                {
                    invoiceOrder.AliCardDetail.UserID = request.UserID;
                }
                if (string.IsNullOrWhiteSpace(request.UserID))
                {
                    aliCardStatus = AliCardStatus.UnAuth;
                }
                var updator = InvoiceOrderRepo.Update.Set(e => e.AliCardStatus, aliCardStatus).Set(e => e.AliCardDetail, invoiceOrder.AliCardDetail);
                var relOrder = await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                if (relOrder != null)
                {
                    return response;
                }
                response.Code = (int)InvoiceCenterCode.InvalidOpeningOrder;
                response.Message = InvoiceCenterCode.InvalidOpeningOrder.GetDesc();
                return response;
            }
            catch (Exception ex)
            {
                return new InvoiceSyncResponse() { Code = 0, Message = ex.Message };
            }
        }
    }
}
