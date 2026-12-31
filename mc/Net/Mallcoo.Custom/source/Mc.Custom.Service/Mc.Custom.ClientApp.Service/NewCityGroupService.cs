using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class NewCityGroupService
    {
        private static readonly string _NewCityCinemaCode = "NewCity_CinemaCode";
        private static readonly string _NewCityPublicKey = "NewCity_PublicKey";
        private static readonly string _NewCityPrivateKey = "NewCity_PrivateKey";

        /// <summary>
        /// 新城集团--星轶影院会员同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID,
                });

                if (user.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse()
                    {
                        Code = user.Code,
                        Message = user.Message,
                    };
                }

                string _cinemaCode = "51015991", _publickey = "7b1fd35910d1434c9b8683be469b6916", _privatekey = "b363cb9ef8a7b4eddf2ba56c99916248";
                var CinemaCodeConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.Data.MallID,
                    ConfigKey = _NewCityCinemaCode
                });
                if (CinemaCodeConfig.Code == 1 && CinemaCodeConfig.Data != null)
                {
                    _cinemaCode = CinemaCodeConfig.Data.ConfigValue;
                }
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest()
                {
                    MallID = 10710
                });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data.Any())
                {
                    if (mallExtentionConfig.Data.FirstOrDefault(f => f.ConfigKey.Equals(_NewCityPublicKey)) != null)
                    {
                        _publickey = mallExtentionConfig.Data.FirstOrDefault(f => f.ConfigKey.Equals(_NewCityPublicKey)).ConfigValue;
                    }
                    if (mallExtentionConfig.Data.FirstOrDefault(f => f.ConfigKey.Equals(_NewCityPrivateKey)) != null)
                    {
                        _privatekey = mallExtentionConfig.Data.FirstOrDefault(f => f.ConfigKey.Equals(_NewCityPrivateKey)).ConfigValue;
                    }
                }

                var _timestamp = ((DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000).ToString();
                var data = new
                {
                    request = new
                    {
                        head = new
                        {
                            public_key = _publickey,
                            secret_key = DesUtil.MD5EncryptTo32(DesUtil.MD5EncryptTo32(_publickey + _privatekey).ToLower() + _timestamp).ToLower(),
                            timestamp = _timestamp
                        }
                    }
                };
                var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ThirdMembersSynchronize",
                    Args = new List<string>()
                    {
                      data.ToJson(),
                      _cinemaCode,
                      request.Data.Mobile
                    }
                })).ConfigureAwait(false);
                return new MQOpenOrBindingMallCardResponse() { Code = response.Code, Message = response.Message };

            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }
    }
}
