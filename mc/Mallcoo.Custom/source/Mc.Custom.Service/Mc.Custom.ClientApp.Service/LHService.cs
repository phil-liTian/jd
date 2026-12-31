using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;



namespace Mc.Custom.ClientApp.Service
{
    public class LHService
    {
        //龙湖卡等级
        public async Task<LHCardLevelModelResponse> GetLHMembAccomplishment(LHCardLevelRequest request)
        {

            //var card = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest
            //{
            //    MallID = request.MallID
            //});

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMembAccomplishment",
                Args = new List<string> { request.CheckMemberKey }
            })).ConfigureAwait(false);

            if (member.Code == -1)
                return new LHCardLevelModelResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new LHCardLevelModelResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<LHCardLevelModel>(member.Data);

            return new LHCardLevelModelResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }


        //龙湖获取会员车牌信息
        public async Task<LHMemberByCardNoModelResponse> GetLHMemberByCardNo(LHMemberByCardNoRequest request)
        {

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryUser(new QueryMemberParam
            {
                MallID = request.MallID,
                QueryType = MVip.Code.Enum.QueryType.Mobile,
                Query = request.Mobile,
            })).ConfigureAwait(false);

            return new LHMemberByCardNoModelResponse { Code = result.Code, Data = result.Data, Message = result.Message };

        }


        //龙湖绑定车牌
        public async Task<LHModifyMemberPlateNumberModelResponse> GetLHModifyMemberPlateNumber(LHMemberByCardNoRequest request)
        {

            var para = new { CheckMemberType = 3, CheckMemberKey = request.Mobile, CarNo = request.CarNo };

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "ModifyMemberPlateNumber",
                Args = new List<string> { para.ToJson() }
            })).ConfigureAwait(false);


            if (member.Code == -1)
                return new LHModifyMemberPlateNumberModelResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new LHModifyMemberPlateNumberModelResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<LHModifyMemberPlateNumberModel>(member.Data);

            return new LHModifyMemberPlateNumberModelResponse { Code = 1, Data = bindResObj, Message = member.Message };

        }


        /// <summary>
        /// 校验用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<bool>> CheckMember(CustomCheckMemberRequest request)
        {

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest
            {
                MallID = request.MallID,
                ISRealBonus = false,
                UID = request.UID
            });
            if (userRes.Code != 1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }

            if (string.IsNullOrEmpty(userRes.Data.WXOPenID))
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "用户已冻结或不存在"
                };
            }

            var openID = userRes.Data.WXOPenID;
            var qValue = cardRes.Data.RefID;
            string clientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var param = new Dictionary<string, string>() {
                    {"CheckMemberType",request.QueryType.ToString()},
                    {"CheckMemberKey",qValue},
                    {"ClientSystemTime",clientSystemTime},
                    {"OpenID",openID },
                    {"OpenIDType","1" }};

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "CheckMember",
                Args = new List<string> { JsonConvert.SerializeObject(param) }
            })).ConfigureAwait(false);

            if (member.Code == -1)
                return new ContractModel.ResponseModel<bool> { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel<bool> { Code = member.Code, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };


            return new ContractModel.ResponseModel<bool> { Code = 1, Message = member.Message };

        }

        public async Task<ContractModel.ResponseModel<string>> GetChinaEBIUrlData(GetChinaEBIUrlDataRequest request)
        {
            var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1)
            {
                return new ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "用户已冻结或不存在"
                };
            }

            var memberJson = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetMemberByMobileNewDY",
                Args = new List<string> { user.Data.Mobile }
            })).ConfigureAwait(false);

            if (memberJson.Code != (int)CodeEnum.Success)
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.Error, Message = memberJson.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : memberJson.Message };
            var member = JsonConvert.DeserializeObject<MemberInfoNewDY>(memberJson.Data);

            if (string.IsNullOrWhiteSpace(member.DYmemberNo))
            {
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.Error, Message = "会员信息不正确" };
            }

            #region 电银加密及签名
            //获取扩展配置里的证书
            var exConfigChinaEBICert = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "LH_ChinaEBICert"
            });
            if (exConfigChinaEBICert.Code != 1)
            {
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.ConfigIsError, Message = "未配置此功能", Data = "电银CA未配置" };
            }
            string[] configValueChinaEBICert = exConfigChinaEBICert.Data.ConfigValue.Split(',');
            if (configValueChinaEBICert.Length != 2)
            {
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.ConfigIsError, Message = "此功能配置错误", Data = "电银CA配置错误" };
            }
            var exConfigCFCACert = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "LH_CFCACert"
            });
            if (exConfigCFCACert.Code != 1)
            {
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.ConfigIsError, Message = "未配置此功能", Data = "CFCA未配置" };
            }
            string[] configValueCFCACert = exConfigCFCACert.Data.ConfigValue.Split(',');
            if (configValueCFCACert.Length != 3)
            {
                return new ContractModel.ResponseModel<string> { Code = (int)CodeEnum.ConfigIsError, Message = "此功能配置错误", Data = "CFCA配置错误" };
            }
            string systemID = configValueCFCACert[2];
            //得到证书
            System.Security.Cryptography.X509Certificates.X509Certificate2 chinaEBICert = new System.Security.Cryptography.X509Certificates.X509Certificate2(Convert.FromBase64String(configValueChinaEBICert[0]), configValueChinaEBICert[1]);
            System.Security.Cryptography.X509Certificates.X509Certificate2 cfCACert = new System.Security.Cryptography.X509Certificates.X509Certificate2(Convert.FromBase64String(configValueCFCACert[0]), configValueCFCACert[1], System.Security.Cryptography.X509Certificates.X509KeyStorageFlags.Exportable);

            string chinaEBIParam = BuildChinaEBIParam(user.Data.Mobile, member.MemberID, member.DYmemberNo);
            //string chinaEBIParam = BuildChinaEBIParam("18620127971", "1935024", "1010001217162");

            string encryptStr = ChinaEBIEncrypt(chinaEBIParam, chinaEBICert);
            //var decryptStr = ChinaEBIDecrypt(encryptStr, cfCACert);
            string sign = ChinaEBISign(chinaEBIParam, cfCACert);
            //var isValid = ChinaEBIValidSign(chinaEBIParam, sign, cfCACert);
            #endregion

            return new ContractModel.ResponseModel<string>()
            {
                Data = $"Encrypt={encryptStr}&sign={sign}&system_id={systemID}"
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mblNo">手机号</param>
        /// <param name="longforNo">龙湖会员号</param>
        /// <param name="usrNo">电银用户号</param>
        /// <returns></returns>
        private string BuildChinaEBIParam(string mblNo, string longforNo, string usrNo)
        {
            StringBuilder salt = new StringBuilder(DateTime.Now.ToString("yyyyMMdd"));
            Random r = new Random();
            for (int i = 0; i < 6; i++)
            {
                salt.Append(r.Next(10) + "");
            }

            return $"mblNo={mblNo}&longforNo={longforNo}&usrNo={usrNo}&salt={salt.ToString()}";
        }
        /// <summary>
        /// 电银加密
        /// </summary>
        /// <param name="data"></param>
        /// <param name="X509Cert"></param>
        /// <returns></returns>
        private string ChinaEBIEncrypt(string data, System.Security.Cryptography.X509Certificates.X509Certificate2 X509Cert)
        {
            RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)X509Cert.PublicKey.Key;
            var encryptResult = rsa.Encrypt(Encoding.GetEncoding("ISO-8859-1").GetBytes(data), false);
            return Convert.ToBase64String(encryptResult);
        }
        /// <summary>
        /// 电银解密
        /// </summary>
        /// <param name="data"></param>
        /// <param name="X509Cert"></param>
        /// <returns></returns>
        private string ChinaEBIDecrypt(string data, System.Security.Cryptography.X509Certificates.X509Certificate2 X509Cert)
        {
            RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)X509Cert.PrivateKey;
            var encryptResult = rsa.Decrypt(Convert.FromBase64String(data), false);
            return Encoding.UTF8.GetString(encryptResult);
        }

        //龙湖CFCA签名
        private string ChinaEBISign(string data, System.Security.Cryptography.X509Certificates.X509Certificate2 X509Cert)
        {
            //RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)X509Cert.PrivateKey;
            var rsaSign = new RSACryptoServiceProvider();
            rsaSign.FromXmlString(X509Cert.PrivateKey.ToXmlString(true));
            var datas = Encoding.UTF8.GetBytes(data);
            var signResult = rsaSign.SignData(datas, CryptoConfig.MapNameToOID("SHA256"));
            return Convert.ToBase64String(signResult);
        }

        //龙湖CFCA签名验证
        private bool ChinaEBIValidSign(string data, string signData, System.Security.Cryptography.X509Certificates.X509Certificate2 X509Cert)
        {
            //RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)X509Cert.PrivateKey;
            RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)X509Cert.PublicKey.Key;
            var datas = Encoding.UTF8.GetBytes(data);
            var sign = Convert.FromBase64String(signData);
            return rsa.VerifyData(datas, CryptoConfig.MapNameToOID("SHA256"), sign);
        }

    }
}
