using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.YuYuan;
using Mc.Custom.Entity.YuYuan;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 豫园
    /// </summary>
    public class YuYuanService
    {
        private static MLong_CustomRepostory<XiaoDianMember> xiaoDianMemberRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XiaoDianMember>>();

        private static MLong_CustomRepostory<XiaoDianDevice> xiaoDianDeviceRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XiaoDianDevice>>();
        /// <summary>
        /// 绑定小电用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> BindXiaoDianMember(MQOpenOrBindingMallCardRequest request)
        {
            var bindingData = request.Data;
            if (bindingData.BusinessSourceID == 20002 && !bindingData.IsBindCard)
            { //表示充电宝注册用户且不是绑卡用户
                if (!string.IsNullOrEmpty(bindingData.BusinessSourceData))
                {
                    //解析参数
                    try
                    {
                        var shopName = "";
                        var businessData = Newtonsoft.Json.JsonConvert.DeserializeObject<BusinessSourceDataModel>((System.Web.HttpUtility.UrlDecode(bindingData.BusinessSourceData)));
                        if (businessData.ShopID > 0 && !string.IsNullOrEmpty(businessData.DeviceID))
                        {//判断是否有商户id和DeviceID
                            //获取商户名称
                            var shopRes = await xiaoDianDeviceRepostory.GetAsync(x => x.DeviceId == businessData.DeviceID && x.ShopId == businessData.ShopID && !x.IsDel);
                            if (shopRes!=null) {
                                shopName = shopRes.ShopName;
                            }
                            await xiaoDianMemberRepostory.InsertAsync(new XiaoDianMember()
                            {
                                MallID = bindingData.MallID,
                                ShopId = businessData.ShopID,
                                DeviceId = businessData.DeviceID,
                                UserId = bindingData.UID,
                                ShopName= shopName,
                                CardNo = bindingData.CardNo,
                                Mobile = bindingData.Mobile,
                                OpenCardTime = bindingData.ApplyTime.Value,
                                CreateTime=DateTime.Now,
                                UpdateTime=DateTime.Now,
                                IsDel=false
                            });
                            //打标签
                            var extentionConfigRes =await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                            {
                                MallID= bindingData.MallID,
                                ConfigKey= "XiaoDian_Member_TagID"
                            });
                            if (extentionConfigRes.Code == 1)
                            {
                                try
                                {
                                    var addTagResult=Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMemberTag(new AddMemberTagRequest()
                                    {
                                        MallID = bindingData.MallID,
                                        Mobile = bindingData.Mobile,
                                        MemberTagIDList = new List<long>() { long.Parse(extentionConfigRes.Data.ConfigValue) }
                                    });
                                    if (addTagResult.Code!=1) 
                                    {
                                        return new MQOpenOrBindingMallCardResponse()
                                        {
                                            Code = 0,
                                            Message = $"绑定小电用户打标签失败：{addTagResult.Message}"
                                        };
                                    }
                                }
                                catch (Exception ex)
                                {
                                    return new MQOpenOrBindingMallCardResponse()
                                    {
                                        Code = 0,
                                        Message = $"绑定小电用户打标签失败：{ex?.Message ?? ""}"
                                    };
                                }
                            }
                            else {
                                return new MQOpenOrBindingMallCardResponse()
                                {
                                    Code = 0,
                                    Message = $"绑定小电获取标签失败：{extentionConfigRes.Message}"
                                };
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        return new MQOpenOrBindingMallCardResponse()
                        {
                            Code = 0,
                            Message = $"绑定小电用户失败：{ex?.Message ?? ""}"
                        };
                    }
                }
            }
            return new MQOpenOrBindingMallCardResponse();
        }
    }
}
