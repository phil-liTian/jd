using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Entity;
using Mc.MallCardHelper;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Mc.CacheEntity;
using System.Configuration;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class TaxCompanyService
    {

        public static InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        /// <summary>
        /// 模糊查询购方公司名称
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TaxCompanyListResponse> QueryTaxCompanyList(TaxCompanyListRequest request)
        {
            var response = new TaxCompanyListResponse();
            var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = DataDict.PlatformMapper[InvoicePlatform.ZS],
                Method = "SearchTaxCompany",
                Args = new List<string> { request.TName }
            })).ConfigureAwait(false);
            if (ret.Code == 1 && !string.IsNullOrEmpty(ret.Data))
            {
                response.Data = ret.Data.ToObject<List<TaxCompanyModel>>();
            }
            else
            {
                response.Data = new List<TaxCompanyModel>();
            }
            return response;
        }

        /// <summary>
        /// 注册回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<PtCommonResponse> RegisterNotify(PtCommonRequest request)
        {
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = DataDict.PlatformMapper[InvoicePlatform.PT],
                Method = "RegisterNotify",
                Args = new List<string> { request.ToJson() }
            })).ConfigureAwait(false);
            if(result.Code != 1)
            {
                return new PtCommonResponse {
                    code = "9999",
                    msg= "系统内部异常"
                };
            }
            var response = result.Data.ToObject<CompanyNotifyResponse>();
            var company = response.content;
            
            await invoiceConfigRepo.UpdateOneAsync(InvoiceConfigRepo.Filter.Where(e => e.Status == Status.Deleted && e.Platform == InvoicePlatform.PT && e.SalesTaxNo == company.taxpayerNum),
                    update: InvoiceConfigRepo.Update.Set(e => e.IsValidate, response.issuccess).Set(e => e.Reason, response.msg).Set(e => e.Status, Status.Normal)
                    .Set(e => e.Account, company.registrationCode).Set(e => e.Secret, company.authorizationCode).Set(e => e.PlatformCode, company.platformCode));
            return response.res;
        }
    }
}
