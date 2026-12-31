using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using ApiCModel = Mc.ClientUser.API.ContractModel;
using MallServiceModel = Mc.Mall.Service.ContractModel;

namespace Mc.ClientUser.API.Business
{
    /// <summary>
    /// 会员卡配置
    /// </summary>
    public class MallCardSettingBusiness
    {
        private static MallConfigRepo mcRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        /// <summary>
        /// 获取该商场的会员卡配置
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<ApiCModel.MallCardSettingResponse> Get(long MallID)
        {
            ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
            result.Data = new ApiCModel.MallCardSettingCModel();

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = MallID,
            };
            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }
            var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);
            resMCS.IsBindCard = response.Data.IsBingCard;

            var resMC = await mcRepo.GetAsync(x => x.MallID == MallID);
            if (resMC != null)
            {
                //判断是否是集团商场，如果是集团商场，则IsWXCreateUser必须为false
                if (resMC.IsGroup)
                {
                    resMCS.IsWXCreatUser = false;
                }
                //判断是否支持国际手机号
                if (resMC.IsInternationalMobileNumber)
                {
                    resMCS.IsInternationalMobileNumber = resMC.IsInternationalMobileNumber;
                    //resMCS.InternationalMobileCodeList = resMC.InternationalMobileIDList;
                }
            }

            result.Data = resMCS;

            //是否需要图形验证码
            MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
            {
                MallID = MallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                result.Data.IsRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
            }

            return result;
        }

        /// <summary>
        /// 获取该商场的会员卡配置
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<ApiCModel.MallCardSettingResponse> GetForMember(long MallID)
        {
            ApiCModel.MallCardSettingResponse result = new ApiCModel.MallCardSettingResponse();
            result.Data = new ApiCModel.MallCardSettingCModel();

            MallCardSettingGetRequest reqMCS = new MallCardSettingGetRequest()
            {
                MallID = MallID,
            };
            MallCardSettingResponse response = await Service.Client.APIClient.GetInstance.GetMallCardSettingAsync(reqMCS);

            //判断是否有会员卡配置项
            if (response.Code != CodeEnum.Success.GetValue())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }
            var resMCS = ModelConverter.ConvertObject<MallCardSettingCModel, ApiCModel.MallCardSettingCModel>(response.Data);

            if (resMCS == null)
            {
                return result;
            }
            resMCS.BindCardFieldsList = ModelConverter.ConvertObject<List<MallCardFieldsSettingCModel>, List<ApiCModel.MallCardFieldsSettingCModel>>(response.Data.MustFieldsList);
            resMCS.IsBindCard = response.Data.IsBingCard;
            var cardList = resMCS.RequiredFieldsList.FindAll(x => x.IsCard == true);
            if (cardList == null)
            {
                cardList = new List<ApiCModel.MallCardFieldsSettingCModel>();
            }
            var memberList = resMCS.ProfileFieldsList.FindAll(x => x.IsCard == true);
            if (memberList != null && memberList.Count > 0)
            {
                foreach (var member in memberList)
                {
                    cardList.Add(member);
                }
            }
            if (cardList != null && cardList.Count > 0)
            {
                cardList = _GetCardFieldsList(cardList, resMCS.MallCardOptionsList);
            }
            resMCS.RequiredFieldsList = cardList;

            //绑卡字段
            var bindCardList = resMCS.BindCardFieldsList;
            if (bindCardList != null && bindCardList.Count > 0)
            {
                bindCardList = _GetCardFieldsList(bindCardList, resMCS.MallCardOptionsList);
            }

            result.Data = resMCS;

            //是否需要图形验证码
            MallServiceModel.GetMallConfigRequest reqMallConfig = new MallServiceModel.GetMallConfigRequest()
            {
                MallID = MallID
            };
            var resMallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(reqMallConfig);
            if (resMallConfig.Code == CodeEnum.Success.GetValue())
            {
                result.Data.IsRegVerifiCode = resMallConfig.Data.IsRegVerifiCode;
            }

            return result;
        }


        private List<ApiCModel.MallCardFieldsSettingCModel> _GetCardFieldsList(List<ApiCModel.MallCardFieldsSettingCModel> cardList, List<ApiCModel.MallCardOptionsCModel> mallCardOptionsList)
        {
            if (cardList != null && cardList.Count > 0)
            {
                for (int i = 0; i < cardList.Count; i++)
                {
                    //显示是否必填
                    if (cardList[i].IsMust)
                    {
                        cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder) + "(必填)";
                    }
                    else
                    {
                        cardList[i].PlaceHolder = (string.IsNullOrWhiteSpace(cardList[i].PlaceHolder) ? cardList[i].Desc : cardList[i].PlaceHolder);
                    }

                    var mallcardOptions = mallCardOptionsList.Find(x => x.Name == cardList[i].Name);
                    if (mallcardOptions != null)
                    {
                        var optionList = new List<ApiCModel.OptionsRelationsCModel>();
                        foreach (var item in mallcardOptions.OptionsRelations)
                        {
                            ApiCModel.OptionsRelationsCModel model = new ContractModel.OptionsRelationsCModel()
                            {
                                ID = item.Key,
                                Name = item.Value
                            };
                            optionList.Add(model);
                        }
                        cardList[i].OptionsRelationsCModel = optionList;
                    }
                }
            }
            return cardList;
        }
    }
}
