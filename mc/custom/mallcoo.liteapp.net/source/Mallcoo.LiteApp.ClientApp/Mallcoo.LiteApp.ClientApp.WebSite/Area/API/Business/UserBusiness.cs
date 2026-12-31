using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mc.Mall.Code;
using Mc.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using UserServiceModel = Mc.ClientUser.Service.ContractModel;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API.Business
{
    public class UserBusiness
    {
        /// <summary>
        /// 获取第三方会员卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallCardThirdResponse> GetUserCardThirdList(UserServiceModel.MallCardThirdGetRequest request)
        {
            MallCardThirdResponse result = new MallCardThirdResponse();
            result.Data = new MallCardThirdCModel();
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserCardThirdListAsync(request);

            if (res.Code == CodeEnum.Success.GetValue())
            {
                if (res.Data != null && res.Data.Count > 0)
                {
                    var list = res.Data;
                    List<Dictionary<string, string>> ovList = new List<Dictionary<string, string>>();
                    List<ThirdCardInfo> cardList = new List<ThirdCardInfo>();
                    for (int i = 0; i < res.Data.Count; i++)
                    {
                        var ov = new Dictionary<string, string>();
                        var cardNo = list[i].CardNO;
                        var cardTitle = list[i].CardTitle;
                        var cardPhoto = list[i].CardPhoto;
                        var userName = list[i].UserName;
                        var mobi = list[i].Mobile;

                        cardList.Add(ModelConverter.ConvertObject<UserServiceModel.MallCardThirdCModel, ThirdCardInfo>(list[i]));

                        ov.Add("RefID", list[i].RefID);
                        ov.Add("CardNo", cardNo);
                        ov.Add("UserName", userName);
                        ov.Add("Mobile", mobi);
                        ovList.Add(ov);

                    }
                    result.Data.ThirdCardList = cardList;
                    result.Data.OVList = JsonConvert.SerializeObject(ovList);
                }
            }
            else
            {
                result.Code = res.Code;
                result.Message = res.Message;
            }
            return result;
        }
    }
}