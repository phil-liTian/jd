using Mc.Custom.ClientApp.Repository.XC;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using Mc.Custom.ClientApp.Service.Util;
using Mc.Custom.Code;
using Mc.Custom.Entity;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Senparc.NeuChar.NeuralSystems;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{

    /// <summary>
    /// 聚龙湾
    /// </summary>
    public class JuLongWanService : BaseBusiness
    {
        PreExitRecordRepo preExitRecordRepo => RepositoryContainer.Resolve<PreExitRecordRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> JuLongWanPlateCaptureNotification(PreExitNotifyRequest request)
        {

            //logger.LogInformation($"请求体JSON: {jsonBody}");

            // ========== 反序列化请求体 ==========
            var requestBody = JsonConvert.DeserializeObject<PreExitNotifyBody>(request.Body);
            if (requestBody == null)
            {
                //logger.LogError("[]请求体反序列化失败");
                return new ContractModel.ResponseModel<string>()
                {
                    Code = 0,
                    Message = "请求体解析失败"
                };
            }

            //logger.LogInformation($"[]请求参数: parkId={requestBody.parkId}, carNo={requestBody.carNo}, inouttype={requestBody.inouttype}, eventtime={requestBody.eventtime}");

            // ========== 5. 参数校验 ==========
            if (string.IsNullOrEmpty(requestBody.parkId) ||
                string.IsNullOrEmpty(requestBody.carNo) ||
                string.IsNullOrEmpty(requestBody.eventtime))
            {
                //logger.LogError("[]必填参数缺失");
                return new ContractModel.ResponseModel<string>()
                {
                    Code = 0,
                    Message = "必填参数缺失"
                };
            }

            string plateNo = (requestBody.carNo ?? "").Replace("-", "");

            // ========== 6. 根据 inouttype 判断入场/出场 ==========
            if (requestBody.inouttype == 0)
            {
                // 预入场
                //logger.LogInformation($"[]预入场通知: 车牌={plateNo}, 时间={requestBody.eventtime}, 通道={requestBody.entranceid}");
                return new ContractModel.ResponseModel<string>()
                {
                    Code = 1,
                    Message = "成功"
                };
            }
            else if (requestBody.inouttype == 1)
            {
                // 预出场
                //logger.LogInformation($"[]预出场通知: 车牌={plateNo}, 时间={requestBody.eventtime}, 通道={requestBody.entranceid}");

                //入库
                var record = new PreExitRecord
                {
                    ParkID = requestBody.parkId,
                    OrderID = requestBody.orderid,
                    EntranceID = requestBody.entranceid,
                    InOutType = requestBody.inouttype,
                    CarNo = plateNo,
                    CarType = requestBody.cartype,
                    VoucherNo = requestBody.voucherno,
                    VoucherType = requestBody.vouchertype,
                    EventTime = DateTime.TryParseExact(requestBody.eventtime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var eventTime) ? eventTime : DateTime.Now,
                    CreateTime = DateTime.Now
                };
                await preExitRecordRepo.InsertAsync(record);
            }
            else
            {
                //logger.LogError($"[]未知的出入类型: inouttype={requestBody.inouttype}");
                return new ContractModel.ResponseModel<string>()
                {
                    Code = 1,
                    Message = $"未知的出入类型: {requestBody.inouttype}"
                };
            }

            //logger.LogInformation($"[]预{(requestBody.inouttype == 0 ? "入" : "出")}场通知处理成功: 车牌={plateNo}");
            return new ContractModel.ResponseModel<string>()
            {
                Code = 1,
                Message = "成功"
            };
        }

        /// <summary>
        /// E8 Post接口签名算法
        /// 文档规范：
        /// 第1步：将JSON数据按key升序排列拼接 key1=value1&amp;key2=value2&amp;timestamp={timestamp}
        ///        (只拼接基本类型：string/number/bool，忽略复杂类型对象)
        /// 第2步：将url + 第1步结果
        /// 第3步：转大写
        /// 第4步：拼接secret
        /// 第5步：MD5
        /// 第6步：转大写
        /// </summary>
        private static string CalculateE8Sign(string jsonBody, string url, string timestamp, string secret)
        {
            // 第1步：解析JSON并按key排序拼接基本类型值
            var jObject = JObject.Parse(jsonBody);
            var sortedParams = new SortedDictionary<string, string>(StringComparer.Ordinal);

            foreach (var property in jObject.Properties())
            {
                var token = property.Value;
                // 只拼接基本类型：string/number/bool，忽略复杂类型对象
                if (token.Type == JTokenType.String ||
                    token.Type == JTokenType.Integer ||
                    token.Type == JTokenType.Float ||
                    token.Type == JTokenType.Boolean)
                {
                    sortedParams[property.Name] = token.ToString();
                }
            }

            // 拼接 key=value 并追加 timestamp
            var paramString = string.Join("&", sortedParams.Select(kv => $"{kv.Key}={kv.Value}"));
            paramString += $"&timestamp={timestamp}";

            // 第2步：将url + 参数
            var step2 = url + paramString;

            // 第3步：转大写
            var step3 = step2.ToUpper();

            // 第4步：拼接secret
            var step4 = step3 + secret;

            // 第5步+第6步：MD5 并 大写 (EncryptHelper.MD5String 已返回大写hex)
            var sign = EncryptHelper.MD5String(step4);

            return sign;
        }

    }
}
