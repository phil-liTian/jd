using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.Common;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 合乐城
    /// </summary>
    public class HLCService
    {
        public async Task<HLCResponse> UpdateMember(HLCUpdateMemberRequest request)
        {
            var result = new HLCResponse();

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            if (cardRes.Code != (int)CodeEnum.Success)
            {
                return new HLCResponse { Code = cardRes.Code, Message = cardRes.Message };
            }

            var citys = request.City.Split(' ');
            var cityObj = "";
            if (request.CityCodes.Length > 0)
            {
                var cityCodes = request.CityCodes.Split(',').Select(o => long.Parse(o)).ToArray();
                cityObj = JsonConvert.SerializeObject(new { ProvinceID = cityCodes[0], CityID = cityCodes[1], DistrictsID = cityCodes[2], Province = citys[0], City = citys[1], Districts = citys[2] });
            }
            //有卡 更新 卡等级，更新用户资料
            var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
            {
                UserInfo = $"{{\"IDNum\":\"{request.IDNum}\" ,\"ProvincialAreas\":{cityObj},\"Address\":\"{request.Address}\"}}",
                UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                {
                    MallID = request.MallID,
                    ID = request.UID,
                    BusinessSourceData = request.BusinessSourceData,
                    BusinessSourceID = request.BusinessSourceID
                }
            };

            var updateUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
            if (updateUser.Code != 1)
            {
                return new HLCResponse { Code = updateUser.Code, Message = updateUser.Message };
            }

            //MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
            //{
            //    UserInfo = $"{{\"IDNum\":\"{request.IDNum}\" ,\"ProvincialAreas\":{cityObj},\"Address\":\"{request.Address}\"}}",
            //    MallCardPostCModel = new MallCardPostCModel()
            //    {
            //        MallID = request.MallID,
            //        UID = request.UID,
            //        DataSource = Mall.Enum.DataSource.Web
            //    }
            //};
            ////更新用户会员信息
            //var postMallCardResult = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);


            //会员卡升级为对应卡
            var updateRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest()
            {
                MallID = request.MallID,
                UID = request.UID,
                UpdateDic = new Dictionary<string, string>() { { "MemberCardConfigID", request.MemberCardConfigID } }
            });
            result.Code = updateRes.Code;
            result.Message = updateRes.Message;

            if (updateRes.Code == 1)
            {
                result.Code = 1;
                result.Message = "联名授权成功";
            }
            return result;


            //var memberModel = new UpdateMemberModel();
            //memberModel.id_no = request.IDNum;
            //memberModel.telephone = request.Mobile;
            //memberModel.certificate_type = "1";
            //memberModel.address = request.Address;
            //if (request.City.Length > 0)
            //{
            //    var cityCodes = request.CityCodes.Split(',').Select(o => long.Parse(o)).ToArray();
            //    var citys = request.City.Split(' ');
            //    memberModel.province = citys[0];// cityCodes[0].ToString();
            //    memberModel.city = citys[1];// cityCodes[1].ToString();
            //    memberModel.zone = citys[2];// cityCodes[2].ToString();
            //}

            //var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            //{
            //    MallID = request.MallID,
            //    Method = "UpdateMember",
            //    Args = new List<string> { memberModel.ToJson() }
            //})).ConfigureAwait(false);

            //if (member.Code != 1)
            //    return new HLCResponse { Code = 0, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };


            #region 更新 CRM 用户信息 及 升级卡

            #endregion

        }
    }
}
