using Mc.Mall.Service.ContractModel;
using Mc.Park.Service.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.BI.ContractModel;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Dict;
using WuYue.BI.Service.MP;

namespace WuYue.BI.Api.Controllers.MP
{
    /// <summary>
    /// 基础信息
    /// </summary>
    [RoutePrefix("api/mall")]
    public class MallController : BaseApiController
    {
        /// <summary>
        /// 商场列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("malllist")]
        public async Task<GetMallListResponse> GetMallList()
        {
            List<long> mallIds = new List<long>();
            if (CMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                mallIds = ShowMallIDList;
                if (mallIds == null || mallIds.Count == 0)
                {
                    return new GetMallListResponse() { Code = 0, Message = "无商场信息" };
                }
            }

            return Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mc.Mall.Service.ContractModel.GetMallListRequest
            {
                MallIDList = mallIds,
                PageSize = 5000,
                PageIndex = 1,
            });
        }

        /// <summary>
        /// 车场列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("parklist")]
        public async Task<GetParkListResponse> GetParkList(ParkListRequest request)
        {
            return await Mc.Park.Client.APIClient.GetInstance.GetParkListAsync(new Mc.Park.Service.ContractModel.GetParkListRequest
            {
                MallID = request.MallID
            });
        }

        /// <summary>
        /// 基础数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("kvlist")]
        public BaseKVResponse GetKVList(BaseKVRequest request)
        {
            if (BaseDataDict.AllDataDict.ContainsKey(request.KvType))
            {
                var enumType = BaseDataDict.AllDataDict[request.KvType];
                return new BaseKVResponse
                {
                    Data = EnumExpand.EnumToDictionary(enumType)
                };
            }
            return new BaseKVResponse
            {
                Data = new Dictionary<int, string>()
            };
        }

        [HttpPost]
        [Route("userinfo")]
        public UserInfoResponse GetUserInfo()
        {
            return new UserInfoResponse()
            {
                Data = new UserInfoModel()
                {
                    UserName = CMSUser.NickName
                }
            };
        }
    }
}
