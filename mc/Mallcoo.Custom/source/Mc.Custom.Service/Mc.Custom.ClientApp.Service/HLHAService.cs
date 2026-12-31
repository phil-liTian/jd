using Mallcoo.Core.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.QROpenMallCard;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HLHA;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using Mc.MVip.Contract.Model;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class HLHAService
    {
        /// <summary>
        /// 二维码开卡配置
        /// </summary>
        private string QROpenMallCard_CardTypeConfigKey = "QROpenMallCard_CardType";

        private static QROpenMallCardInfoRepo qrOpenMallCardInfoRepo => RepositoryContainer.Resolve<QROpenMallCardInfoRepo>();

        public async Task<ContractModel.ResponseModel> OpenUserCheckPwd(dynamic request)
        {
            //验证密码
            var pwdConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "HLHA_OpenMallcard_PWD",
            });
            if (pwdConfig.Code != 1 || pwdConfig.Data.ConfigValue != request.Pwd.ToString())
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "验证不通过",
                };
            }
            return new ContractModel.ResponseModel() { Code = 1 };
        }

        
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> OpenMallCard(OpenMallCardRequest request)
        {
            //验证密码
            var pwdConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "HLHA_OpenMallcard_PWD",
            });
            if (pwdConfig.Code != 1 || pwdConfig.Data.ConfigValue != request.Pwd)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "验证不通过",
                };
            }

            var card = await qrOpenMallCardInfoRepo.GetAsync(o => o.MallID == request.MallID && o.CardNo == request.CardNo && o.IsUse == false);
            //验证有效性
            if (card == null || string.IsNullOrEmpty(card.CardNo))
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = "卡号不存在或已被使用" };
            }
            ////验证是否过期
            //if (card.IsUse == true)
            //{
            //    return new ContractModel.ResponseModel() { Code = 2, Message = "已使用" };
            //}
            //return new ContractModel.ResponseModel();
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (user.Code != 1)
            {
                return new ContractModel.ResponseModel() { Code = user.Code, Message = user.Message };
            }

            ////获取卡级配置
            //var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            //{
            //    MallID = request.MallID,
            //    ConfigKey = QROpenMallCard_CardTypeConfigKey
            //});
            //if (configResult.Code != 1)
            //{
            //    return new ContractModel.ResponseModel() { Code = 0, Message = "未配置扫码开卡" };
            //}
            //string[] configValues = configResult.Data.ConfigValue.Split(',');
            //if (configValues.Length != 2)
            //{
            //    return new ContractModel.ResponseModel() { Code = 0, Message = "扫码开卡配置错误" };
            //}
            //long cardTypeID = 0;
            //long.TryParse(configValues[0], out cardTypeID);
            //if (cardTypeID == 0)
            //{
            //    return new ContractModel.ResponseModel() { Code = 0, Message = "扫码开卡配置错误" };
            //}

            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new CreateMallCardForOpenRequest()
            {
                MallID = request.MallID,
                CardNo = card.CardNo,
                MemberCardConfigID = card.CardTypeID,
                DataSource = request.DataSource,
                Mobile = user.Data.Mobile,
                UserInfo = $"{{\"UserID\":{request.UID},\"UserName\":\"{request.UserName}\",\"Gender\":{request.Gender},\"Birthday\":\"{request.Birthday}\"}}",
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData
            });
            if (res.Code == 1)
            {
                //更新二维码信息
                await qrOpenMallCardInfoRepo.UseOne(request.MallID, card.ID, request.UID, user.Data.Mobile);
            }
            return new ContractModel.ResponseModel() { Code = res.Code, Message = res.Message };
        }

        /// <summary>
        /// 车位查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<List<ParkingLotModel>>> ParkingLotList(BaseMallIdRequest request)
        {
            var redis_key = "ParkingLot:List_" + request.Mallid;
            var ret = await RedisServiceClient.CacheInstance.GetAsync<List<ParkingLotModel>>(redis_key);
            if(ret !=null && ret.Count>0)
            {
                return new ContractModel.ResponseModel<List<ParkingLotModel>>
                {
                    Data = ret
                };
            }

            var lotsDatas = "1,4,2,3";
            // 要查询的车场数
            var lots_config =  await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest { 
                MallID = request.Mallid,
                ConfigKey = "ParkingLot_Count"
            });
            if(lots_config.Code == 1 && lots_config.Data != null)
            {
                lotsDatas = lots_config.Data.ConfigValue;
            }
            var lotsCounts = lotsDatas.Split(',');
            var tasks = new List<Task<ApiResult<HttpReturn>>>();
            foreach (var lotsCount in lotsCounts)
            {
                tasks.Add(MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.Mallid,
                    Method = "GetParkingLot",
                    Args = new List<string> { lotsCount }
                }));
            }
            await Task.WhenAll(tasks);
            ret = new List<ParkingLotModel>();
            for (int i = 0; i < tasks.Count; i++)
            {
                var result = tasks[i].Result;
                try
                {
                    var obj = result.Data.Response.GetJsonString("Model").ToObject<ParkingLotResultModel>();
                    if (obj != null)
                    {
                        ret.Add(new ParkingLotModel
                        {
                            ID = obj.ID,
                            ParkingName = obj.Name,
                            Remain = obj.LotFree,
                            Total = obj.LotCount,
                        });
                    }
                }
                catch { }
            }
            if (ret != null && ret.Count > 0)
            {
                await RedisServiceClient.CacheInstance.SetAsync<List<ParkingLotModel>>(redis_key,ret,TimeSpan.FromMinutes(1));
            }
            return new ContractModel.ResponseModel<List<ParkingLotModel>>
            {
                Data = ret
            };
        }
    }



    
}
