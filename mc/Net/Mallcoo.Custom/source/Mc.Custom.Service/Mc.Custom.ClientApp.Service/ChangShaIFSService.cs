using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ChangShaIFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class ChangShaIFSService:BaseBusiness
    {
        public async Task<ResponseModel<ChangShaIFSResponse>> GetConfig(ChangShaIFSRequest request)
        {
            try
            {
                var Tconfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    ConfigKey = request.configKey,
                    MallID = request.Mallid
                });
                if (Tconfig.Code == 1 && Tconfig.Data != null)
                {
                    var json = Tconfig.Data.ConfigValue;
                    ChangShaIFSResponse changShaIFSResponse = new ChangShaIFSResponse();
                    changShaIFSResponse.changShaIFSConigs = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ChangShaIFSConig>>(json);
                    return new ResponseModel<ChangShaIFSResponse>()
                    {
                        Code = 1,
                        Data = changShaIFSResponse
                    };
                }
                return new ResponseModel<ChangShaIFSResponse>()
                {
                    Code = 0,
                    Message = Tconfig.Message
                };
            }
            catch(Exception ex)
            {
                return new ResponseModel<ChangShaIFSResponse>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResponseModel<List<ChangShaIFSConigCardLevel>>> GetConfigCardLevel(ChangShaIFSRequest request)
        {
            try
            {
                var Tconfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    ConfigKey = request.configKey,
                    MallID = request.Mallid
                });
                if (Tconfig.Code == 1 && Tconfig.Data != null)
                {
                    var json = Tconfig.Data.ConfigValue;
                    List<ChangShaIFSConigCardLevel> result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ChangShaIFSConigCardLevel>>(json);
                    return new ResponseModel<List<ChangShaIFSConigCardLevel>>()
                    {
                        Code = 1,
                        Data = result
                    };
                }
                return new ResponseModel<List<ChangShaIFSConigCardLevel>>()
                {
                    Code = 0,
                    Message = Tconfig.Message
                };
            }
            catch (Exception ex)
            {

                return new ResponseModel<List<ChangShaIFSConigCardLevel>>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }
    }
}
