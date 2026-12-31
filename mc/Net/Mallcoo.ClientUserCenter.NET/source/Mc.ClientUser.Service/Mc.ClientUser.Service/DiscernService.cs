using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 识别服务-小票
    /// </summary>
    public static class DiscernService
    {
        #region 仓储
        private static MallRepo mallrepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static UserReceiptDiscernRepo userReceiptDiscernRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptDiscernRepo>();
            }
        }
        private static AIReceiptVerifyBusiness _aiReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }

        private static string imgFolder = ConfigurationManager.AppSettings["DynamicImgFolder"];

        #endregion


        /// <summary>
        /// 小票识别接口
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public static async Task<ReceiptDiscernResponse> ReceiptDiscern(ReceiptDiscernRequest requset)
        {
            ReceiptDiscernResponse res = new ReceiptDiscernResponse();
            res.Data = new ReceiptDiscernCModel();
            if (string.IsNullOrEmpty(requset.ImageUrl) || requset.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var rvConfig = await _aiReceiptVerifyBusiness.GetReceiptVerifyConfig(requset.MallID);
            if (rvConfig == null || !rvConfig.IsOpenInvoiceDiscern)
            {
                res.Data.DiscernState = 3;
                return res;
            }

            #region 小票识别
            var receiptSerialNo = Guid.NewGuid().ToString();
            var photo = requset.ImageUrl;

            if (!requset.ImageUrl.StartsWith(imgFolder))
            {
                photo = imgFolder + "/" + requset.ImageUrl;
            }
            photo = ImageUtility.GetPhotoByUrl(photo, 1500, 1, Mc.ClientUser.Util.PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
            //var photo = imgFolder + "/" + requset.ImageUrl;
            //photo = ImageUtility.GetPhotoByUrl(photo, 1500, 1, Mc.ClientUser.Util.PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
            MVip.Contract.Model.ApiResult<MVip.Contract.Model.RecognizeReceiptModel> response = null;
            try
            {
                //调用第三方小票识别接口
                var discernService = await DiscernServiceContext.GetDiscernService(requset.MallID);
                response = await discernService.GetRecognizeReceipt(new MVip.Contract.Param.RecognizeReceiptParam() { MallID = requset.MallID, ImageData = photo, TraceId = receiptSerialNo });
            }
            catch
            {
                //异常
                response = null;
            }

            if (response == null || response.Code != 1)
            {
                //识别失败
                res.Data.DiscernState = 9;
                return res;
            }

            if (response.Data == null || response.Data.code != 200 || response.Data.result == null)
            {
                //识别失败
                res.Data.DiscernState = 9;
                return res;
            }

            var ocrList = new List<Entity.OcrDataList>();
            var ocrObjectList = new List<Entity.OcrObjectDataList>();
            UserReceiptDiscern rdEntity = new UserReceiptDiscern()
            {
                MallID = requset.MallID,
                ImageAngle = response.Data.result.image_angle,
                RotatedImageWidth = response.Data.result.rotated_image_width,
                RotatedImageHeight = response.Data.result.rotated_image_height,
                TemplateNumber = response.Data.result.TemplateNumber,
                TemplateType = response.Data.result.TemplateType,
                Reason = response.Data.result.Reason,
                PicScore = response.Data.result.PicScore,
                StopType = response.Data.result.StopType,
                HasMall = response.Data.result.HasMall
            };
            double wconf = 0;
            double rtconf = 0;
            double.TryParse(response.Data.result.WholeConfidence, out wconf);
            double.TryParse(response.Data.result.ReceiptTemplateConfidence, out rtconf);
            rdEntity.WholeConfidence = wconf;
            rdEntity.ReceiptTemplateConfidence = rtconf;
            rdEntity.ReceiptSerialNo = receiptSerialNo;
            //AI票据类型
            var templateType = response.Data.result.TemplateType;
            //AI返回不可积分类型集合
            var stopTypeList = response.Data.result.StopType.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

            if (response.Data.result.ocr_data_list?.Count > 0)
            {
                foreach (var t in response.Data.result.ocr_data_list)
                {
                    var ocrEntity = new Entity.OcrDataList()
                    {
                        Confidence = t.confidence,
                        Description = t.description,
                        Key = t.key,
                        Position = t.position,
                        Value = !string.IsNullOrWhiteSpace(t.value) ? Regex.Replace(t.value, "[\"\'\\\\/\b\f\n\r\t]", "") : "",
                        Code = t.Code,
                        RefID = t.RefID
                    };

                    //识别到商户装换为本系统的商户信息
                    if (t.key == "shop")
                    {
                        long shopID;
                        Mc.Mall.Entity.Shop shop = null;
                        if (!string.IsNullOrWhiteSpace(t.RefID) && long.TryParse(t.RefID, out shopID))
                        {
                            shop = await shopRepo.GetAsync(x => x.ID == shopID && x.MallID == requset.MallID && x.Status == Mall.Enum.Status.Normal);
                        }
                        if (shop == null && !string.IsNullOrWhiteSpace(t.Code))
                        {
                            shop = await shopRepo.GetAsync(x => x.MallID == requset.MallID && x.ShopCode == t.Code && x.Status == Mall.Enum.Status.Normal);
                        }

                        if (shop != null)
                        {
                            ocrEntity.Value = shop.Name;
                        }
                    }

                    ocrList.Add(ocrEntity);

                }
            }

            if (response.Data.result.ocr_object_data_list?.Count > 0)
            {
                foreach (var item in response.Data.result.ocr_object_data_list)
                {
                    List<Entity.Value> valueList = new List<Entity.Value>();
                    item.value.ForEach(t => valueList.Add(new Entity.Value()
                    {
                        Amount = t.amount,
                        Data = !string.IsNullOrWhiteSpace(t.data) ? Regex.Replace(t.data, "[\"\'\\\\/\b\f\n\r\t]", "") : "",
                        Price = t.price
                    }));

                    ocrObjectList.Add(new Entity.OcrObjectDataList() { ObjectKey = item.object_key, Value = valueList });
                }
            }
            rdEntity.OcrDataList = ocrList;
            rdEntity.OcrObjectDataList = ocrObjectList;
            //生成checkcode
            //rdEntity.CheckCode = string.Format("{0}{1}{2}", requset.MallID, DateTime.Now.Ticks, Mc.ClientUser.Util.Common.GenerationRandomNums(10));
            //校验码改为MallID+GUID(解决之前同一商场下并发调用生成相同CheckCode问题)
            rdEntity.CheckCode = string.Format("{0}{1}", requset.MallID, receiptSerialNo.Replace("-", ""));
            rdEntity.ImageUrl = requset.ImageUrl;
            rdEntity.DiscernState = res.Data.DiscernState;
            rdEntity.ReceiptOrigin = requset.ReceiptOrigin;
            await userReceiptDiscernRepo.InsertAsync(rdEntity);
            res.Data = Mc.ClientUser.Util.ModelConverter.ConvertObject<UserReceiptDiscern, ReceiptDiscernCModel>(rdEntity);
            #endregion

            return res;
        }

    }
}
