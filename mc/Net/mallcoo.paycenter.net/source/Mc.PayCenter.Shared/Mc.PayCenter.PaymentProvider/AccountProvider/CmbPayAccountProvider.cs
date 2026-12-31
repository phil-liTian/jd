using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.ProviderEntity.Account;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.CmbPay;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.AccountProvider
{
    /// <summary>
    /// 招行用户签约地址
    /// </summary>
    [DependencyIoc(typeof(IAccountProvider), (int)PayChannel.CmbPay)]
    public class CmbPayAccountProvider : BaseAccountProvider<CmbPayAccount>
    {
        protected readonly ICmbUserRepository cmbRep;
        protected readonly ICmbUserSyncTaskRepository taskRep;
        protected readonly IPayAccountService _payAccountService;
        public CmbPayAccountProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            cmbRep = ObjectFactory.GetInstance<ICmbUserRepository>(_services);
            taskRep = ObjectFactory.GetInstance<ICmbUserSyncTaskRepository>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
        }

        /// <summary>
        /// 查询当前人是否签约
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public override async Task<CheckSignResponse> CheckSign(CheckSignRequest request)
        {
            CheckSignResponse result = new CheckSignResponse();
            if (request.MallID < 1 || request.UserID < 1)
            {
                throw new McPayException(Enum.ResponseCode.ParameterError);
            }
            var user = await cmbRep.GetUser(request.MallID, request.UserID);
            result.HasSign = user != null;
            return result;
        }

        /// <summary>
        /// 获取签约地址
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="signRequest"></param>
        /// <returns></returns>
        public override async Task<SignResponse> GetSignParams(SignRequest signRequest)
        {
            SignResponse result = new SignResponse();
            string accountid = await _payAccountService.GetAccountId(signRequest.MallID, 1, new Dictionary<string, string>());
            var payAccount = await _payAccountService.GetPayAccount(accountid);
            if (payAccount == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var account = await _payAccountService.GetPayAccount<CmbPayAccount>(accountid, (int)PayChannel.CmbPay, "");
            string html = CmbPayUtil.UserSign(account, signRequest.MallID, accountid, payAccount.Version.ToString(), signRequest.UserId.ToString(), signRequest.ReturnUrl);
            result.SubmitHtml = html;
            return result;
        }

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public override async Task<SignCallbackResult> SignCallback(string notify)
        {
            var result = new SignCallbackResult();

            const string SUCCESS = "success";
            const string FAIL = "fail";
            var response = CmbDataBuilder.ConvertFromJson<UserSignNotify>(notify);
            //成功签约通知附加参数为空，直接返回成功
            if (string.IsNullOrEmpty(response.noticeData.noticePara))
            {
                result.SuccessContent = SUCCESS;
                return result;
            }
            var account = await _payAccountService.GetPayAccountByVersion<CmbPayAccount>(response.GetAccountId(), (int)PayChannel.CmbPay, response.GetAccountVersion(), "");
            if (!CmbPayUtil.VerifySign(notify, account.PublicKey))//验签没有通过
            {
                result.SuccessContent = FAIL;
                return result;
            }
            var mallid = Convert.ToInt64(response.GetMallId());
            //用户ID转换
            long userId = 0;
            //招行未登录协议不记录,userId是随机字符串，直接返回成功
            if (!long.TryParse(response.noticeData.userID, out userId))
            {
                result.SuccessContent = SUCCESS;
                return result;
            }
            //先判断用户有没有签约过
            bool isHas = (await cmbRep.GetUser(mallid, userId)) != null;
            if (isHas)
            {
                result.SuccessContent = SUCCESS;
                return result;
            }
            //记录签约
            CmbUser user = new CmbUser()
            {
                AgrNo = response.noticeData.agrNo,
                MallId = mallid,
                MerchantSerialNo = response.noticeData.merchantNo,
                UserId = Convert.ToInt64(response.noticeData.userID)
            };
            await cmbRep.AddOne(user);

            //加入同步业务系统任务
            CmbUserSyncTask task = new CmbUserSyncTask()
            {
                MallId = mallid,
                UserId = Convert.ToInt64(response.noticeData.userID),
                State = NotifyState.Watting,//未同步
            };
            await taskRep.AddTask(task);
            result.SuccessContent = SUCCESS;
            return result;
        }
    }
}
