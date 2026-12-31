using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BJSKP;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mallcoo.Core.Util;
using Mc.Custom.Code;
using Mc.Custom.Entity;
using Mc.Custom.ClientApp.Repository;
using MongoDB.Repository;
using Mc.Custom.ClientApp.Service.ContractModel.FXDC;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using System.Security.Cryptography;

namespace Mc.Custom.ClientApp.Service
{
    public class FXDCService
    {
        #region 缤果会员
        public static async Task<JudgeMemberResponse> JudgeMember(JudgeMemberRequest request)
        {
            var result = new JudgeMemberResponse() { };
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                result.Code = 0;
                result.Message = mallcard.Message;
                return result;
            };
            string mobile = mallcard.Data.Mobile;
            string sign = BinGuoPrarmsMD5(new Dictionary<string, string> { { "mobile", mobile } });
            var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(request.MallID, "JudgeMember", new List<string>() { mobile, sign })).ConfigureAwait(false);
            if (response.m == 1)
            {
                var responseModel = JsonConvert.DeserializeObject<JudgeMemberData>(response.d.Response);
                result.Data = responseModel;
                result.Message = responseModel.msg;
            }
            return result;
        }

        public static async Task<JudgeMemberResponse> AddMember(JudgeMemberRequest request)
        {
            var result = new JudgeMemberResponse() { };
            var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true
            });
            if (mallcard.Code != 1 || mallcard.Data == null)
            {
                result.Code = 0;
                result.Message = mallcard.Message;
                return result;
            };
            string mobile = mallcard.Data.Mobile;
            string sign = BinGuoPrarmsMD5(new Dictionary<string, string> { { "mobile", mobile } });
            var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(request.MallID, "AddMember", new List<string>() { mobile, sign })).ConfigureAwait(false);
            if (response.m == 1)
            {
                var responseModel = JsonConvert.DeserializeObject<JudgeMemberData>(response.d.Response);
                result.Data = responseModel;
                result.Message = responseModel.msg;
            }
            return result;
        }


        //缤果参数签名
        private static string BinGuoPrarmsMD5(Dictionary<string, string> args)
        {
            string str = "";
            if (args.Count > 0)
            {
                var arrs = args.Select(o => o.Key + ":" + o.Value).ToArray();
                str = string.Join("&", arrs);
            }
            if (!string.IsNullOrWhiteSpace(str))
            {
                var md5 = new MD5CryptoServiceProvider();
                var bytes = Encoding.Default.GetBytes(str);
                var md5Bytes = md5.ComputeHash(bytes);
                var md5Bit = BitConverter.ToString(md5Bytes);
                return md5Bit.Replace("-", "").ToLower();
            }
            return "";
        }

        #endregion

        #region 有叻会员

        public static async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request)
        {
            var sex = "";
            if (request.Gender.HasValue)
            {
                switch (request.Gender)
                {
                    case Mall.Enum.GenderType.Male: sex = "男"; break;
                    case Mall.Enum.GenderType.Female: sex = "女"; break;
                }
            }
            var response = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(
                new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "YLMemberAdd",
                    Args = new List<string>() {
                        "",
                        request.Mobile,
                        request.UserName,
                        sex,
                        request.Birthday,
                        "",
                        "1"
                    }
                })).ConfigureAwait(false);
            if (response.Code == 1)
            {
                return new MQOpenOrBindingMallCardResponse();
            }
            return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = response.Message };
        }

        #endregion
    }
}
