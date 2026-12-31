using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.TaskService.Email.request;
using Mc.CardVoucher.TaskService.Email.response;
using Raven.Rpc.HttpProtocol;
using System;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Email
{
    /// <summary>
    /// 发送邮件
    /// </summary>
    public class SendEmailService
    {
        #region GetInstance
        private static readonly Lazy<SendEmailService> _lazy = new Lazy<SendEmailService>(() => { return new SendEmailService(); });
        public static SendEmailService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        private static Lazy<RpcHttpClient> _client = new Lazy<RpcHttpClient>(() => new RpcHttpClient(ConfigHelper.EMailService));

        private static RpcHttpClient Client
        {
            get { return _client.Value; }
        }


        /// <summary>
        /// 推送邮件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result> Send(SendEmailRequest request)
        {
            var result = new Result();
            try
            {
                var res = await Client.PostAsync<SendEmailRequest, EmailResponseBase<SendEmailModel>>("mail/mailSend", request);
                if (res.Code != 1)
                {
                    result.Code = Enum.Code.Failure;
                    result.Message = res.Message;
                }
                else if (res.Data?.Status != 1)
                {
                    result.Code = Enum.Code.Failure;
                    result.Message = res.Data?.ErrReason ?? "发送邮件失败";
                }
            }
            catch (Exception ex)
            {
                result.Code = Enum.Code.Failure;
                result.Message = ex.Message;
            }

            return result;
        }
    }

}
