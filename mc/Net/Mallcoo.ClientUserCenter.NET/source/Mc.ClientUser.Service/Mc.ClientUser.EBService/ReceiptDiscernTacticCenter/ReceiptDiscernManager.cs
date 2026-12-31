using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRM;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter
{
    using ResponseModel = ClientUser.Service.ContractModel.ResponseModel;
    public class ReceiptDiscernManager
    {
        #region
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static EventBusTaskLogRepo eventBusTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskLogRepo>();
            }
        }
        private static ReceiptDiscernResultRepo receiptDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptDiscernResultRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            var res = new ResponseModel();

            var posTicketBonus = await posTicketBonusRepo.GetAsync(t => t.ID == ebTask.RefID);
            if (posTicketBonus == null)
            {
                res.Code = -1;
                res.Message = "未找到对应的PosTicketBonus数据";
                return res;
            }

            try
            {
                var bonusPhoto = posTicketBonus.PosTicketPhotoList.FirstOrDefault();
                if (string.IsNullOrEmpty(bonusPhoto))
                {
                    return res;
                }

                var imgFolder = ConfigurationManager.AppSettings["DynamicImgFolder"];
                var photo = imgFolder + "/" + bonusPhoto;
                photo = ImageUtility.GetPhotoByUrl(photo, 1500, 1, Mc.ClientUser.Util.PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
                var discernService = await Mc.ClientUser.Business.DiscernServiceContext.GetDiscernService(ebTask.MallID);
                //var discernService = await DiscernServiceContext.GetDiscernService(ebTask.MallID);
                var response = await discernService.GetRecognizeReceipt(new MVip.Contract.Param.RecognizeReceiptParam() { MallID = ebTask.MallID, ImageData = photo, TraceId = posTicketBonus.ReceiptSerialNo });
                if (response.Code == 1)
                {
                    if (response.Data.code == 200)
                    {
                        if (response.Data.result != null)
                        {
                            var ocrList = new List<OcrDataList>();
                            var ocrObjectList = new List<OcrObjectDataList>();
                            double wholeConfidence = 0;
                            if (double.TryParse(response.Data.result.WholeConfidence, out wholeConfidence))
                            {

                            }
                            double receiptTemplateConfidence = 0;
                            if (double.TryParse(response.Data.result.ReceiptTemplateConfidence, out receiptTemplateConfidence))
                            {

                            }
                            ReceiptDiscernResult rdEntity = new ReceiptDiscernResult()
                            {
                                MallID = posTicketBonus.MallID,
                                RefID = posTicketBonus.ID,
                                ImageAngle = response.Data.result.image_angle,
                                RotatedImageWidth = response.Data.result.rotated_image_width,
                                RotatedImageHeight = response.Data.result.rotated_image_height,
                                TemplateNumber = response.Data.result.TemplateNumber,
                                WholeConfidence = wholeConfidence,
                                ReceiptTemplateConfidence = receiptTemplateConfidence,
                                TemplateType = response.Data.result.TemplateType,
                                Reason = response.Data.result.Reason,
                                PicScore = response.Data.result.PicScore,
                                StopType = response.Data.result.StopType,
                                HasMall = response.Data.result.HasMall
                                //OcrDataList = ModelConverter.ConvertObject<List<MVip.Contract.Model.OcrDataList>, List<OcrDataList>>(response.Data.result.ocr_data_list)
                            };
                            if (response.Data.result.ocr_data_list != null && response.Data.result.ocr_data_list.Count > 0)
                            {
                                foreach (var t in response.Data.result.ocr_data_list)
                                {
                                    var ocrEntity = new OcrDataList()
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
                                            shop = await shopRepo.GetAsync(x => x.ID == shopID && x.MallID == posTicketBonus.MallID && x.Status == Mall.Enum.Status.Normal);
                                        }
                                        if (shop == null && !string.IsNullOrWhiteSpace(t.Code))
                                        {
                                            shop = await shopRepo.GetAsync(x => x.MallID == posTicketBonus.MallID && x.ShopCode == t.Code && x.Status == Mall.Enum.Status.Normal);
                                        }

                                        if (shop != null)
                                        {
                                            ocrEntity.Value = shop.Name;
                                        }
                                    }

                                    ocrList.Add(ocrEntity);
                                }
                                //response.Data.result.ocr_data_list.ForEach(t => ocrList.Add(new OcrDataList()
                                //{
                                //    Confidence = t.confidence,
                                //    Description = t.description,
                                //    Key = t.key,
                                //    Position = t.position,
                                //    Value = Regex.Replace(t.value, "[\"\'\\\\/\b\f\n\r\t]", ""),
                                //    Code = t.Code,
                                //    RefID=t.RefID
                                //}));
                            }

                            if (response.Data.result.ocr_object_data_list != null && response.Data.result.ocr_object_data_list.Count > 0)
                            {
                                foreach (var item in response.Data.result.ocr_object_data_list)
                                {
                                    List<Value> valueList = new List<Value>();
                                    item.value.ForEach(t => valueList.Add(new Value()
                                    {
                                        Amount = t.amount,
                                        Data = !string.IsNullOrWhiteSpace(t.data) ? Regex.Replace(t.data, "[\"\'\\\\/\b\f\n\r\t]", "") : "",
                                        Price = t.price
                                    }));

                                    ocrObjectList.Add(new OcrObjectDataList() { ObjectKey = item.object_key, Value = valueList });
                                }
                                //response.Data.result.ocr_object_data_list.ForEach(t => ocrObjectList.Add(new OcrObjectDataList()
                                //{
                                //    ObjectKey = t.object_key,
                                //    Value = ModelConverter.ConvertObject<List<MVip.Contract.Model.Value>, List<Value>>(t.value)
                                //}));
                            }

                            rdEntity.OcrDataList = ocrList;
                            rdEntity.OcrObjectDataList = ocrObjectList;
                            rdEntity.ImageUrl = bonusPhoto;
                            rdEntity.ReceiptSerialNo = posTicketBonus.ReceiptSerialNo;
                            await receiptDiscernResultRepo.InsertAsync(rdEntity);
                            ///设置派单
                            await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.IsApportion, true));
                        }
                    }
                    else
                    {
                        //修改任务数据
                        if (ebTask.RunNumber >= 2)
                        {
                            ///设置派单
                            await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.IsApportion, true));
                        }

                        res.Code = response.Data.code;
                        res.Message = response.Data.message;
                    }

                }
                else if (response.Code == 2)
                {
                    ///设置派单
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.IsApportion, true));
                    ebTask.RunNumber = 2;
                    res.Code = response.Data.code;
                    res.Message = response.Data.message;
                }
                else
                {
                    //修改任务数据
                    if (ebTask.RunNumber >= 2)
                    {
                        ///设置派单
                        await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.IsApportion, true));
                    }

                    res.Code = response.Code;
                    res.Message = response.Message;
                }

            }
            catch (Exception ex)
            {
                //修改任务数据
                if (ebTask.RunNumber >= 2)
                {
                    ///设置派单
                    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.IsApportion, true));
                }

                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
            }

            return res;
        }
    }
}
