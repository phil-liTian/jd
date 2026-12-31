using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness
{
    /// <summary>
    /// 
    /// </summary>
    public class ECommerceAddressChangeService
    {
        private static string AppKey => "shoppingmall";

        /// <summary>
        /// 重庆大都会电商地址同步
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> ECAddressChange_CQDDH(ECommerceAddressChangeModel model)
        {
            try
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = 10000,
                    ConfigKey = "ECAddressChange_MallIDS"
                });
                if (mallExtention.Code == 1)
                {
                    var mallIds = mallExtention.Data.ConfigValue.ToJsonObject<List<long>>();
                    foreach (var item in mallIds)
                    {
                        long userID = 0;
                        var request = new ShoppingMall.ContractModel.ShoppingService.UserInfo.UserAddressGetOneByIDRequest()
                        {
                            UserAddressID = model.UserAddressID,
                            Timestamp = DateTime.UtcNow.ToString()
                        };
                        request.Sign = SignRequest(request, AppKey);
                        var response = ShoppingMall.Service.Client.APIClient.GetInstance.UserAddress_GetOneByID(request);
                        if (response.Code == 1)
                        {
                            userID = response.Data.UID;
                        }
                        if (userID != 0)
                        {
                            var req = new ShoppingMall.ContractModel.ShoppingService.UserInfo.UserAddressGetListByUIDRequest()
                            {
                                UID = userID,
                                Timestamp = DateTime.UtcNow.ToString()
                            };
                            req.Sign = SignRequest(req, AppKey);
                            var addressList = ShoppingMall.Service.Client.APIClient.GetInstance.UserAddress_GetListByUID(req);
                            var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                            {
                                MallID = item,
                                UserID = userID
                            });
                            if (addressList.Code == 1 && mallCard.Code == 1)
                            {
                                string address = "", address2 = "", address3 = "";
                                if (addressList.Data != null && addressList.Data.UserAddressList != null)
                                {
                                    var list = addressList.Data.UserAddressList.OrderByDescending(s => s.UpdateTime).ToList();
                                    if (list.Count >= 1)
                                    {
                                        var useraddress = list.FirstOrDefault();
                                        address = $"{useraddress.Province}{useraddress.City}{useraddress.District}{useraddress.Town}{useraddress.Address}";
                                    }
                                    if (list.Count >= 2)
                                    {
                                        var useraddress = list[1];
                                        address2 = $"{useraddress.Province}{useraddress.City}{useraddress.District}{useraddress.Town}{useraddress.Address}";
                                    }
                                    if (list.Count >= 3)
                                    {
                                        var useraddress = list[2];
                                        address3 = $"{useraddress.Province}{useraddress.City}{useraddress.District}{useraddress.Town}{useraddress.Address}";
                                    }
                                }
                                await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                                {
                                    MallID = item,
                                    Method = "UpdateMember",
                                    Args = new List<string>() { mallCard.Data.RefID, mallCard.Data.Mobile, address, address2, address3 }
                                });
                            }
                            if (addressList.Code != 1 && mallCard.Code == 1)
                            {
                                await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                                {
                                    MallID = item,
                                    Method = "UpdateMember",
                                    Args = new List<string>() { mallCard.Data.RefID, mallCard.Data.Mobile, "", "", "" }
                                });
                            }
                        }

                    }
                    return new MQNoResultResponse() { };
                }
                return new MQNoResultResponse() { Message = "无配置" };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="secret"></param>
        /// <returns></returns>
        public static string SignRequest(object request, string secret)
        {
            string plain;
            var parameters = GetParametersDictionary(request);
            return SignRequest(parameters, secret, out plain);
        }

        private static IDictionary<string, object> GetParametersDictionary(object request)
        {
            string parameters = request.ToJson();
            Dictionary<string, object> dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(parameters);
            dic.Remove("Sign");
            dic.Remove("Header");
            return dic;
        }

        private static string SignRequest(IDictionary<string, object> parameters, string secret, out string plain)
        {
            // 第一步：把字典按Key的字母顺序排序
            IDictionary<string, object> sortedParams = new SortedDictionary<string, object>(parameters, StringComparer.Ordinal);
            IEnumerator<KeyValuePair<string, object>> dem = sortedParams.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder query = new StringBuilder(secret);
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value == null ? "" : dem.Current.Value.ToString();
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    query.Append(key).Append(value);
                }
            }
            query.Append(secret);
            plain = query.ToString();
            // 第三步：使用MD5加密
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(plain));

            // 第四步：把二进制转化为大写的十六进制
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                string hex = bytes[i].ToString("X");
                if (hex.Length == 1)
                {
                    result.Append("0");
                }
                result.Append(hex);
            }

            return result.ToString();
        }
    }
}
