using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付工具类
    /// </summary>
    public class JdAggregatePayUtil
    {
        //京东聚合支付站点路径
        static readonly string JdAggregateDomainUrl = Util.GlobalConfigContainerUtil.Instance().JdAggregateDomainUrl;
        static Log _log = new Log(nameof(JdAggregatePayUtil));
        //账单存放地址
        static string BillExportPath = Util.GlobalConfigContainerUtil.Instance().BillExportPath;

        #region 基础信息

        /// <summary>
        /// 获取基础信息-省份列表
        /// </summary>
        /// <returns></returns>
        public static async Task<string> GetBaseProvinceList(JdaApplyAccount account)
        {
            string path = "/v1/agent/province/list";
            return await ExcuteGetAsync(path, account);
        }
        /// <summary>
        /// 获取基础信息-城市列表
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static async Task<string> GetBaseCityList(string code, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/city/list/code/{0}", code);
            return await ExcuteGetAsync(path, account);
        }
        /// <summary>
        /// 获取基础信息-地区列表
        /// </summary>
        /// <param name="cityCode"></param>
        /// <returns></returns>
        public static async Task<string> GetBaseDistrictList(string cityCode, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/district/list/code/{0}", cityCode);
            return await ExcuteGetAsync(path, account);
        }
        /// <summary>
        /// 获取基础信息-行业接口
        /// </summary>
        /// <returns></returns>
        public static async Task<string> GetBaseIndustryList(JdaApplyAccount account)
        {
            string path = "/v1/agent/industry/list";
            return await ExcuteGetAsync(path, account);
        }
        /// <summary>
        /// 获取基础信息-二级行业接口
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static async Task<string> GetBaseSecondIndustryList(string code, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/industry/second/list/code/{0}", code);
            return await ExcuteGetAsync(path, account);
        }

        /// <summary>
        /// 获取基础信息-支付银行接口
        /// </summary>
        /// <returns></returns>
        public static async Task<string> GetBasePayBankList(JdaApplyAccount account)
        {
            string path = "/v1/agent/pay/bankinfo/list";
            return await ExcuteGetAsync(path, account);
        }
        /// <summary>
        /// 获取基础信息-支付银行接口V2
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<string> GetBasePayBankListV2(JdaApplyAccount account)
        {
            string path = "/v2/agent/pay/bankinfo/list";
            return await ExcuteGetAsync(path, account);
        }

        /// <summary>
        ///通过银行关键字查询银行列表接口
        /// </summary>
        /// <param name="keyName"></param>
        /// <returns></returns>
        public static async Task<string> GetBaseBankListByName(string keyName, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/bank/list/{0}", keyName);
            return await ExcuteGetAsync(path, account);
        }
        /// <summary>
        /// 通过银行code和支行关键字查询支行接口
        /// </summary>
        /// <param name="code"></param>
        /// <param name="keyName"></param>
        /// <returns></returns>
        public static async Task<string> GetBaseSubBankList(string code, string keyName, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/bankSub/list/{0}/{1}", code, keyName);
            return await ExcuteGetAsync(path, account);
        }


        #endregion

        #region 商户信息相关接口

        /// <summary>
        /// 新增商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdACreateCustomerInfoResult>> CreateCustomerInfo(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdACreateCustomerInfoData request = new JdACreateCustomerInfoData(info, account);
            string path = "/v2/agent/declare/customerinfo/create";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdACreateCustomerInfoResult>>(result);
        }

        /// <summary>
        /// 修改商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAModifyCustomerInfoResult>> ModifyCustomerInfo(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdAModifyCustomerInfoData request = new JdAModifyCustomerInfoData(info, account);
            string path = "/v2/agent/declare/customerinfo/modify";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAModifyCustomerInfoResult>>(result);
        }

        /// <summary>
        /// 查询商户信息
        /// </summary>
        /// <param name="customerNum"></param>
        /// <returns></returns>
        public static async Task<string> QueryCustomerInfo(string customerNum, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/declare/customerinfo/{0}", customerNum);
            return await ExcuteGetAsync(path, account);
        }
        #endregion

        #region 结算信息相关接口
        /// <summary>
        /// 设置结算信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdACreateSettleinfoResult>> CreateSettleinfo(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdAQuerytBankListResult payBankList = new JdAQuerytBankListResult();
            //获取支付银行
            var payBankListResponse = await GetBasePayBankListV2(account);
            var payBankListResult = Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQuerytBankListResult>>(payBankListResponse);
            if (payBankListResult != null && payBankListResult.IsSuccess() && payBankListResult.Data != null)
            {
                payBankList = payBankListResult.Data;
            }
            JdACreateSettleInfoData request = new JdACreateSettleInfoData(info, account, payBankList);
            string path = "/v2/agent/declare/settleinfo/create";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdACreateSettleinfoResult>>(result);
        }
        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="info"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAModifySettleInfoResult>> ModifySettleinfo(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdAQuerytBankListResult payBankList = new JdAQuerytBankListResult();
            //获取支付银行
            var payBankListResponse = await GetBasePayBankListV2(account);
            var payBankListResult = Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQuerytBankListResult>>(payBankListResponse);
            if (payBankListResult != null && payBankListResult.IsSuccess() && payBankListResult.Data != null)
            {
                payBankList = payBankListResult.Data;
            }
            JdAModifySettleInfoData request = new JdAModifySettleInfoData(info, account, payBankList);
            string path = "/v2/agent/declare/settleinfo/modify";
            string data = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, data);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAModifySettleInfoResult>>(result);
        }



        /// <summary>
        /// 修改商户信息
        /// </summary>
        /// <param name="request"></param>
        ///// <returns></returns>
        //public static async Task<JdAResultModel<JdAModifySettleInfoResult>> ModifySettleinfo(JdaWhiteBillSettleAccount shopAccount, JdaApplyAccount account, string body)
        //{
        //    JdAModifySettleInfoData request = new JdAModifySettleInfoData();

        //    string path = "/v2/agent/declare/settleinfo/modify";
        //    string data = JsonConvert.SerializeObject(request);
        //    string result = await ExcutePostAsync(path, account, data);
        //    return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAModifySettleInfoResult>>(result);
        //}

        /// <summary>
        /// 查询结算信息
        /// </summary>
        /// <param name="customerNum"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAQuerySettleInfoResult>> QuerySettleinfo(string customerNum, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/declare/settleinfo/{0}", customerNum);
            string result = await ExcuteGetAsync(path, account);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQuerySettleInfoResult>>(result);
        }
        #endregion

        #region 店铺信息相关接口
        /// <summary>
        /// 新增店铺信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdACreateShopInfoResult>> CreateShopInfo(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdACreateShopInfoData request = new JdACreateShopInfoData(info, account);
            string path = "/v1/agent/declare/shopinfo/create";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdACreateShopInfoResult>>(result);
        }
        /// <summary>
        /// 修改店铺信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAModifyShopInfoResult>> ModifyShopInfo(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdAModifyShopInfoData request = new JdAModifyShopInfoData(info, account);
            string path = "/v1/agent/declare/shopinfo/modify";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAModifyShopInfoResult>>(result);

        }

        /// <summary>
        /// 查询店铺信息
        /// </summary>
        /// <param name="customerNum"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAQueryShopInfoResult>> QueryShopInfo(string customerNum, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/declare/shop/list/{0}", customerNum);
            string result = await ExcuteGetAsync(path, account);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQueryShopInfoResult>>(result);
        }


        /// <summary>
        /// 关联商户创建店铺接口
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdACreateShopInfoResult>> RelateCreateShopInfo(JdaShopApplyMentsInfo info, JdaShopApplyMentsInfo relateInfo, JdaRelateAccount account)
        {
            JdACreateShopInfoData request = new JdACreateShopInfoData(account,info, relateInfo);
            string path = "/v1/agent/declare/shopinfo/create";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsyncByKey(path, account.SecretKey,account.Accesskey, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdACreateShopInfoResult>>(result);
        }
        /// <summary>
        /// 关联商户修改店铺接口
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAModifyShopInfoResult>> RelateModifyShopInfo(JdaShopApplyMentsInfo info, JdaShopApplyMentsInfo relateInfo, JdaRelateAccount account)
        {
            JdAModifyShopInfoData request = new JdAModifyShopInfoData(account,info);
            string path = "/v1/agent/declare/shopinfo/modify";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsyncByKey(path, account.SecretKey, account.Accesskey, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAModifyShopInfoResult>>(result);

        }


        #endregion

        #region 附件相关接口
        /// <summary>
        /// 附件上传接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdACreateAttachUploadResult>> CreateAttachUpload(JdaAttachInfoRequest request, JdaApplyAccount account)
        {
            JdACreateAttachUploadData bodyData = new JdACreateAttachUploadData(request.FileUrl, request.AttachType, request.CustomerNum);

            string path = "/v2/agent/declare/attach/upload";
            string body = JsonConvert.SerializeObject(bodyData);
            string result = await ExcutePostAsync(path, account, body, false);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdACreateAttachUploadResult>>(result);
        }
        /// <summary>
        /// 修改附件接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAModifyAttachInfoResult>> ModifyAttachInfo(JdaAttachInfoRequest request, JdaApplyAccount account)
        {
            JdAModifyAttachInfoData bodyData = new JdAModifyAttachInfoData
            {
                AttachNum = request.AttachNum,
                CustomerNum = request.CustomerNum,
                File = Util.ImageUtil.GetImageBase64String(request.FileUrl),
                AttachType = request.AttachType
            };
            string path = "/v1/agent/declare/attach/modify";
            string body = JsonConvert.SerializeObject(bodyData);
            string result = await ExcutePostAsync(path, account, body, false);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAModifyAttachInfoResult>>(result);

        }

        /// <summary>
        /// 查询附件列表
        /// </summary>
        /// <param name="customerNum"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAQueryAttachListResult>> QueryAttachList(string customerNum, JdaApplyAccount account)
        {
            string path = string.Format("/v1/agent/declare/attach/list/{0}", customerNum);
            string result = await ExcuteGetAsync(path, account);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQueryAttachListResult>>(result);
        }
        #endregion

        #region  提交保单接口

        /// <summary>
        /// 完成报单申请
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdACompleteApplyMentResult>> CompleteApplyMent(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdACompleteApplyMentData request = new JdACompleteApplyMentData(info);
            string path = "/v2/agent/declare/complete";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdACompleteApplyMentResult>>(result);
        }
        /// <summary>
        /// 查询报单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAQueryApplyMentStateResult>> QueryApplyMentState(string customerNum, JdaApplyAccount account)
        {
            //参数
            JdAQueryApplyMentStateData request = new JdAQueryApplyMentStateData(customerNum, account);
            string path = "/v1/agent/declare/list";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQueryApplyMentStateResult>>(result);
        }

        /// <summary>
        /// 商户报单确认接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAConfirmApplyMentStateResult>> ConfirmApplyMentState(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdAConfirmApplyMentStateData request = new JdAConfirmApplyMentStateData()
            {
                AgentNum = account.AgentNum,
                CustomerNum = info.CustomerNum
            };
            string path = "/v1/agent/declare/sign/confirm";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAConfirmApplyMentStateResult>>(result);

        }


        /// <summary>
        /// 查询二级商户号
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAQuerySubMchIdResult>> QuerySubMchId(JdaShopApplyMentsInfo info,string productType, JdaApplyAccount account)
        {
            JdAQuerySubMchIdData request = new JdAQuerySubMchIdData(info.CustomerNum, productType, account);
            string path = "/v1/agent/declare/customer/check";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQuerySubMchIdResult>>(result);
        }

        #endregion

        #region 商户白条报单接口
        /// <summary>
        /// 白条实名打款验证接口
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="amount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<WhiteBillVerifyAmountResponse>> VerifyWhiteBillAmount(string customerNum, int amount, JdaApplyAccount account)
        {
            WhiteBillVerifyAmountRequest request = new WhiteBillVerifyAmountRequest()
            {
                CustomerNum = customerNum,
                AgentNum = account.AgentNum,
                Amount = (amount * 0.01).ToString()
            };
            string path = "/v1/agent/declare/jiou/verify/amount";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<WhiteBillVerifyAmountResponse>>(result);
        }

        /// <summary>
        /// 白条签约请求接口
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="backUrl"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<WhiteBillApplySignResponse>> ApplyWhiteBillSign(string customerNum, JdaApplyAccount account)
        {
            WhiteBillApplySignRequest request = new WhiteBillApplySignRequest(customerNum, account);
            string path = "/v1/agent/declare/jiou/sign/apply";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<WhiteBillApplySignResponse>>(result);
        }

        /// <summary>
        /// 白条签约查询接口
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="contractCode"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<WhiteBillQuerySignResponse>> QueryWhiteBillSign(JdaShopApplyMentsInfo info, string contractCode, JdaApplyAccount account)
        {
            WhiteBillQuerySignRequest request = new WhiteBillQuerySignRequest(info, contractCode, account);
            string path = "/v1/agent/declare/jiou/sign/query";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<WhiteBillQuerySignResponse>>(result);
        }
        #endregion


        #region 增开进件相关接口
        /// <summary>
        /// 增开进件
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdaApplyAddtionalProductResult>> ApplyAddtionalProduct(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdAQuerytBankListResult payBankList = new JdAQuerytBankListResult();
            //获取支付银行
            var payBankListResponse = await GetBasePayBankListV2(account);
            var payBankListResult = Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQuerytBankListResult>>(payBankListResponse);
            if (payBankListResult != null && payBankListResult.IsSuccess() && payBankListResult.Data != null)
            {
                payBankList = payBankListResult.Data;
            }
            JdaApplyAddtionalProductData request = new JdaApplyAddtionalProductData(info,account, payBankList);
            string path = "/v1/agent/declare/product/apply";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdaApplyAddtionalProductResult>>(result);
        }


        /// <summary>
        /// 查询增开进件状态
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdaApplyAddtionalProductQueryResult>> QueryApplyAddtionalProductState(JdaShopApplyMentsInfo info,string batchId, JdaApplyAccount account)
        {
            JdaApplyAddtionalProductQueryData request = new JdaApplyAddtionalProductQueryData(info, batchId,account);
            string path = "/v1/agent/declare/product/apply/check";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdaApplyAddtionalProductQueryResult>>(result);
        }


        /// <summary>
        /// /合利宝签约
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdaApplyAddtionalProductSignResult>> HeLiProductSign(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdaApplyAddtionalProductSignData request = new JdaApplyAddtionalProductSignData(info, account);
            string path = "/v1/agent/declare/product/sign";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdaApplyAddtionalProductSignResult>>(result);
        }

        /// <summary>
        /// 查询合利宝签约结果
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdaApplyAddtionalProductSignResult>> QueryHeLiProductSignResult(JdaShopApplyMentsInfo info, JdaApplyAccount account)
        {
            JdaApplyAddtionalProductSignData request = new JdaApplyAddtionalProductSignData(info, account);
            string path = "/v1/agent/declare/product/sign";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdaApplyAddtionalProductSignResult>>(result);
        }


        #endregion


        #region 商户账单


        /// <summary>
        /// 二级商户资金账单
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdABillDownLoadResult>> GetMerchantFundFlowBill(string billDate, string customerNum, JdaPayAccount account)
        {
            JdAMerchantBillDownLoadRequest request = new JdAMerchantBillDownLoadRequest()
            {
                AgentNum = account.AgentNum,
                Date = billDate,
                CustomerNum = customerNum
            };
            string path = "/v1/agent/checkaccountfile/download";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePayPostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdABillDownLoadResult>>(result);
        }

        /// <summary>
        /// 从Url获取账单数据
        /// </summary>
        /// <param name="downloadUrl"></param>
        /// <param name="customerNum"></param>
        /// <returns></returns>
        public static string GetDataTableUrlDownLoad(string downloadUrl, string customerNum)
        {
            //下载
            WebClient client = new WebClient();
            string filePath = CreateFilePath(downloadUrl, customerNum);
            client.DownloadFile(downloadUrl, filePath);
            var result = ReadCSV(filePath);
            return result;
        }
        /// <summary>
        /// 读取CSV数据
        /// </summary>
        /// <returns></returns>
        private static string ReadCSV(string filePath)
        {
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs, Encoding.Default);
            string csvStr = "";
            string strline;
            while ((strline = sr.ReadLine()) != null)
            {
                csvStr += strline + "\r\n";
            }
            sr.Close();
            fs.Close();
            return csvStr;
        }


        /// <summary>  
        /// 创建文件名称  
        /// </summary>  
        public static string CreateFilePath(string url, string customerNum)
        {
            //临时导出路径
            string tempExportPath = Path.Combine(BillExportPath, "Temp", Guid.NewGuid().ToString());

            if (!Directory.Exists(tempExportPath))//判断指定路径下是否存在指定的文件夹或文件
            {
                Directory.CreateDirectory(tempExportPath);//创建路径下的文件夹
            }
            string fileName = "";
            string fileExt = url.Substring(url.LastIndexOf(".")).Trim().ToLower();
            fileName = tempExportPath + "/" + customerNum + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + Guid.NewGuid().ToString() + fileExt;
            return fileName;
        }


        #endregion



        #region 查询商户认证状态

        /// <summary>
        /// 查询微信认证状态
        /// </summary>
        /// <param name="info"></param>
        /// <param name="productType"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdAResultModel<JdAQueryShopAuthStatusResult>> QueryShopAuthStatus(JdaShopApplyMentsInfo info,string subCustomerNum, JdaApplyAccount account)
        {
            JdAQueryShopAuthStatusData request = new JdAQueryShopAuthStatusData(info.CustomerNum, subCustomerNum, account);
            string path = "/v2/agent/declare/queryWxAuthStatus";
            string body = JsonConvert.SerializeObject(request);
            string result = await ExcutePostAsync(path, account, body);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<JdAResultModel<JdAQueryShopAuthStatusResult>>(result);
        }


        #endregion



        /// <summary>
        /// 执行Get请求
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        static async Task<string> ExcuteGetAsync(string path, JdaApplyAccount account)
        {
            //时间戳
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            //拼接待签名字符串
            var signDigest = $"secretKey={account.SecretKey}&timestamp={timestamp}&path={path}";
            //获取签名   
            string signature = MakeSign(signDigest, Encoding.UTF8);
            //拼接请求地址
            string requestUrl = JdAggregateDomainUrl + path;
            var response = await JdHttpUtil.GetAsyncWithHeader(signature, account.Accesskey, requestUrl, timestamp);
            return response;
        }

        /// <summary>
        /// 执行Post请求
        /// </summary>
        /// <param name="path">地址目录，不带域名</param>
        /// <param name="content">json字符串</param>
        /// <returns></returns>
        static async Task<string> ExcutePostAsync(string path, JdaApplyAccount account, string content, bool isWriteLog = true)
        {
            //时间戳
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            //拼接待签名字符串
            var signDigest = $"secretKey={account.SecretKey}&timestamp={timestamp}&path={path}&body={content}";
            //获取签名   
            string signature = MakeSign(signDigest, Encoding.UTF8);
            //拼接请求地址
            string requestUrl = JdAggregateDomainUrl + path;
            var response = await JdHttpUtil.PostAsyncWithHeader(signature, account.Accesskey, requestUrl, timestamp, isWriteLog, content);
            return response;
        }

        /// <summary>
        /// 执行支付相关方法
        /// </summary>
        /// <param name="path"></param>
        /// <param name="account"></param>
        /// <param name="content"></param>
        /// <param name="isWriteLog"></param>
        /// <returns></returns>
        static async Task<string> ExcutePayPostAsync(string path, JdaPayAccount account, string content, bool isWriteLog = true)
        {
            //时间戳
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            //拼接待签名字符串
            var signDigest = $"secretKey={account.SecretKey}&timestamp={timestamp}&path={path}&body={content}";
            //获取签名   
            string signature = MakeSign(signDigest, Encoding.UTF8);
            //拼接请求地址
            string requestUrl = JdAggregateDomainUrl + path;
            var response = await JdHttpUtil.PostAsyncWithHeader(signature, account.Accesskey, requestUrl, timestamp, isWriteLog, content);
            return response;
        }

        static async Task<string> ExcutePostAsyncByKey(string path, string secretKey,string accesskey, string content, bool isWriteLog = true)
        {
            //时间戳
            var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            //拼接待签名字符串
            var signDigest = $"secretKey={secretKey}&timestamp={timestamp}&path={path}&body={content}";
            //获取签名   
            string signature = MakeSign(signDigest, Encoding.UTF8);
            //拼接请求地址
            string requestUrl = JdAggregateDomainUrl + path;
            var response = await JdHttpUtil.PostAsyncWithHeader(signature, accesskey, requestUrl, timestamp, isWriteLog, content);
            return response;
        }


        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="content"></param>
        /// <param name="encode"></param>
        /// <param name=""></param>
        /// <returns></returns>
        private static string MakeSign(string content, Encoding encode)
        {
            try
            {
                SHA1 sha1 = new SHA1CryptoServiceProvider();//创建SHA1对象
                byte[] bytes_in = encode.GetBytes(content);//将待加密字符串转为byte类型
                byte[] bytes_out = sha1.ComputeHash(bytes_in);//Hash运算
                sha1.Dispose();//释放当前实例使用的所有资源
                string result = BitConverter.ToString(bytes_out);//将运算结果转为string类型
                result = result.Replace("-", "");
                return result.ToUpper();
            }
            catch (Exception ex)
            {
                throw new Exception("SHA1加密出错：" + ex.Message);
            }
        }

    }
}
