using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.API.HostCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mallcoo.ClientUser.WebApi.RiskCenter
{
    /// <summary>
    /// 风控中心的Exception
    /// </summary>
    public class RiskCenterException : Exception
    {
        public RiskCenterException()
        {

        }
        public RiskCenterException(int code, string message,string openId)
        {
            this.Code = code;
            this.Message = message;

            if (!string.IsNullOrEmpty(openId))
            {
                try
                {
                    string signId = AesOpenIdUtil.FromDecrypt(openId).EncryptID;

                    if (this.RiskCheckDto == null)
                    {
                        this.RiskCheckDto = new RiskCheckDto();
                    }
                    this.RiskCheckDto.OpenID = openId;
                    this.RiskCheckDto.SignID = signId;
                }
                catch (Exception ex) { }
                
            }
        }

        public RiskCenterException(int code, string message, RiskCheckDto riskCheckDto, string openId)
        {
            this.Code = code;
            this.Message = message;
            this.RiskCheckDto = riskCheckDto;

            if (!string.IsNullOrEmpty(openId))
            {
                try
                {
                    string signId = AesOpenIdUtil.FromDecrypt(openId).EncryptID;

                    if (this.RiskCheckDto == null)
                    {
                        this.RiskCheckDto = new RiskCheckDto();
                    }
                    this.RiskCheckDto.OpenID = openId;
                    this.RiskCheckDto.SignID = signId;
                }catch (Exception ex) { }
            }
        }

        public int Code { get; set; }

        public string Message { get; set; }

        public RiskCheckDto RiskCheckDto { get; set; }

    }
}
