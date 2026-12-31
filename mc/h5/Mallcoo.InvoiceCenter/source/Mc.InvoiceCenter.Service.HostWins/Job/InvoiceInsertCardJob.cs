using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Service.HostWins.Util;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using Senparc.Weixin.CommonAPIs;
using Senparc.Weixin.Entities;
using Senparc.Weixin.Exceptions;
using Senparc.Weixin.HttpUtility;
using Senparc.Weixin.MP;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    /// <summary>
    /// 发送邮件
    /// </summary>

    public class InvoiceInsertCardJob : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        private InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await InsertCard();
            };
            ac.Invoke();
        }

        /// <summary>
        /// 发邮件或者微信插卡
        /// </summary>
        /// <returns></returns>
        public async Task InsertCard()
        {
            // 1.查询待发送邮件或者待插卡的订单
            var dealOrderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceSuccess 
                    && e.WxCardStatus == WeChatCardStatus.InsertingCard && e.InvoiceTime>=DateTime.Now.AddMonths(-2) && e.InvoiceTime <= DateTime.Now), sort: InvoiceOrderRepo.Sort.Descending(e => e.InvoiceTime), limit: 30);
            var orderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceSuccess && e.AliCardStatus == AliCardStatus.InsertingCard && e.InvoiceTime >= DateTime.Now.AddMonths(-2) && e.InvoiceTime <= DateTime.Now), 
                    sort: InvoiceOrderRepo.Sort.Descending(e => e.InvoiceTime), limit: 30);
            if (dealOrderList != null && orderList != null)
            {
                foreach (var item in orderList)
                {
                    if (!dealOrderList.Any(s => s.ID == item.ID))
                    {
                        dealOrderList.Add(item);
                    }
                }
            }
            if (dealOrderList.Count == 0)
            {
                return;
            }
            foreach (var order in dealOrderList)
            {
                if (!string.IsNullOrEmpty(order.InvoiceUrl))
                {

                    if (order.WxCardStatus == WeChatCardStatus.InsertingCard)
                    {
                        await WeChatCard(order);
                    }

                    if (order.AliCardStatus == AliCardStatus.InsertingCard && order.AliCardDetail != null && !string.IsNullOrEmpty(order.AliCardDetail.UserID))
                    {
                        await AliCard(order);
                    }
                }

            }
        }

        private async Task AliCard(InvoiceOrder order)
        {
            var invoiceConfig = await order.MallID.GetInvoiceConfig(order.BusinessNumber, order.BusinessType);
            if (invoiceConfig == null)
            {
                return;
            }
            var jsonData = new
            {
                m_short_name = "2021002180678840",
                sub_m_short_name = "2021002180678840",
                invoice_info = new
                {
                    user_id = order.AliCardDetail.UserID,
                    out_invoice_id = order.InvoiceOrderNo,
                    file_download_url = order.InvoiceUrl,
                    file_download_type = invoiceConfig.Platform != 10 ? "PDF" : "JPG"
                }
            }.ToJson();
            var mallid = order.MallID;
            if (order.BusinessType == BusinessType.BDCAP)
                mallid = 10000;
            var response = await Mc.OPService.Client.APIClient.GetInstance.InvoiceSyncSimpleSendAsync(new OPService.ContractModel.Ali.AliRequest()
            {
                MallID = mallid,
                PlatForm = OPService.Enum.PlatForm.Ali,
                BizContent = jsonData
            });
            order.AliCardStatus = AliCardStatus.InsertFail;
            if (response.Code == OPService.Code.CodeEnum.Success)
            {
                order.AliCardStatus = AliCardStatus.InsertedCard;
            }
            await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.AliCardStatus, order.AliCardStatus).Set(s => s.AliCardDetail, order.AliCardDetail));
            await CommonUtil.AddInvoiceOrderLog(order, order.AliCardStatus == AliCardStatus.InsertedCard ? OrderLogEvent.InsertInvoiceToAliPaySuccess : OrderLogEvent.InsertInvoiceToAliPayFail, response.Message, optor: "支付宝插卡服务");

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task WeChatCard(InvoiceOrder order)
        {
            try
            {
                var flag = await WxInsertCardService(order);
                // 插卡成功
                if (flag)
                {
                    order.WxCardStatus = WeChatCardStatus.InsertedCard;
                }
                else
                {
                    order.WxCardStatus = WeChatCardStatus.InsertFail;
                }
            }
            catch (Exception ex)
            {
                order.WxCardStatus = WeChatCardStatus.InsertFail;
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.Exception, ex.Message, optor: "发票插卡服务");
            }

            await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.WxCardStatus, order.WxCardStatus)
                        .Set(e => e.WxCardDetail, order.WxCardDetail));
        }

        /// <summary>
        /// 上传发票
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<bool> WxInsertCardService(InvoiceOrder order)
        {
            var mallid = order.MallID;
            if (order.BusinessType == BusinessType.BDCAP)
                mallid = 10000;
            var appID = await Mc.OPService.Client.APIClient.GetInstance.GetMPAppIDAsync(new OPService.ContractModel.MPConfigRequest
            {
                MallID = mallid,
                PlatForm = OPService.Enum.PlatForm.WeiXin
            });
            if (appID.Code == OPService.Code.CodeEnum.Success)
            {
                var accessToken = await OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(new OPService.ContractModel.AccessTokenRequest
                {
                    MallID = mallid,
                });
                if (accessToken.Code == OPService.Code.CodeEnum.Success)
                {
                    try
                    {
                        return await InsertInvoiceToWx(order, accessToken.Data, appID.Data);
                    }
                    catch (Exception ex)
                    {
                        await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToWxFail, ex.Message, optor: "上传发票至微信服务器服务");
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 微信插卡
        /// </summary>
        /// <returns></returns>
        public async Task<bool> InsertInvoiceToWx(InvoiceOrder order, string accessToken, string appID)
        {
            var s_media_id = string.Empty;
            var config = new InvoiceConfig();
            if (string.IsNullOrWhiteSpace(order.BusinessNumber))
            {
                config = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == order.MallID && e.Status == Status.Normal && e.BusinessType == order.BusinessType);
            }
            else
            {
                config = await invoiceConfigRepo.GetAsync(e => !e.IsDel && e.MallID == order.MallID && e.Status == Status.Normal && e.BusinessType == order.BusinessType && e.BusinessNumber == order.BusinessNumber);
            }
            if (config == null)
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InvalidInvoiceConfig, optor: "发票插卡服务");
                return false;
            }
            if (config.WxInvoiceConfig == null || config.WxInvoiceConfig.AppID != appID)
            {
                config.WxInvoiceConfig = new WxInvoiceConfig
                {
                    AppID = appID
                };
            }
            // 判断微信开票平台标识
            if (string.IsNullOrEmpty(config.WxInvoiceConfig.S_pappid))
            {
                var S_pappid_Res = CommonJsonSend.Send<S_pappidRes>(accessToken, "https://api.weixin.qq.com/card/invoice/seturl?access_token={0}", new { });
                if (S_pappid_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.GetWxInvoiceS_PappidFail, S_pappid_Res.ToJson(), optor: "发票插卡服务");
                    // 失败
                    return false;
                }
                config.WxInvoiceConfig.S_pappid = S_pappid_Res.invoice_url.Substring(S_pappid_Res.invoice_url.IndexOf("s_pappid=") + 9);
            }
            // 设置商户联系方式
            if (!config.WxInvoiceConfig.IsSetContract)
            {
                var param = new
                {
                    contact = new
                    {
                        time_out = 3600,
                        phone = config.SalesTaxPhone
                    }
                };
                var contract_Res = CommonJsonSend.Send<BaseResponse>(accessToken, "https://api.weixin.qq.com/card/invoice/setbizattr?action=set_contact&access_token={0}", param);
                if (contract_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SetWxContractFail, contract_Res.ToJson(), optor: "发票插卡服务");
                    return false;
                }
                config.WxInvoiceConfig.IsSetContract = true;
            }
            // 查询授权状态(未授权则不需要插卡)
            //var auth_Res = CommonJsonSend.Send<WxAuthRes>(accessToken, "https://api.weixin.qq.com/card/invoice/getauthdata?access_token={0}", new {
            //    order_id = order.InvoiceOrderNo,
            //    s_pappid = config.WxInvoiceConfig.S_pappid
            //});
            //if (auth_Res.errcode != 0 || auth_Res.invoice_status != "auth success")
            //{
            //    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.WxAuthFail, auth_Res.errmsg, optor: "发票插卡服务");
            //    order.WxCardStatus = WeChatCardStatus.UnKnow;
            //    return false;
            //}

            var uploadPdfRes = await UploadMediaUtil.UploadMedia<UploadPdfRes>(string.Format("https://api.weixin.qq.com/card/invoice/platform/setpdf?access_token={0}", accessToken), order.InvoiceUrl);
            if (uploadPdfRes.errcode == 0)//成功
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToWxSuccess, uploadPdfRes.s_media_id + "---" + order.InvoiceUrl, optor: "上传发票至微信服务器服务");
                // 文件ID
                s_media_id = uploadPdfRes.s_media_id;
            }
            else
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadInvoicPDFToWxFail, uploadPdfRes.ToJson(), optor: "上传发票至微信服务器服务");
                return false;
            }

            // 创建开票模板ID
            if (string.IsNullOrEmpty(config.WxInvoiceConfig.WxInvoiceTemplateID))
            {
                var mallInfoRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest
                {
                    MallID = order.MallID
                });
                if (mallInfoRes.Code == 0)
                {
                    return false;
                }

                // 上传商家logo素材
                var uploadRes = await UploadMediaUtil.UploadMedia<UploadImageRes>(string.Format("https://api.weixin.qq.com/cgi-bin/media/uploadimg?access_token={0}", accessToken), "http://i1.mallcoo.cn/sp_mall/55q3x3bf-ab6a-4cf7-b11b-3d001bec12e1.png", "application/octet-stream", "media");
                // 
                if (uploadRes.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.UploadLogoFail, uploadRes.ToJson(), optor: "发票插卡服务");
                    return false;
                }
                // 创建发票模板
                var template = new WxInvoiceTemplate
                {
                    invoice_info = new InvoiceInfo
                    {
                        payee = config.SalesTaxName,
                        type = "增值税普通发票",
                        base_info = new TemplateBaseInfo
                        {
                            logo_url = uploadRes.url,
                            title = config.SalesTaxShorter
                        }
                    }
                };
                var template_Res = CommonJsonSend.Send<TemplateRes>(accessToken, "https://api.weixin.qq.com/card/invoice/platform/createcard?access_token={0}", template);
                if (template_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.CreateInvoiceTemplateFail, template_Res.ToJson(), optor: "发票插卡服务");
                    return false;
                }
                config.WxInvoiceConfig.WxInvoiceTemplateID = template_Res.card_id;
            }
            // 更新配置信息
            await invoiceConfigRepo.UpdateOneAsync(InvoiceConfigRepo.Filter.Where(e => e.ID == config.ID), InvoiceConfigRepo.Update.Set(e => e.WxInvoiceConfig, config.WxInvoiceConfig));

            // 微信插卡
            //var url = Path.GetFileName(order.InvoiceUrl).Split('.')[0];
            //order.InvoiceDetail.InvoiceCode = url.Substring(0, 12);
            //order.InvoiceDetail.InvoiceNo = url.Substring(12);

            var fee_without_taxs = (int)(order.ProjectList.Sum(e => e.je));
            var taxs = (int)(order.ProjectList.Sum(e => e.se));
            var wxInsertData = new WxInvoiceInsertModel
            {
                appid = appID,
                card_id = config.WxInvoiceConfig.WxInvoiceTemplateID,
                order_id = order.InvoiceOrderNo,
                card_ext = new CardExt
                {
                    nonce_str = Guid.NewGuid().ToString().Replace("-", ""),
                    user_card = new WxUserCard
                    {
                        invoice_user_data = new InvoiceUserData
                        {
                            billing_no = order.InvoiceDetail?.InvoiceCode,
                            billing_code = order.InvoiceDetail?.InvoiceNo,
                            check_code = order.InvoiceDetail?.InvoiceCheckCode ?? order.MallID + order.InvoiceDetail.InvoiceNo,
                            fee = order.InvoiceAmount,
                            s_pdf_media_id = s_media_id,
                            title = order.Purchaser.InvoiceTitle,
                            billing_time = GetTimeStampTen(order.InvoiceTime),
                            fee_without_tax = fee_without_taxs,
                            tax = taxs,
                            info = order.ProjectList.Select(f => new Produce
                            {
                                name = f.spmc,
                                num = f.sl,
                                price = (int)f.dj,
                                unit = f.dw
                            }).ToList(),
                            buyer_number = order.Purchaser.TaxPayerNo,
                            buyer_address_and_phone = order.Purchaser.Address,
                            buyer_bank_account = order.Purchaser.DepositBank + "" + order.Purchaser.BankAccount,
                            seller_number = order.SalesTaxNo,
                            seller_bank_account = order.SalesTaxName
                        }
                    }
                }
            };
            try
            {
                var inster_Res = CommonJsonSend.Send<InsertInvoiceRes>(accessToken, "https://api.weixin.qq.com/card/invoice/insert?access_token={0}", wxInsertData);
                if (inster_Res.errcode != 0)
                {
                    await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InsertInvoiceToWxFail, inster_Res.ToJson(), optor: "发票插卡服务");
                    return false;
                }
                order.WxCardDetail = new WeChatCardDetail
                {
                    OpenID = inster_Res.openid,
                    WxInvoiceCode = inster_Res.code,
                    WxInvoiceID = config.WxInvoiceConfig.WxInvoiceTemplateID
                };
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InsertInvoiceToWxSuccess, inster_Res.ToJson(), optor: "发票插卡服务");
                return true;
            }
            catch (ErrorJsonResultException ex)
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.InsertInvoiceToWxFail, ex.JsonResult.ToJson(), optor: "发票插卡服务");
            }
            return false;
        }

        /// <summary> 
        /// 获取时间戳 10位
        /// </summary> 
        /// <returns></returns> 
        public static int GetTimeStampTen(DateTime current)
        {
            return (int)((current.ToUniversalTime().Ticks - 621355968000000000) / 10000000);
        }

    }
}
