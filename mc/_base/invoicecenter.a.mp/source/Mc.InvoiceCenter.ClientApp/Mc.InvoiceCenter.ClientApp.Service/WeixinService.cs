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
using Senparc.Weixin.CommonAPIs;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class WeixinService
    {
        public static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        public static InvoiceConfigRepo invoiceConfigRepo => RepositoryContainer.Resolve<InvoiceConfigRepo>();

        /// <summary>
        /// 获取微信授权地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> GetWxAuthUrl(UserWxAuthRequest request)
        {
            var response = new ResponseModel<string>();
            InvoiceOrder order = null;
            // 查询订单
            if(request.MallID == 10000)
                order = await invoiceOrderRepo.GetAsync(e =>  e.InvoiceOrderNo == request.InvoiceOrderNo);
            else
                order = await invoiceOrderRepo.GetAsync(e => e.MallID == request.MallID /*&& e.UID == request.UID*/ && e.InvoiceOrderNo == request.InvoiceOrderNo);
            if (order == null)
            {
                response.Code = (int)InvoiceCenterCode.NotOrder;
                response.Message = InvoiceCenterCode.NotOrder.GetDesc();
                return response;
            }
            // 获取accesstoken
            var accessTokenRes = await OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(new OPService.ContractModel.AccessTokenRequest
            {
                MallID = request.MallID,
            });
            if (accessTokenRes.Code != OPService.Code.CodeEnum.Success)
            {
                response.Code = (int)accessTokenRes.Code;
                response.Message = accessTokenRes.Message;
                return response;
            }
            var accessToken = accessTokenRes.Data;
            // 获取授权页ticket
            var ticketRes = await OPService.Client.APIClient.GetInstance.GetCardSignAsync(new OPService.ContractModel.CardSignPostRequest
            {
                MallID = request.MallID
            });
            if (ticketRes.Code != OPService.Code.CodeEnum.Success)
            {
                response.Code = (int)ticketRes.Code;
                response.Message = ticketRes.Message;
                return response;
            }
            // 获取授权链接
            var invoiceConfig = await invoiceConfigRepo.GetAsync(e => e.MallID == order.MallID && e.BusinessType == order.BusinessType);
            if (invoiceConfig == null)
            {
                response.Code = (int)InvoiceCenterCode.InvalidInviceConfig;
                response.Message = InvoiceCenterCode.InvalidInviceConfig.GetDesc();
                return response;
            }
            if (invoiceConfig.WxInvoiceConfig == null || invoiceConfig.WxInvoiceConfig.AppID != ticketRes.Data.appid)
            {
                invoiceConfig.WxInvoiceConfig = new WxInvoiceConfig
                {
                    AppID = ticketRes.Data.appid
                };
            }
            // 判断微信开票平台标识
            if (string.IsNullOrEmpty(invoiceConfig.WxInvoiceConfig.S_pappid))
            {
                var S_pappid_Res = CommonJsonSend.Send<S_pappidRes>(accessToken, "https://api.weixin.qq.com/card/invoice/seturl?access_token={0}", new { });
                if (S_pappid_Res.errcode != 0)
                {
                    response.Code = 0;
                    response.Message = S_pappid_Res.errmsg;
                    return response;
                }
                invoiceConfig.WxInvoiceConfig.S_pappid = S_pappid_Res.invoice_url.Substring(S_pappid_Res.invoice_url.IndexOf("s_pappid=") + 9);
            }
            // 设置商户联系方式
            if (!invoiceConfig.WxInvoiceConfig.IsSetContract)
            {
                var param = new
                {
                    contact = new
                    {
                        time_out = 3600,
                        phone = invoiceConfig.SalesTaxPhone
                    }
                };
                var add_contract_Res = CommonJsonSend.Send<WxBaseResponse>(accessToken, "https://api.weixin.qq.com/card/invoice/setbizattr?action=set_contact&access_token={0}", param);
                if (add_contract_Res.errcode != 0)
                {
                    response.Code = 0;
                    response.Message = add_contract_Res.errmsg;
                    return response;
                }
                invoiceConfig.WxInvoiceConfig.IsSetContract = true;
            }
            // 更新配置信息
            await invoiceConfigRepo.UpdateOneAsync(InvoiceConfigRepo.Filter.Where(e => e.ID == invoiceConfig.ID),
                InvoiceConfigRepo.Update.Set(e => e.WxInvoiceConfig, invoiceConfig.WxInvoiceConfig));

            if (request.Source == "wxa")
            {
                var authParam = new
                {
                    s_pappid = invoiceConfig.WxInvoiceConfig.S_pappid,
                    order_id = order.InvoiceOrderNo,
                    money = order.InvoiceAmount,
                    timestamp = GetTimeStampTen(order.CreateTime),
                    source = request.Source,
                    //redirect_url = request.ReturnUrl,
                    ticket = ticketRes.Data.ticket,
                    type = 0
                };
                var contract_Res = CommonJsonSend.Send<Wx_AuthRes>(accessToken, "https://api.weixin.qq.com/card/invoice/getauthurl?access_token={0}", authParam);
                if (contract_Res.errcode != 0)
                {
                    response.Code = 0;
                    response.Message = contract_Res.errmsg;
                    return response;
                }
                response.Data = contract_Res.appid + "@" + contract_Res.auth_url;
            }
            else
            {
                var authParam = new
                {
                    s_pappid = invoiceConfig.WxInvoiceConfig.S_pappid,
                    order_id = order.InvoiceOrderNo,
                    money = order.InvoiceAmount,
                    timestamp = GetTimeStampTen(order.CreateTime),
                    source = request.Source,
                    redirect_url = request.ReturnUrl,
                    ticket = ticketRes.Data.ticket,
                    type = 0
                };
                var contract_Res = CommonJsonSend.Send<Wx_AuthRes>(accessToken, "https://api.weixin.qq.com/card/invoice/getauthurl?access_token={0}", authParam);
                if (contract_Res.errcode != 0)
                {
                    response.Code = 0;
                    response.Message = contract_Res.errmsg;
                    return response;
                }
                response.Data = contract_Res.auth_url;
            }
            return response;
        }

        public static async Task<WxAccessTokenResponse> GetWxAccessToken(WxAccessTokenRequest request)
        {
            var response = new WxAccessTokenResponse();
            // 获取accesstoken
            var accessTokenRes = await OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(new OPService.ContractModel.AccessTokenRequest
            {
                MallID = request.MallID,
            });
            if (accessTokenRes.Code != OPService.Code.CodeEnum.Success)
            {
                response.Code = (int)accessTokenRes.Code;
                response.Message = accessTokenRes.Message;
                return response;
            }
            response.Data = accessTokenRes.Data;
            return response;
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
