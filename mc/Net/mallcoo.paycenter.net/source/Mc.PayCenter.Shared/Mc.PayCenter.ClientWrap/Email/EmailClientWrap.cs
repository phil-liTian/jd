using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.ClientWrap;
using Mc.PayCenter.Util;
using Raven.Rpc.HttpProtocol;

namespace Mc.PayCenter.ClientWrap
{

    [DependencyIoc(typeof(IEmailClientWrap))]
    public class EmailClientWrap : IEmailClientWrap
    {

        private static RpcHttpClient _client;

        static EmailClientWrap()
        {
            string systemId = GlobalConfigContainerUtil.Instance().Tracing.SystemID;
            string systemname = GlobalConfigContainerUtil.Instance().Tracing.SystemName;
            string environmentType = GlobalConfigContainerUtil.Instance().Tracing.Environment; 
            //邮件服务client
            string emailServiceDomain = GlobalConfigContainerUtil.Instance().EmailServiceDomain;
            _client = new RpcHttpClient(emailServiceDomain);
        }
        /// <summary>
        /// 异步发送邮件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientWrapResponse> SendEmailAsync(string receiverMail, string title, string content, int senderId, bool isHtml = true)
        {
            ClientWrapResponse result = new ClientWrapResponse()
            {
                Code = 0
            };

            string methodPath = "/mail/mailSend";
            ClientSendMailRequest request = new ClientSendMailRequest()
            {
                IsHtml = isHtml,
                To = receiverMail,
                Title = title,
                Content = content,
                SenderId = senderId
            };
            var sendResponse = await _client.PostAsync<ClientSendMailRequest, EmailResponseModel<ClientSendMailResponse>>(methodPath, request);
            if (sendResponse.Code == 1 && sendResponse.Data.Status == 1)
            {
                result.Code = sendResponse.Code;
            }
            else
            {
                result.Message = sendResponse.Data.ErrReason ?? sendResponse.Message;
            }
            return result;
        }
    }
}
