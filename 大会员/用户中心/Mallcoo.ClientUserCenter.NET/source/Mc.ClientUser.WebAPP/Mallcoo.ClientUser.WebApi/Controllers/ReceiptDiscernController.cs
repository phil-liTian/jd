using System.Configuration;
using System.Text.RegularExpressions;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ConfigurationManager = System.Configuration.ConfigurationManager;
using ReceiptDiscernCModel = Mc.ClientUser.Service.ContractModel.ReceiptDiscernCModel;
using ReceiptDiscernRequest = Mc.ClientUser.Service.ContractModel.ReceiptDiscernRequest;
using ReceiptDiscernResponse = Mc.ClientUser.Service.ContractModel.ReceiptDiscernResponse;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 小票识别
    /// </summary>
    public class ReceiptDiscernController : BaseApiController
    {

        private static UserReceiptDiscernRepo userReceiptDiscernRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptDiscernRepo>();
            }
        }
        private static RVMallRuleConfigRepo rVMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private static RVShopRuleConfigRepo rVShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static MallDiscernStatisticRepo mallDiscernStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallDiscernStatisticRepo>();
            }
        }
        private static UserDiscernStatisticRepo userDiscernStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserDiscernStatisticRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static RVMallQuickReplyRepo rVMallQuickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallQuickReplyRepo>();
            }
        }

        private string imgFolder = ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 旧版小票识别接口(现已不再维护)
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        //[CheckUserToken]
        [HttpPost]
        public async Task<ReceiptDiscernResponse> ReceiptDiscern(ReceiptDiscernRequest requset)
        {
            long userid = requset.UserID != 0 ? requset.UserID : UID;
            ReceiptDiscernResponse res = new ReceiptDiscernResponse();
            res.Data = new ReceiptDiscernCModel();
            List<RVMallQuickReply> replaylist = null;
            if (string.IsNullOrEmpty(requset.ImageUrl) || requset.MallID == 0 || userid == 0)
            {
                res.Code = Mc.Mall.Code.CodeEnum.ParamsError.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == requset.MallID);
            if (mallconfig == null)
            {
                res.Data.DiscernState = 7;
                CodeTemplate(res, res.Data.DiscernState, replaylist);
                return res;
            }
            else if (!mallconfig.IsOpenInvoiceDiscern || !mallconfig.IsMallcooOutSource)
            {
                res.Data.DiscernState = 7;
                CodeTemplate(res, res.Data.DiscernState, replaylist);
                return res;
            }

            var mallruleconfig = await rVMallRuleConfigRepo.GetAsync(t => t.MallID == requset.MallID && t.Status == Mall.Enum.Status.Normal);
            var malldisstatic = await mallDiscernStatisticRepo.GetAsync(t => t.MallID == requset.MallID);
            var userdisstatic = await userDiscernStatisticRepo.GetAsync(t => t.MallID == requset.MallID && t.UserID == userid);
            if (mallruleconfig == null || !mallruleconfig.IsEnable || !mallruleconfig.IsInvoiceAutomaticPass)
            {
                res.Data.DiscernState = 7;
                CodeTemplate(res, res.Data.DiscernState, replaylist);
                return res;
            }
            if (malldisstatic != null && malldisstatic.StatisticDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
            {
                if (malldisstatic.Count + 1 > 10000)
                {
                    res.Data.DiscernState = 5;
                    CodeTemplate(res, res.Data.DiscernState, replaylist);
                    return res;
                }
            }
            if (userdisstatic != null && userdisstatic.StatisticDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
            {
                if (userdisstatic.Count + 1 > 5)
                {
                    res.Data.DiscernState = 6;
                    CodeTemplate(res, res.Data.DiscernState, replaylist);
                    return res;
                }
            }
            if (malldisstatic == null)
            {
                malldisstatic = new MallDiscernStatistic() { MallID = requset.MallID, StatisticDate = DateTime.Now.Date, UpdateTime = DateTime.Now, Count = 1 };
                await mallDiscernStatisticRepo.InsertAsync(malldisstatic);
            }
            else if (malldisstatic.StatisticDate.Date != DateTime.Now.Date)
            {
                await mallDiscernStatisticRepo.UpdateOneAsync(t => t.ID == malldisstatic.ID, MallDiscernStatisticRepo.Update.Set("StatisticDate", DateTime.Now.Date).Set("Count", 1).Set("UpdateTime", DateTime.Now));
            }
            else
            {
                await mallDiscernStatisticRepo.UpdateOneAsync(t => t.ID == malldisstatic.ID, MallDiscernStatisticRepo.Update.Inc("Count", 1).Set("UpdateTime", DateTime.Now));
            }
            if (userdisstatic == null)
            {
                userdisstatic = new UserDiscernStatistic() { MallID = requset.MallID, UserID = userid, StatisticDate = DateTime.Now.Date, UpdateTime = DateTime.Now, Count = 1 };
                await userDiscernStatisticRepo.InsertAsync(userdisstatic);
            }
            else if (userdisstatic.StatisticDate.Date != DateTime.Now.Date)
            {
                await userDiscernStatisticRepo.UpdateOneAsync(t => t.ID == userdisstatic.ID, UserDiscernStatisticRepo.Update.Set("StatisticDate", DateTime.Now.Date).Set("Count", 1).Set("UpdateTime", DateTime.Now));
            }
            else
            {
                await userDiscernStatisticRepo.UpdateOneAsync(t => t.ID == userdisstatic.ID, UserDiscernStatisticRepo.Update.Inc("Count", 1).Set("UpdateTime", DateTime.Now));
            }

            var receiptSerialNo = Guid.NewGuid().ToString();
            var photo = imgFolder + "/" + requset.ImageUrl;
            photo = ImageUtility.GetPhotoByUrl(photo, 1500, 1, Mc.ClientUser.Util.PhotoResizeTypeEnum.WidthBase);
            var discernService = await DiscernServiceContext.GetDiscernService(requset.MallID);
            var response = await discernService.GetRecognizeReceipt(new MVip.Contract.Param.RecognizeReceiptParam() { MallID = requset.MallID, ImageData = photo, TraceId = receiptSerialNo });
            if (response.Code == 1)
            {
                if (response.Data.code == 200)
                {
                    if (response.Data.result != null)
                    {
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
                            //OcrDataList = ModelConverter.ConvertObject<List<MVip.Contract.Model.OcrDataList>, List<OcrDataList>>(response.Data.result.ocr_data_list)
                        };
                        double wconf = 0;
                        double rtconf = 0;
                        double.TryParse(response.Data.result.WholeConfidence, out wconf);
                        double.TryParse(response.Data.result.ReceiptTemplateConfidence, out rtconf);
                        rdEntity.WholeConfidence = wconf;
                        rdEntity.ReceiptTemplateConfidence = rtconf;
                        rdEntity.ReceiptSerialNo = receiptSerialNo;

                        if (response.Data.result.ocr_data_list != null && response.Data.result.ocr_data_list.Count > 0)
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

                                //ocrList.Add(new Entity.OcrDataList()
                                //{
                                //    Confidence = t.confidence,
                                //    Description = t.description,
                                //    Key = t.key,
                                //    Position = t.position,
                                //    Value = Regex.Replace(t.value, "[\"\'\\\\/\b\f\n\r\t]", ""),
                                //    Code = t.Code,
                                //    RefID=t.RefID
                                //});
                            }
                        }

                        if (response.Data.result.ocr_object_data_list != null && response.Data.result.ocr_object_data_list.Count > 0)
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
                        rdEntity.CheckCode = string.Format("{0}{1}{2}", requset.MallID, DateTime.Now.Ticks, Mc.ClientUser.Util.Common.GenerationRandomNums(10));
                        rdEntity.ImageUrl = requset.ImageUrl;
                        #region 置信结果检查
                        replaylist = await rVMallQuickReplyRepo.GetListAsync(t => t.MallID == requset.MallID);
                        //综合置信度
                        int synthesizeconfidence = 0;
                        bool ismoneyconok = true;
                        bool istimeconok = true;
                        bool isshopconok = true;
                        bool istemplateconok = true;
                        bool isnoconok = true;

                        CheckPTBonusIsExistRequest checkrequest = new CheckPTBonusIsExistRequest();
                        checkrequest.MallID = requset.MallID;
                        checkrequest.UID = userid;
                        //消费时间判断
                        var date = response.Data.result.ocr_data_list.Where(t => t.key == "date").FirstOrDefault();
                        if (date == null || string.IsNullOrEmpty(date.value))
                        {
                            res.Data.DiscernState = 4;
                            //return res;
                        }
                        else
                        {
                            DateTime consumedt;
                            if (DateTime.TryParse(date.value, out consumedt))
                            {
                                checkrequest.TradeTime = consumedt;
                                //if (mallruleconfig.TradeTimeConfidence != 0)
                                //{
                                double datecon = 0;
                                if (!string.IsNullOrEmpty(date.confidence) && double.TryParse(date.confidence, out datecon))
                                {
                                    istimeconok = datecon * 100 >= mallruleconfig.TradeTimeConfidence ? true : false;
                                    synthesizeconfidence += (int)(datecon * 100);
                                    if (istimeconok)
                                    {
                                        if (consumedt.AddDays((double)mallconfig.ConsumeDay) < DateTime.Now)
                                        {
                                            res.Data.DiscernState = 3;
                                        }
                                    }
                                }
                                else
                                {
                                    istimeconok = false;
                                }
                                //}
                            }
                            else
                            {
                                res.Data.DiscernState = 4;
                                //return res;
                            }
                        }
                        //消费金额判断
                        var money = response.Data.result.ocr_data_list.Where(t => t.key == "money").FirstOrDefault();
                        if (money == null || string.IsNullOrEmpty(money.value))
                        {
                            res.Data.DiscernState = 4;
                            //return res;
                        }
                        else
                        {
                            double moneydouble;
                            if (double.TryParse(money.value, out moneydouble))
                            {
                                checkrequest.Amount = moneydouble;

                                //if (mallruleconfig.AmountConfidence != 0)
                                //{
                                double datecon = 0;
                                if (!string.IsNullOrEmpty(money.confidence) && double.TryParse(money.confidence, out datecon))
                                {
                                    ismoneyconok = datecon * 100 >= mallruleconfig.AmountConfidence ? true : false;
                                    synthesizeconfidence += (int)(datecon * 100);
                                    if (ismoneyconok)
                                    {
                                        if (moneydouble >= mallruleconfig.MaxAmonut)
                                        {
                                            res.Data.DiscernState = 2;
                                            //return res;
                                        }
                                    }
                                }
                                else
                                {
                                    ismoneyconok = false;
                                }
                                //}
                            }
                            else
                            {
                                res.Data.DiscernState = 4;
                                // return res;
                            }
                        }
                        //流水号
                        var no = response.Data.result.ocr_data_list.Where(t => t.key == "no").FirstOrDefault();
                        if (no != null && !string.IsNullOrEmpty(no.value))
                        {
                            checkrequest.SerialNo = no.value;
                        }
                        //if (mallruleconfig.SerialNoConfidence != 0)
                        //{
                        //    double datecon = 0;
                        //    if (!string.IsNullOrEmpty(no.confidence) && double.TryParse(no.confidence, out datecon))
                        //    {
                        //        isnoconok = datecon * 100 >= mallruleconfig.SerialNoConfidence ? true : false;
                        //        synthesizeconfidence += (int)datecon * 100;
                        //    }
                        //    else
                        //    {
                        //        isnoconok = false;
                        //    }
                        //}
                        //商户判断
                        RVShopRuleConfig shoprule = null;
                        var shopdata = response.Data.result.ocr_data_list.Where(t => t.key == "shop").FirstOrDefault();
                        if (shopdata == null || (string.IsNullOrEmpty(shopdata.Code) && string.IsNullOrEmpty(shopdata.RefID)))
                        {
                            res.Data.DiscernState = 4;
                            //return res;
                        }
                        else
                        {
                            long shopID;
                            Mc.Mall.Entity.Shop shop = null;
                            if (long.TryParse(shopdata.RefID, out shopID))
                            {
                                shop = await shopRepo.GetAsync(s => s.MallID == requset.MallID && s.ID == shopID && s.Status == Mall.Enum.Status.Normal);
                            }
                            if (shop == null && !string.IsNullOrWhiteSpace(shopdata.Code))
                            {
                                shop = await shopRepo.GetAsync(s => s.MallID == requset.MallID && s.ShopCode == shopdata.Code && s.Status == Mall.Enum.Status.Normal);
                            }

                            if (shop == null)
                            {
                                res.Data.DiscernState = 13;
                                //return res;
                            }
                            else
                            {
                                checkrequest.ShopID = shop.ID;
                                //if (mallruleconfig.ShopConfidence != 0)
                                //{
                                double datecon = 0;
                                if (!string.IsNullOrEmpty(shopdata.confidence) && double.TryParse(shopdata.confidence, out datecon))
                                {
                                    isshopconok = datecon * 100 >= mallruleconfig.ShopConfidence ? true : false;
                                    synthesizeconfidence += (int)(datecon * 100);
                                    if (isshopconok)
                                    {
                                        shoprule = await rVShopRuleConfigRepo.GetAsync(t => t.MallID == requset.MallID && t.ShopID == shop.ID && t.Status == Mall.Enum.Status.Normal);
                                        if (shoprule == null || shoprule.IsEnable == false)
                                        {
                                            res.Data.DiscernState = 12;
                                        }
                                        //IsParticipateBonus 商户是否参与消费积分字段改为 ShopBonusType 商户积分类型字段
                                        //商户积分类型不等于 自动积分类型
                                        else if (shoprule.ShopBonusType != Enum.ShopBonusType.AutoBonus)
                                        {
                                            //商户积分类型等于"人工审核积分"与"指派商场积分" 返回状态12"商户规则未配置或不存在"
                                            if (shoprule.ShopBonusType == Enum.ShopBonusType.ArtificialAuditBonus || shoprule.ShopBonusType == Enum.ShopBonusType.AssignMallBonus)
                                            {
                                                res.Data.DiscernState = 12;
                                            }
                                            //其他类型返回状态8"商户不参与积分"
                                            else
                                            {
                                                res.Data.DiscernState = 8;
                                            }
                                        }
                                        //else if (shoprule.IsParticipateBonus == false)
                                        //{
                                        //    res.Data.DiscernState = 8;
                                        //    // return res;
                                        //}
                                    }
                                }
                                else
                                {
                                    isshopconok = false;
                                }
                                //}
                            }
                        }

                        //小票模板判断
                        var templateno = response.Data.result.TemplateNumber;
                        if (shoprule != null && shoprule.ShopNoBonusReceiptList != null && shoprule.ShopNoBonusReceiptList.Where(t => t.TemplateNumber == templateno).FirstOrDefault() != null)
                        {
                            res.Data.DiscernState = 9;
                            //return res;
                        }
                        else if (shoprule != null && shoprule.ShopCanBonusReceiptList != null && shoprule.ShopCanBonusReceiptList.Where(t => t.TemplateNumber == templateno).FirstOrDefault() != null)
                        {
                            //小票模板判断通过后验证StopType是否包含了"2"自定义不可积分情况
                            if (!string.IsNullOrWhiteSpace(response.Data.result.StopType))
                            {
                                var stopTypeList = response.Data.result.StopType.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                                if (stopTypeList?.Count > 0 && stopTypeList.Contains("2"))
                                {
                                    res.Data.DiscernState = 10;
                                }
                            }
                        }
                        else if (shoprule != null)
                        {
                            res.Data.DiscernState = 10;
                        }
                        //else if (res.Data.DiscernState != 13)
                        //{
                        //    res.Data.DiscernState = 10;
                        //    //return res;
                        //}
                        //if (mallruleconfig.ReceiptTemplateConfidence != 0)
                        //{

                        if (!string.IsNullOrEmpty(response.Data.result.ReceiptTemplateConfidence))
                        {
                            double datecon = 0;
                            if (double.TryParse(response.Data.result.ReceiptTemplateConfidence, out datecon))
                            {
                                istemplateconok = datecon * 100 >= mallruleconfig.ReceiptTemplateConfidence ? true : false;
                                synthesizeconfidence += (int)(datecon * 100);
                            }
                        }
                        //}

                        if (!ismoneyconok || !isshopconok || !istemplateconok || !istimeconok || synthesizeconfidence < mallruleconfig.SynthesizeConfidence)
                        {
                            res.Data.DiscernState = 4;
                        }


                        //if (res.Data.DiscernState == 1)
                        //{
                        //    //是否重复消费判断
                        //    var checkRes = await ClientUser.Service.Client.APIClient.GetInstance.CheckPosTicketBonusIsExistAsync(checkrequest);
                        //    if (checkRes.Code != CodeEnum.Success.GetValue())
                        //    {
                        //        if (checkRes.Data != null && checkRes.Data.IsExist)
                        //        {
                        //            //Mc.Consume.Service.ContractModel.ResponseModel rest = new Mc.Consume.Service.ContractModel.ResponseModel();
                        //            res.Data.DiscernState = 11;
                        //            CodeTemplate(res, res.Data.DiscernState, replaylist);
                        //            return res;
                        //        }
                        //    }
                        //}
                        #endregion

                        rdEntity.DiscernState = res.Data.DiscernState;
                        await userReceiptDiscernRepo.InsertAsync(rdEntity);

                        res.Data = Mc.ClientUser.Util.ModelConverter.ConvertObject<UserReceiptDiscern, ReceiptDiscernCModel>(rdEntity);
                        CodeTemplate(res, res.Data.DiscernState, replaylist);
                        return res;
                    }
                }
                else
                {
                    res.Data.DiscernState = 4;
                }
            }
            else
            {
                res.Data.DiscernState = 4;
            }
            CodeTemplate(res, res.Data.DiscernState, replaylist);
            return res;
        }

        private void CodeTemplate(ReceiptDiscernResponse res, int discernState, List<RVMallQuickReply> replaylist)
        {
            switch (discernState)
            {
                case 1:
                    res.Code = 203;
                    res.Message = "请核对识别结果是否准确，确认后系统将自动为你积分。如果识别结果不准确，请将这张小票提交给人工审核。";
                    break;
                case 7:
                case 5:
                case 6:
                    res.Code = 201;
                    res.Message = "抱歉，您暂时无法继续使用AI自动审核功能，您可以继续提交这张小票，我们将安排人工进行审核。感谢您的理解！";
                    break;
                case 2:
                    res.Code = 205;
                    res.Message = "您的小票金额较大，需要提交人工审核。感谢您的理解！";
                    break;
                case 10:
                    res.Code = 205;
                    res.Message = "抱歉，这张小票不能自动审核积分，请您提交这张小票，我们将安排人功进行审核。感谢您的理解！";
                    break;
                case 12:
                    res.Code = 205;
                    res.Message = "抱歉，该商户不能自动审核积分，请您提交这张小票，我们将安排人功进行审核。感谢您的理解！";
                    break;
                case 3:
                    res.Code = 204;
                    var rp3 = replaylist.Where(t => t.ReplyType == "已过消费积分有效期").FirstOrDefault();
                    res.Message = rp3 != null ? rp3.ReplyContent : "";
                    break;
                case 8:
                    res.Code = 204;
                    var rp8 = replaylist.Where(t => t.ReplyType == "不可积分商户").FirstOrDefault();
                    res.Message = rp8 != null ? rp8.ReplyContent : "";
                    break;
                case 9:
                    res.Code = 204;
                    var rp9 = replaylist.Where(t => t.ReplyType == "不可积分模版小票").FirstOrDefault();
                    res.Message = rp9 != null ? rp9.ReplyContent : "";
                    break;
                case 11:
                    res.Code = 204;
                    var rp11 = replaylist.Where(t => t.ReplyType == "重复积分").FirstOrDefault();
                    res.Message = rp11 != null ? rp11.ReplyContent : "";
                    break;
                case 4:
                case 13:
                    res.Code = 202;
                    res.Message = "抱歉，我们未能准确识别您的小票，您可以继续提交这张小票，我们将安排人工进行审核，或者您也可以重拍一张试试。感谢您的理解！";
                    break;
            }
        }
    }
}
