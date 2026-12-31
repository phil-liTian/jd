using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.DianZiYan;
using Mc.Custom.Entity.DianZiYan;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 电子烟
    /// </summary>
    public class ElectronicCigaretteService
    {
        private static MLong_CustomRepostory<ECShopCustomerServiceConfig> ecConfig => RepositoryContainer.Resolve<MLong_CustomRepostory<ECShopCustomerServiceConfig>>();
        private static MLong_CustomRepostory<ECShopSendNewsLog> ecLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ECShopSendNewsLog>>();


        #region 电子烟
        /// <summary>
        /// 上传 图片
        /// </summary>
        /// <returns></returns>
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UploadForeverImage(ECigaretteConfigRequest request)
        {
            var result = new ContractModel.ResponseModel();
            if (request.MallID <= 0 || request.ShopID <= 0 || string.IsNullOrEmpty(request.Photo) || string.IsNullOrEmpty(request.ShopName))
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }

            // 上传新素材 获取 mediaID 
            var wxRes = Mc.OPService.Client.APIClient.GetInstance.UploadForeverMedia(new OPService.ContractModel.UploadForeverMediaRequest
            {
                MallID = request.MallID,
                FileURL = request.Photo
            });
            if (wxRes.Code != OPService.Code.CodeEnum.Success)
            {
                result.Code = (int)wxRes.Code;
                result.Message = wxRes.Message;
                return result;
            }
            if (wxRes.Data == null || string.IsNullOrWhiteSpace(wxRes.Data.MediaID))
            {
                result.Code = 0;
                result.Message = "上传失败";
                return result;
            }
            var mediaId = wxRes.Data.MediaID;
            var photoConfig = await ecConfig.GetAsync(x => x.ShopID == request.ShopID && x.MallID == request.MallID);

            if (photoConfig == null)
            {
                //暂无数据 新增
                var config = new ECShopCustomerServiceConfig()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    ShopName = request.ShopName,
                    Photo = request.Photo,
                    CreateTime = DateTime.Now,
                    Creator = request.Creator,
                    CreatorID = request.CreatorID,
                    MediaID = mediaId
                };
                await ecConfig.InsertAsync(config);

                result.Code = 1;
                result.Message = "上传成功";
                return result;

            }

            // 已有配置 更新
            photoConfig.ShopName = request.ShopName;
            photoConfig.Photo = request.Photo;
            photoConfig.MediaID = mediaId;
            photoConfig.UpdateTime = DateTime.Now;
            photoConfig.UpdatorID = request.CreatorID;
            photoConfig.Updator = request.Creator;

            await ecConfig.UpdateOneAsync(x => x.ID == photoConfig.ID, photoConfig);

            result.Code = 1;
            result.Message = "上传成功";
            return result;


        }


        /// <summary>
        /// 查询商场商户客服图片
        /// </summary>
        /// <returns></returns>
        public static async Task<ECShopListResponse> GetShopList(ECigaretteShopListRequest request)
        {
            var result = new ECShopListResponse();
            if (request.MallID <= 0)
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }
            var listData = new List<ECShopModel>();
            //查询全场商户
            var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopPageListAsync(new Mall.Service.ContractModel.GetShopPageListRequest()
            {
                MallID = request.MallID,
                Keyword = request.Key,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
            });

            if (shopListRes.Code != 1 || shopListRes.Data == null || shopListRes.Data.Count <= 0)
            {
                result.Code = 0;
                result.Message = shopListRes.Message;
                return result;
            }

            var filter = MLong_CustomRepostory<ECShopCustomerServiceConfig>.Filter.Where(e => e.MallID == request.MallID && !string.IsNullOrEmpty(e.Photo) && !string.IsNullOrEmpty(e.MediaID));
            if (!string.IsNullOrEmpty(request.Key))
            {
                filter = MLong_CustomRepostory<ECShopCustomerServiceConfig>.Filter.And(filter, MLong_CustomRepostory<ECShopCustomerServiceConfig>.Filter.Where(o => o.ShopName.Contains(request.Key)));
            }
            var shopList = await ecConfig.GetListAsync(filter);

            foreach (var shopItem in shopListRes.Data)
            {
                ECShopModel shopModel = new ECShopModel()
                {
                    ShopID = shopItem.ShopID,
                    ShopName = shopItem.ShopName,
                };
                if (shopList != null && shopList.Count > 0)
                {
                    var shop = shopList.Where(x => x.ShopID == shopItem.ShopID).FirstOrDefault();
                    if (shop != null)
                    {
                        shopModel.Photo = shop.Photo;
                        shopModel.MediaID = shop.MediaID;
                    }
                }
                listData.Add(shopModel);
            }

            result.Code = 1;
            result.Data = listData;
            return result;

        }





        /// <summary>
        /// 定制消息发送
        /// </summary>
        /// <returns></returns>
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendCustomNews(SendCustomNewsRequest request)
        {
            var result = new ContractModel.ResponseModel();
            if (request.MallID <= 0 || string.IsNullOrEmpty(request.OpenID))
            {
                result.Code = 0;
                result.Message = "参数错误";
                return result;
            }

            //var privateKey = "EleCiG";
            ////待加密字符串（顺序必须一致，大小写必须相同）
            //var encryptString = "{mallid:" + request.MallID + ",openid:" + request.OpenID + ",privateKey:" + privateKey + "}";
            ////生成[签名字符串](使用MD516位加密)
            //var sign = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(encryptString);

            //if (sign != request.Sign)
            //{
            //    result.Code = 0;
            //    result.Message = "验证参数错误";
            //    return result;
            //}

            new Task(async () =>
            {

                var ecLog = new ECShopSendNewsLog()
                {
                    MallID = request.MallID,
                    OpenID = request.OpenID,
                    CreateTime = DateTime.Now,
                    ErrorMethod = "LoginForThirdAsync"
                };

                try
                {
                    //查UID
                    var uidRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThirdAsync(new ClientUser.Service.ContractModel.LoginForThirdRequest
                    {
                        MallID = request.MallID,
                        OpenID = request.OpenID,
                        SNSType = Mall.Enum.SNSType.WeiXin
                    });
                    ecLog.ErrorCode = uidRes.Code;
                    ecLog.ErrorMessage = uidRes.Message;
                    if (uidRes.Code == 1 && uidRes.Data != null)
                    {
                        ecLog.UserID = uidRes.Data.UID;
                        //查标签
                        var memberTag = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
                        {
                            MallID = 1,
                            Method = "GetUserTags",
                            Args = new List<string> { request.MallID.ToString(), uidRes.Data.UID.ToString(), "false" }

                        })).ConfigureAwait(false);
                        ecLog.ErrorMethod = "GetUserTags";
                        ecLog.ErrorCode = memberTag.Code;
                        ecLog.ErrorMessage = memberTag.Message;

                        if (memberTag.Code == 1 && memberTag.Data != null && memberTag.Data.IsSuccess == true)
                        {
                            ecLog.UserTags = memberTag.Data.Response;
                            //跟据标签查商户

                            var tagResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ContractModel.XTD.XTDUserTag>(memberTag.Data.Response);
                            if (tagResObj.status == 1 && tagResObj.tags.Count > 0)
                            {
                                var tagList = tagResObj.tags.Where(x => x.tag_name.Contains("买单交易首个店铺：")).ToList();
                                if (tagList.Count > 0)
                                {
                                    //查到标签，找图片
                                    string shopTag = tagList[0].tag_name.Split('：')[1];
                                    ecLog.TagShop = shopTag;

                                    var mediaModel = await ecConfig.GetAsync(x => x.MallID == request.MallID && x.ShopName == shopTag && x.MediaID != null);
                                    if (mediaModel != null && !string.IsNullOrEmpty(mediaModel.MediaID))
                                    {
                                        ecLog.MediaID = mediaModel.MediaID;
                                    }
                                }
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(ecLog.MediaID))
                    {
                        //未查到标签，随记发图片
                        var mediaModel = await ecConfig.GetListAsync(x => x.MallID == request.MallID && x.MediaID != null);
                        if (mediaModel == null || mediaModel.Count <= 0)
                        {
                            ecLog.ErrorCode = 0;
                            ecLog.ErrorMessage = "未查到商户客服图片";
                            await ecLogRepository.InsertAsync(ecLog);
                            return;
                        }
                        Random random = new Random();
                        var mediaIndex = random.Next(0, mediaModel.Count);
                        ecLog.MediaID = mediaModel[mediaIndex].MediaID;
                    }

                    ecLog.ErrorMethod = "SendCustomMessageAsync";

                    #region 发消息
                    // 发图片
                    var sendImage = OPService.Client.APIClient.GetInstance.SendCustomMessage(new OPService.ContractModel.SendCustomMessageRequest
                    {
                        MallID = request.MallID,
                        OpenID = request.OpenID,
                        Type = OPService.ContractModel.ResponseMsgType.Image,
                        MediaID = ecLog.MediaID
                    });

                    if (sendImage.Code != OPService.Code.CodeEnum.Success)
                    {
                        ecLog.ErrorCode = (int)sendImage.Code;
                        ecLog.ErrorMessage = sendImage.Message;
                        await ecLogRepository.InsertAsync(ecLog);
                        return;
                    }
                    //发文字
                    var sendText = OPService.Client.APIClient.GetInstance.SendText(new OPService.ContractModel.SendTextRequest
                    {
                        MallID = request.MallID,
                        OpenID = request.OpenID,
                        Content = "长按识别上方名片，添加您的专属客服经理"
                    });

                    if (sendText.Code != OPService.Code.CodeEnum.Success)
                    {
                        ecLog.ErrorCode = (int)sendText.Code;
                        ecLog.ErrorMessage = sendText.Message;
                        await ecLogRepository.InsertAsync(ecLog);
                        return;
                    }
                    #endregion
                    ecLog.ErrorCode = 1;
                    ecLog.ErrorMessage = "发消息成功";
                    await ecLogRepository.InsertAsync(ecLog);
                    return;
                }
                catch (Exception ex)
                {
                    ecLog.ErrorMessage = ex.StackTrace;
                    await ecLogRepository.InsertAsync(ecLog);
                    return;
                }



            }).Start();


            result.Code = 1;
            result.Message = "成功";
            return result;

        }

        #endregion



    }
}
