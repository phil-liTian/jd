using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.PointServiceimplement
{
    /// <summary>
    /// 扫码积分抽象类
    /// </summary>
    public abstract class ABSPointService
    {
        public virtual async Task<ContractModel.ResponseModel<PointResponseModel>> PosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            IntendParametersReturn intendParametersReturn;
            try
            {
                request.card = cardInfo;
                intendParametersReturn = await intendParameters(request);
            }
            catch (PointException ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }
            // 校验消费时间的有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                if (intendParametersReturn.tradeTime.AddDays(day) < DateTime.Now)
                {
                    response.Code = 0;
                    response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    return response;
                }
            }

            var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest
            {
                Amount = intendParametersReturn.amt,
                MallID = request.MallID,
                OpreateUserID = cardInfo.UID,
                UserID = cardInfo.UID,
                TradeTime = intendParametersReturn.tradeTime,
                TradeSerialNo = intendParametersReturn.transaction_id,
                ShopCode = intendParametersReturn.shopCode,
                ShopID = intendParametersReturn.shopId,
                Channel = 4,
                IsComplate = true,
                
                DeviceID = intendParametersReturn.pos_id,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
            };
            if (!string.IsNullOrEmpty(intendParametersReturn.other))
            {
                consumeRequest.Other = intendParametersReturn.other;
            }
            if (!string.IsNullOrEmpty(intendParametersReturn.scan_remark))
            {
                consumeRequest.Desc = intendParametersReturn.scan_remark;
            }

            // 扫码积分（走用户中心）
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
            if (bonusRel.Code == 1)
            {
                response.Data = new PointResponseModel
                {
                    Bonus = bonusRel.Data.Bonus,
                    CurrentBonus = bonusRel.Data.CurBonus
                };
            }
            else if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
            }
            else if (bonusRel.Code == 7)
            {
                response.Code = 0;
                response.Message = bonusRel.Message;
            }
            else
            {
                response.Code = 0;
                response.Message = bonusRel.Message;
            }
            return response;
        }

        protected abstract Task<IntendParametersReturn> intendParameters(PointRequest request);

        public virtual DateTime CreateTradeTime(string timeStr)
        {
            if (timeStr.Length != 14)
            {
                throw new PointException("时间转换错误");
            }
            var years = timeStr.Substring(0, 4);
            var month = timeStr.Substring(4, 2);
            var day = timeStr.Substring(6, 2);
            var h = timeStr.Substring(8, 2);
            var m = timeStr.Substring(10, 2);
            var s = timeStr.Substring(12, 2);
            return DateTime.Parse($"{years}-{month}-{day} {h}:{m}:{s}");
        }
        protected async Task<string> key(long mallid, string key, string defaultVal = "")
        {
            var ExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallid,
                ConfigKey = key
            });
            if (ExtentionConfig.Code == 1 && ExtentionConfig.Data != null)
            {
                return ExtentionConfig.Data.ConfigValue;
            }
            return defaultVal;
        }
    }
}
