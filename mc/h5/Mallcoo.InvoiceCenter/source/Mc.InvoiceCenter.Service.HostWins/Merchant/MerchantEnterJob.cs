using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Service.HostWins.Util;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Merchant
{
    public class MerchantEnterJob : IJob
    {
        private static InvoiceConfigRepo InvoiceConfigDB => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        public void Execute(IJobExecutionContext context)
        {
            Action action = async () =>
            {
                await MerchantEnter();
            };
            action.Invoke();
        }

        public async Task MerchantEnter()
        {
            try
            {
                var invoices = await InvoiceConfigDB.GetListAsync(s => s.Alipay == true && s.Status == Mall.Enum.Status.Normal && s.IsDel == false);
                if (invoices != null && invoices.Any())
                {
                    foreach (var item in invoices)
                    {
                        item.MallID = 10307;
                        var shortname = Mc.Web.Util.Common.ConvertChineseToPinyin(item.SalesTaxName, false);
                        if (!shortname.IsNullOrWhiteSpace())
                        {
                            if (shortname.Split(',').Count() >= 2)
                            {
                                shortname = shortname.Split(',')[1].ToUpper();
                            }
                        }
                        var subshortname = Mc.Web.Util.Common.ConvertChineseToPinyin(item.SalesTaxShorter, false);
                        if (!subshortname.IsNullOrWhiteSpace())
                        {
                            if (subshortname.Split(',').Count() >= 2)
                            {
                                subshortname = subshortname.Split(',')[1].ToUpper();
                            }
                        }
                        var jsonData = new
                        {
                            merchant_base = new
                            {
                                m_short_name = "2017072407879812",
                                m_name = item.SalesTaxName
                            },
                            sub_merchant_list = new List<object>()
                            {
                                new {
                                    sub_m_short_name = subshortname,
                                    sub_m_name = item.SalesTaxShorter,
                                    register_no = item.SalesTaxNo,
                                    industry = "other"
                                }
                            },
                            sub_merchant_common_info = new
                            {
                                product_code = "INVOICE_RETURN",
                                s_short_name = "2017072407879812"
                            }
                        }.ToJson();
                        var response = await Mc.OPService.Client.APIClient.GetInstance.InvoiceMerchantListEnterApplyAsync(new OPService.ContractModel.Ali.AliRequest()
                        {
                            MallID = item.MallID,
                            PlatForm = OPService.Enum.PlatForm.Ali,
                            BizContent = jsonData
                        });

                        if (response.Code == OPService.Code.CodeEnum.Success)
                        {
                            //item.AlipayConfig.ShortName = shortname;
                            //item.AlipayConfig.SubShortName = subshortname;
                            //if (response.AliCode == OPService.Code.AliCodeEnum.Success)
                            //{
                            //    item.AlipayConfig.MerchantEnterStatus = Enum.MerchantEnterEnum.Success;
                            //}
                            //else
                            //{
                            //    item.AlipayConfig.MerchantEnterStatus = Enum.MerchantEnterEnum.Success;
                            //    item.AlipayConfig.Message = response.Message;
                            //}
                            //await InvoiceConfigDB.UpdateOneAsync(s => s.ID == item.ID, x => x.Set(f => f.AlipayConfig, item.AlipayConfig));
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
