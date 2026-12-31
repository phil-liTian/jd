using System.Text.RegularExpressions;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.Business.DiscernService;
using Mc.ClientUser.API.Business.Interface;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.MessageCenter.Protocol.Std;
using Mc.Mobile.API.Util.Filters;
using Mc.MVip.Contract.Model;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Raven.Rpc.Tracing.Helpers;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 小票识别V2版本
    /// </summary>
    public class ReceiptDiscernV2Controller : BaseApiController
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
        private static MallReceiptSubmitStatisticRepo mallReceiptSubmitStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSubmitStatisticRepo>();
            }
        }
        private static UserReceiptSubmitStatisticRepo userReceiptSubmitStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptSubmitStatisticRepo>();
            }
        }

        private static AIReceiptVerifyBusiness _aiReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }

        private static OcrMallGroupConfigRepo ocrMallGroupConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrMallGroupConfigRepo>();
            }
        }


        private string imgFolder = ConfigurationManager.AppSettings["DynamicImgFolder"];

        #region { 小票识别（拍照积分一体机专用） }

        /// <summary>
        /// 小票识别（拍照积分一体机专用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken(IsThrowException = false)]
        [HttpPost]
        public async Task<ReceiptDiscernV2Response> ReceiptDiscernForAIM(ReceiptDiscernV2Request request)
        {
            var userId = UID;
            var res = new ReceiptDiscernV2Response
            {
                Data = new ReceiptDiscernV2CModel()
            };
            if (!string.IsNullOrEmpty(request.ImageUrl) && request.MallID > 0)
            {
                return await ReceiptDiscernV2Execute(request, res, userId, userId > 0, dataSource: 2);
            }
            res.Code = CodeEnum.ParamsError.GetValue();
            res.Message = CodeEnum.ParamsError.GetDesc();
            return res;
        }

        #endregion

        /// <summary>
        /// 小票识别V2接口
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ReceiptDiscernV2Response> ReceiptDiscernV2(ReceiptDiscernV2Request requset)
        {
            long userid = UID;
            ReceiptDiscernV2Response res = new ReceiptDiscernV2Response();
            res.Data = new ReceiptDiscernV2CModel();
            if (string.IsNullOrEmpty(requset.ImageUrl) || requset.MallID == 0 || userid == 0)
            {
                res.Code = Mc.Mall.Code.CodeEnum.ParamsError.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.ParamsError.GetDesc();
                return res;
            }

            return await ReceiptDiscernV2Execute(requset, res, userid);
        }

        /// <summary>
        /// 小票识别具体
        /// </summary>
        /// <param name="requset"></param>
        /// <param name="res"></param>
        /// <param name="userid">用户ID</param>
        /// <param name="isNeedStatistics">是否需要统计数据（拍照积分一体机不需要统计数据，因为可能是没有登录状态）</param>
        /// <param name="dataSource">拍照小票数据来源(0:其他，1:微信小程序，2:AIM(拍照积分一体机))</param>
        /// <returns></returns>
        private async Task<ReceiptDiscernV2Response> ReceiptDiscernV2Execute(ReceiptDiscernV2Request requset, ReceiptDiscernV2Response res, long userid, bool isNeedStatistics = true, int dataSource = 1)
        {
            // OCR识别结果MallID
            res.Data.OcrMallID = requset.MallID;

            List<RVMallQuickReply> replaylist = null;
            //处理状态集合
            List<int> discernStateList = new List<int>();
            //商场配置
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == requset.MallID);
            //2021-04-29 去掉是否是众包审核开关的判断
            //if (mallconfig == null || !mallconfig.IsOpenInvoiceDiscern || !mallconfig.IsMallcooOutSource)
            //2021-06-11 获取AI审核配置
            var rvConfig = await _aiReceiptVerifyBusiness.GetReceiptVerifyConfig(requset.MallID);
            if (rvConfig == null || !rvConfig.IsOpenInvoiceDiscern)
            {
                res.Data.DiscernState = 3;
                CodeTemplateV2(res, res.Data.DiscernState, replaylist, null);
                return res;
            }
            //商场审核规则配置
            var mallruleconfig = await rVMallRuleConfigRepo.GetAsync(t => t.MallID == requset.MallID && t.IsEnable && t.Status == Mall.Enum.Status.Normal);
            if (mallruleconfig == null)
            {
                res.Data.DiscernState = 3;
                CodeTemplateV2(res, res.Data.DiscernState, replaylist, null);
                return res;
            }

            #region 商场&&用户小票提交统计

            if (isNeedStatistics)
            {
                //商场小票提交统计
                var mallSubmitStatistic = await mallReceiptSubmitStatisticRepo.GetAsync(t => t.MallID == requset.MallID);
                //用户小票提交统计
                var userSubmitStatistic = await userReceiptSubmitStatisticRepo.GetAsync(t => t.MallID == requset.MallID && t.UserID == userid);

                if (mallSubmitStatistic != null && mallSubmitStatistic.StatisticDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                    if (mallSubmitStatistic.Count + 1 > 50000)
                    {
                        res.Data.DiscernState = 7;
                        CodeTemplateV2(res, res.Data.DiscernState, replaylist, null);
                        return res;
                    }
                }
                if (userSubmitStatistic != null && userSubmitStatistic.StatisticDate.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
                {
                    if (userSubmitStatistic.Count + 1 > 50)
                    {
                        res.Data.DiscernState = 6;
                        CodeTemplateV2(res, res.Data.DiscernState, replaylist, null);
                        return res;
                    }
                }
            }

            #endregion

            #region 小票识别
            var receiptSerialNo = Guid.NewGuid().ToString();
            var photo = imgFolder + "/" + requset.ImageUrl;
            photo = ImageUtility.GetPhotoByUrl(photo, 1500, 1, Mc.ClientUser.Util.PhotoResizeTypeEnum.WidthBase, imageQuality: 100);
            MVip.Contract.Model.ApiResult<MVip.Contract.Model.RecognizeReceiptModel> response = null;
            IDiscernService discernService = null;
            try
            {
                //调用第三方小票识别接口
                discernService = await DiscernServiceContext.GetDiscernService(requset.MallID);
                response = await discernService.GetRecognizeReceipt(new MVip.Contract.Param.RecognizeReceiptParam() { MallID = requset.MallID, ImageData = photo, TraceId = receiptSerialNo }, dataSource);
                TracingHelper.AddTraceLogsExtensions("ReceiptSerialNo", receiptSerialNo);
                TracingHelper.AddTraceLogsExtensions("GetRecognizeReceipt", response);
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
                CodeTemplateV2(res, res.Data.DiscernState, replaylist, null);
                return res;
            }

            if (response.Data == null || response.Data.code != 200 || response.Data.result == null)
            {
                //识别失败
                res.Data.DiscernState = 9;
                CodeTemplateV2(res, res.Data.DiscernState, replaylist, null);
                return res;
            }

            var realMallID = requset.MallID;
            // 未从小票识别到本商场的商户时，尝试轮循本商场所在集团的所有商场，仅限自研的AI识别服务类别
            if (discernService is SelfDevelopDiscernService && !CanRecognizeShopOfCurrentMall(response?.Data?.result))
            {
                // 如果识别正常，res.Data.OcrMallID就已经赋值了小票的实际MallID
                response = await OcrRecognizeForGroupMalls((SelfDevelopDiscernService)discernService, res, response, realMallID, photo, receiptSerialNo, dataSource);
                if (res.Data.OcrMallID > 0)
                {
                    realMallID = res.Data.OcrMallID;
                }
                TracingHelper.AddTraceLogsExtensions("RealMallID", realMallID);
            }

            var ocrList = new List<Entity.OcrDataList>();
            var ocrObjectList = new List<Entity.OcrObjectDataList>();
            UserReceiptDiscern rdEntity = new UserReceiptDiscern()
            {
                MallID = realMallID,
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
            //AI票据类型
            var templateType = response.Data.result.TemplateType;
            //AI返回不可积分类型集合
            var stopTypeList = response.Data.result.StopType.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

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
                            shop = await shopRepo.GetAsync(x => x.ID == shopID && x.MallID == realMallID && x.Status == Mall.Enum.Status.Normal);
                        }
                        if (shop == null && !string.IsNullOrWhiteSpace(t.Code))
                        {
                            shop = await shopRepo.GetAsync(x => x.MallID == realMallID && x.ShopCode == t.Code && x.Status == Mall.Enum.Status.Normal);
                        }

                        if (shop != null)
                        {
                            ocrEntity.Value = shop.Name;
                        }
                    }

                    ocrList.Add(ocrEntity);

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
            rdEntity.CheckCode = string.Format("{0}{1}{2}", realMallID, DateTime.Now.Ticks, Mc.ClientUser.Util.Common.GenerationRandomNums(10));
            rdEntity.ImageUrl = requset.ImageUrl;
            rdEntity.DiscernState = res.Data.DiscernState;
            await userReceiptDiscernRepo.InsertAsync(rdEntity);
            res.Data = Mc.ClientUser.Util.ModelConverter.ConvertObject<UserReceiptDiscern, ReceiptDiscernV2CModel>(rdEntity);
            res.Data.OcrMallID = realMallID;
            #endregion

            //小票自动审核通过&&不等于AIM拍照积分一体机（AIM渠道默认自动积分）
            if (!mallruleconfig.IsInvoiceAutomaticPass && dataSource != 2)
            {
                res.Data.DiscernState = 7;
                CodeTemplateV2(res, res.Data.DiscernState, replaylist, rdEntity);
                return res;
            }
            #region 商场&&用户识别统计

            if (isNeedStatistics)
            {
                var curTime = DateTime.Now;
                var curDate = curTime.Date;
                //用户单日小票识别上限
                var userReceiptDiscernLimit = mallruleconfig.UserDayReceiptDiscernLimit > 0 ? mallruleconfig.UserDayReceiptDiscernLimit : 0;
                //商场识别统计
                var malldisstatic = await mallDiscernStatisticRepo.GetAsync(t => t.MallID == realMallID);

                if (malldisstatic != null && malldisstatic.StatisticDate.Date == curDate)
                {
                    if (malldisstatic.Count + 1 > 50000)
                    {
                        res.Data.DiscernState = 5;
                        CodeTemplateV2(res, res.Data.DiscernState, replaylist, rdEntity);
                        return res;
                    }
                }

                if (malldisstatic == null)
                {
                    malldisstatic = new MallDiscernStatistic() { MallID = realMallID, StatisticDate = curDate, UpdateTime = curTime, Count = 1 };
                    await mallDiscernStatisticRepo.InsertAsync(malldisstatic);
                }
                else if (malldisstatic.StatisticDate.Date != curDate)
                {
                    await mallDiscernStatisticRepo.UpdateOneAsync(t => t.ID == malldisstatic.ID, MallDiscernStatisticRepo.Update.Set("StatisticDate", curDate).Set("Count", 1).Set("UpdateTime", curTime));
                }
                else
                {
                    await mallDiscernStatisticRepo.UpdateOneAsync(t => t.ID == malldisstatic.ID, MallDiscernStatisticRepo.Update.Inc("Count", 1).Set("UpdateTime", curTime));
                }

                if (userReceiptDiscernLimit > 0)
                {
                    //用户识别统计
                    var userdisstatic = await userDiscernStatisticRepo.GetAsync(t => t.MallID == realMallID && t.UserID == userid);
                    if (userdisstatic != null && userdisstatic.StatisticDate.Date == curDate)
                    {
                        if (userdisstatic.Count + 1 > userReceiptDiscernLimit)
                        {
                            res.Data.DiscernState = 4;
                            CodeTemplateV2(res, res.Data.DiscernState, replaylist, rdEntity);
                            return res;
                        }
                    }

                    if (userdisstatic == null)
                    {
                        userdisstatic = new UserDiscernStatistic() { MallID = realMallID, UserID = userid, StatisticDate = curDate, UpdateTime = curTime, Count = 1 };
                        await userDiscernStatisticRepo.InsertAsync(userdisstatic);
                    }
                    else if (userdisstatic.StatisticDate.Date != curDate)
                    {
                        await userDiscernStatisticRepo.UpdateOneAsync(t => t.ID == userdisstatic.ID, UserDiscernStatisticRepo.Update.Set("StatisticDate", curDate).Set("Count", 1).Set("UpdateTime", curTime));
                    }
                    else
                    {
                        await userDiscernStatisticRepo.UpdateOneAsync(t => t.ID == userdisstatic.ID, UserDiscernStatisticRepo.Update.Inc("Count", 1).Set("UpdateTime", curTime));
                    }
                }
            }
            #endregion

            #region 识别结果检查
            replaylist = await rVMallQuickReplyRepo.GetListAsync(t => t.MallID == realMallID);
            //综合置信度
            int synthesizeconfidence = 0;
            bool ismoneyconok = false;
            bool istimeconok = false;
            bool isshopconok = false;
            bool istemplateconok = false;
            bool isnoconok = false;
            bool isWholeConfidenceConOk = false;

            //综合次优置信度
            int subSynthesizeconfidence = 0;
            bool isSubMoneyConOk = false;
            bool isSubTimeConOk = false;
            bool isSubShopConOk = false;
            bool isSubTemplateConOk = false;
            bool isSubNoConOk = false;
            bool isSubWholeConfidenceConOk = false;

            //消费时间判断
            DateTime consumedt = DateTime.MinValue;
            var date = response.Data.result.ocr_data_list.Where(t => t.key == "date").FirstOrDefault();
            if (date == null
                || string.IsNullOrEmpty(date.value)
                || !DateTime.TryParse(date.value, out consumedt)
                || string.IsNullOrEmpty(date.confidence))
            {
                res.Data.DiscernState = 10;
            }

            //消费金额判断
            double moneydouble = 0;
            var money = response.Data.result.ocr_data_list.Where(t => t.key == "money").FirstOrDefault();
            if (money == null
                || string.IsNullOrEmpty(money.value)
                || !double.TryParse(money.value, out moneydouble)
                || string.IsNullOrEmpty(money.confidence))
            {
                res.Data.DiscernState = 10;
            }

            //商户判断
            RVShopRuleConfig shoprule = null;
            var shopdata = response.Data.result.ocr_data_list.Where(t => t.key == "shop").FirstOrDefault();
            if (shopdata == null
                || (string.IsNullOrEmpty(shopdata.Code) && string.IsNullOrEmpty(shopdata.RefID))
                || string.IsNullOrEmpty(shopdata.confidence))
            {
                res.Data.DiscernState = 10;
            }

            //交易流水号判断
            var serialNo = response.Data.result.ocr_data_list.Where(t => t.key == "no").FirstOrDefault();
            if (serialNo == null
                || string.IsNullOrEmpty(serialNo.confidence))
            {
                res.Data.DiscernState = 10;
            }

            //小票模板判断
            var templateno = response.Data.result.TemplateNumber;
            if (string.IsNullOrEmpty(templateno) || string.IsNullOrEmpty(response.Data.result.ReceiptTemplateConfidence))
            {
                res.Data.DiscernState = 10;
            }

            #endregion

            #region 识别结果置信度处理
            //消费时间判断
            double datecon = 0;
            if (!string.IsNullOrEmpty(date.confidence) && double.TryParse(date.confidence, out datecon))
            {
                istimeconok = datecon * 100 >= mallruleconfig.TradeTimeConfidence ? true : false;
                synthesizeconfidence += (int)(datecon * 100);

                isSubTimeConOk = datecon * 100 >= mallruleconfig.SubTradeTimeConfidence ? true : false;
                subSynthesizeconfidence += (int)(datecon * 100);
            }

            //消费金额判断
            datecon = 0;
            if (!string.IsNullOrEmpty(money.confidence) && double.TryParse(money.confidence, out datecon))
            {
                ismoneyconok = datecon * 100 >= mallruleconfig.AmountConfidence ? true : false;
                synthesizeconfidence += (int)(datecon * 100);

                isSubMoneyConOk = datecon * 100 >= mallruleconfig.SubAmountConfidence ? true : false;
                subSynthesizeconfidence += (int)(datecon * 100);
            }

            //商户判断
            long shopid;
            Mc.Mall.Entity.Shop shops = null;
            if (long.TryParse(shopdata.RefID, out shopid))
            {
                shops = await shopRepo.GetAsync(s => s.MallID == realMallID && s.ID == shopid && s.Status == Mall.Enum.Status.Normal);
            }
            if (shops == null && !string.IsNullOrWhiteSpace(shopdata.Code))
            {
                shops = await shopRepo.GetAsync(s => s.MallID == realMallID && s.ShopCode == shopdata.Code && s.Status == Mall.Enum.Status.Normal);
            }

            if (shops == null)
            {
                res.Data.DiscernState = 10;
            }
            else
            {
                datecon = 0;
                if (!string.IsNullOrEmpty(shopdata.confidence) && double.TryParse(shopdata.confidence, out datecon))
                {
                    isshopconok = datecon * 100 >= mallruleconfig.ShopConfidence ? true : false;
                    synthesizeconfidence += (int)(datecon * 100);

                    isSubShopConOk = datecon * 100 >= mallruleconfig.SubShopConfidence ? true : false;
                    subSynthesizeconfidence += (int)(datecon * 100);
                }
            }

            //交易流水号判断
            datecon = 0;
            if (!string.IsNullOrEmpty(serialNo.confidence) && double.TryParse(serialNo.confidence, out datecon))
            {
                isnoconok = datecon * 100 >= mallruleconfig.SerialNoConfidence ? true : false;
                synthesizeconfidence += (int)(datecon * 100);

                isSubNoConOk = datecon * 100 >= mallruleconfig.SubSerialNoConfidence ? true : false;
                subSynthesizeconfidence += (int)(datecon * 100);
            }

            datecon = 0;
            if (double.TryParse(response.Data.result.ReceiptTemplateConfidence, out datecon))
            {
                istemplateconok = datecon * 100 >= mallruleconfig.ReceiptTemplateConfidence ? true : false;
                synthesizeconfidence += (int)(datecon * 100);

                isSubTemplateConOk = datecon * 100 >= mallruleconfig.SubReceiptTemplateConfidence ? true : false;
                subSynthesizeconfidence += (int)(datecon * 100);
            }

            datecon = 0;
            if (double.TryParse(response.Data.result.WholeConfidence, out datecon))
            {
                isWholeConfidenceConOk = datecon * 100 >= mallruleconfig.WholeConfidence ? true : false;

                isSubWholeConfidenceConOk = datecon * 100 >= mallruleconfig.SubWholeConfidence ? true : false;
            }
            #endregion

            // 前期基础验证不通过直接返回异常
            if (res.Data.DiscernState != 1)
            {
                CodeTemplateV2(res, res.Data.DiscernState, replaylist, rdEntity);
                return res;
            }

            ////判断小票识别置信度是否通过
            //if (!ismoneyconok || !isshopconok || !istemplateconok || !istimeconok || synthesizeconfidence < mallruleconfig.SynthesizeConfidence||!isWholeConfidenceConOk)
            //{
            //    res.Data.DiscernState = 11;
            //}

            //商户置信度是否通过
            bool isShopOk = false;
            //是否次优置信度
            if (mallruleconfig.IsOpenSuboptimalConfidence)
            {
                //判断小票识别置信度是否通过
                if (!isSubMoneyConOk || !isSubShopConOk || !isSubTemplateConOk || !isSubTimeConOk || subSynthesizeconfidence < mallruleconfig.SubSynthesizeConfidence || !isSubWholeConfidenceConOk || !isSubNoConOk)
                {
                    res.Data.DiscernState = 11;
                }
                //配置了次优商户置信度 && 置信度通过
                if (mallruleconfig.SubShopConfidence > 0 && isSubShopConOk)
                {
                    isShopOk = true;
                }
            }
            else
            {
                //判断小票识别置信度是否通过
                if (!ismoneyconok || !isshopconok || !istemplateconok || !istimeconok || synthesizeconfidence < mallruleconfig.SynthesizeConfidence || !isWholeConfidenceConOk || !isnoconok)
                {
                    res.Data.DiscernState = 11;
                }
                //配置了商户置信度 && 置信度通过
                if (mallruleconfig.ShopConfidence > 0 && isshopconok)
                {
                    isShopOk = true;
                }
            }

            //获取商户审核规则配置
            shoprule = await rVShopRuleConfigRepo.GetAsync(t => t.MallID == realMallID && t.ShopID == shops.ID && t.Status == Mall.Enum.Status.Normal);

            // 前期基础验证不通过直接返回异常
            if (res.Data.DiscernState != 1)
            {
                if (res.Data.DiscernState == 11
                    && isShopOk
                    && shoprule != null
                    && shoprule.IsEnable
                    &&
                    (shoprule.ShopBonusType == Enum.ShopBonusType.ReceptionBonus
                    || shoprule.ShopBonusType == Enum.ShopBonusType.ScanCodeBonus
                    || shoprule.ShopBonusType == Enum.ShopBonusType.NotBonus
                    || shoprule.ShopBonusType == Enum.ShopBonusType.OtherChannelBonus)
                    )
                {

                }
                else
                {
                    CodeTemplateV2(res, res.Data.DiscernState, replaylist, rdEntity);
                    return res;
                }
            }

            #region 预计算
            ////获取商户审核规则配置
            //shoprule = await rVShopRuleConfigRepo.GetAsync(t => t.MallID == requsetMallID && t.ShopID == shops.ID && t.Status == Mall.Enum.Status.Normal);
            if (shoprule == null || shoprule.IsEnable == false)
            {
                discernStateList.Add(18);
            }
            else
            {
                switch (shoprule.ShopBonusType)
                {
                    case Enum.ShopBonusType.AutoBonus:
                        discernStateList.Add(13);
                        break;
                    case Enum.ShopBonusType.ArtificialAuditBonus:
                        discernStateList.Add(14);
                        break;
                    case Enum.ShopBonusType.AssignMallBonus:
                        discernStateList.Add(15);
                        break;
                    case Enum.ShopBonusType.ReceptionBonus:
                        discernStateList.Add(16);
                        break;
                    case Enum.ShopBonusType.ScanCodeBonus:
                        discernStateList.Add(17);
                        break;
                    case Enum.ShopBonusType.NotBonus:
                        discernStateList.Add(18);
                        break;
                    case Enum.ShopBonusType.OtherChannelBonus:
                        discernStateList.Add(36);
                        break;
                }
            }

            //判断消费积分有效期
            if (consumedt.AddDays((double)mallconfig.ConsumeDay) < DateTime.Now)
            {
                discernStateList.Add(12);
            }
            //判断非商场小票
            if (response.Data.result.HasMall == "0")
            {
                discernStateList.Add(34);
            }
            //商场审核配置，金额限制-人工审核
            if (mallruleconfig.MaxAmonut > 0 && moneydouble > mallruleconfig.MaxAmonut)
            {
                discernStateList.Add(20);
            }
            //商场审核配置，金额限制-指派商场
            if (mallruleconfig.AssignShopLimitAmonut > 0 && moneydouble > mallruleconfig.AssignShopLimitAmonut)
            {
                discernStateList.Add(21);
            }
            //商场审核配置，金额限制-服务台积分
            if (mallruleconfig.ReceptionBonusLimitAmonut > 0 && moneydouble > mallruleconfig.ReceptionBonusLimitAmonut)
            {
                discernStateList.Add(22);
            }

            //商户规则相关的判断验证
            if (shoprule != null)
            {
                //商户审核配置，金额限制-不超过
                if (shoprule.NoMoreLimitAmonut > 0 && moneydouble <= shoprule.NoMoreLimitAmonut)
                {
                    switch (shoprule.NoMoreShopBonusType)
                    {
                        //商户规则类型为"I-发票不可积分"&&票据类型为发票
                        case Enum.ShopBonusRuleType.NotInvoiceBonus:
                            if (!string.IsNullOrEmpty(templateType) && templateType == "2")
                            {
                                discernStateList.Add(23);
                            }
                            break;
                        //商户规则类型为"II-需发票积分"&&票据类型不为发票
                        case Enum.ShopBonusRuleType.InvoiceBonus:
                            if (!string.IsNullOrEmpty(templateType) && templateType != "2")
                            {
                                discernStateList.Add(24);
                            }
                            break;
                        //商户规则类型为"III-发票不可自动积分"&&票据类型为发票
                        case Enum.ShopBonusRuleType.NotInvoiceAutoBonus:
                            if (!string.IsNullOrEmpty(templateType) && templateType == "2")
                            {
                                discernStateList.Add(25);
                            }
                            break;
                        //商户规则类型为"IV-复杂规则"
                        case Enum.ShopBonusRuleType.ComplexRule:
                            discernStateList.Add(26);
                            break;
                    }
                }
                //商户审核配置，金额限制-超过
                if (shoprule.MoreLimitAmonut > 0 && moneydouble > shoprule.MoreLimitAmonut)
                {
                    switch (shoprule.MoreShopBonusType)
                    {
                        //商户规则类型为"I-发票不可积分"&&票据类型为发票
                        case Enum.ShopBonusRuleType.NotInvoiceBonus:
                            if (!string.IsNullOrEmpty(templateType) && templateType == "2")
                            {
                                discernStateList.Add(27);
                            }
                            break;
                        //商户规则类型为"II-需发票积分"&&票据类型不为发票
                        case Enum.ShopBonusRuleType.InvoiceBonus:
                            if (!string.IsNullOrEmpty(templateType) && templateType != "2")
                            {
                                discernStateList.Add(28);
                            }
                            break;
                        //商户规则类型为"III-发票不可自动积分"&&票据类型为发票
                        case Enum.ShopBonusRuleType.NotInvoiceAutoBonus:
                            if (!string.IsNullOrEmpty(templateType) && templateType == "2")
                            {
                                discernStateList.Add(29);
                            }
                            break;
                        //商户规则类型为"IV-复杂规则"
                        case Enum.ShopBonusRuleType.ComplexRule:
                            discernStateList.Add(30);
                            break;
                    }
                }

                //商户规则与模板编号
                //Ai返回的模板编号在商户不可积分模板中或者AI返回的ShopType包含"2"
                if ((stopTypeList?.Count > 0 && stopTypeList.Contains("2"))
                    || (shoprule.ShopNoBonusReceiptList != null && shoprule.ShopNoBonusReceiptList.Where(t => t.TemplateNumber == templateno).FirstOrDefault() != null))
                {
                    discernStateList.Add(31);
                }
                //Ai返回的模板编号不存在(商户可积分、商户不可积分模板序列中都不存在)或者AI返回的ShopType包含"5"
                if ((stopTypeList?.Count > 0 && stopTypeList.Contains("5"))
                    || (shoprule.ShopNoBonusReceiptList != null
                    && shoprule.ShopNoBonusReceiptList.Where(t => t.TemplateNumber == templateno).FirstOrDefault() == null
                   && shoprule.ShopCanBonusReceiptList != null
                   && shoprule.ShopCanBonusReceiptList.Where(t => t.TemplateNumber == templateno).FirstOrDefault() == null)
                   )
                {
                    discernStateList.Add(32);
                }
            }

            //流水号
            var no = response.Data.result.ocr_data_list.Where(t => t.key == "no").FirstOrDefault();
            //AI返回的票据类型为发票或者AI返回的商户审核规则中开启"流水号去重"并且识别的流水号不存在
            if (((!string.IsNullOrEmpty(templateType) && templateType == "2") || (shoprule != null && shoprule.IsSerialNumRemoveDuplicate))
                && (no == null || string.IsNullOrEmpty(no.value)))
            {
                discernStateList.Add(33);
            }

            //判断次优置信度
            if (mallruleconfig.IsOpenSuboptimalConfidence)
            {
                //判断小票识别置信度是否通过
                if (!ismoneyconok || !isshopconok || !istemplateconok || !istimeconok || synthesizeconfidence < mallruleconfig.SynthesizeConfidence || !isWholeConfidenceConOk || !isnoconok)
                {
                    discernStateList.Add(35);
                }
            }

            #endregion

            PretreatmentConverter(res, discernStateList, replaylist, shoprule);
            return res;
        }

        /// <summary>
        /// 能否从小票识别到本商场的商户
        /// 本商场小票且ShopID大于0时返回true，否则返回false
        /// </summary>
        private bool CanRecognizeShopOfCurrentMall(RecognizeReceiptResult result)
        {
            if (result == null)
            {
                return false;
            }
            // 是否本商场
            var isCurrentMall = result.HasMall == "1";
            if (!isCurrentMall)
            {
                return false;
            }
            if (result.ocr_data_list == null)
            {
                return false;
            }
            // shopID是否大于0
            return result.ocr_data_list.Any(t => t.key == "shop" && !string.IsNullOrWhiteSpace(t.RefID) && long.TryParse(t.RefID, out var shopID) && shopID > 0);
        }

        /// <summary>
        /// 轮循指定商场所在集团的所有商场进行尝试ocr识别
        /// </summary>
        private async Task<ApiResult<RecognizeReceiptModel>> OcrRecognizeForGroupMalls(SelfDevelopDiscernService discernService, ReceiptDiscernV2Response res, ApiResult<RecognizeReceiptModel> originResponse, long requestSourceMallID, string photo, string receiptSerialNo, int dataSource)
        {
            var ocrMallGroupConfig = GetOcrMallGroupConfigs();
            // 获取请求来源商场所在的集群指定商场列表
            var targetMallIDs = new List<long>();
            foreach (var mallGroupConfig in ocrMallGroupConfig)
            {
                var mallIds = mallGroupConfig.GroupMallIds;
                if (mallIds.Contains(requestSourceMallID))
                {
                    targetMallIDs = mallIds;
                    break;
                }
            }
            // 非指定集团商场则返回原response
            if (!targetMallIDs.Any())
            {
                return originResponse;
            }

            // 轮循识别，任一商场识别成功则返回
            TracingHelper.AddTraceLogsExtensions("RecognizeGroupMalls", targetMallIDs);
            foreach (var mallID in targetMallIDs)
            {
                // 调用ocr识别接口
                var response = await discernService.GetRecognizeReceiptForGroupMall(new MVip.Contract.Param.RecognizeReceiptParam() { MallID = mallID, ImageData = photo, TraceId = receiptSerialNo }, dataSource);
                TracingHelper.AddTraceLogsExtensions($"RecognizeGroupMall-{mallID} res", response);
                // 从小票识别到本商场的商户则返回
                if (CanRecognizeShopOfCurrentMall(response?.Data?.result))
                {
                    res.Data.OcrMallID = mallID;
                    return response;
                }
            }
            return originResponse;
        }

        private List<Entity.OCRTemplate.OcrMallGroupConfig> GetOcrMallGroupConfigs()
        {
            return ocrMallGroupConfigRepo.GetList(t => t.Status == Mall.Enum.Status.Normal);
        }

        /// <summary>
        /// 返回代码模板
        /// </summary>
        /// <param name="res"></param>
        /// <param name="discernState"></param>
        /// <param name="replaylist"></param>
        private void CodeTemplateV2(ReceiptDiscernV2Response res, int discernState, List<RVMallQuickReply> replaylist, UserReceiptDiscern rdEntity)
        {
            if (rdEntity != null && rdEntity.ID > 0)
            {
                userReceiptDiscernRepo.FindOneAndUpdateAsync(t => t.ID == rdEntity.ID, UserReceiptDiscernRepo.Update.Set(t => t.DiscernState, discernState)).Wait();
            }

            /// 识别状态V2 1:结果准确可提交，2：商场不存在或禁用，3：商场审核配置不存在或禁用，
            /// 4：超过用户单日识别上限，5：超过商场单日识别上限，6：超过用户单日提交上限，
            /// 7：超过商场单日提交上限，8：商场不支持自动审核功能，9：小票识别失败，10：小票识别结果不合法，
            /// 11：小票识别置信度低，12：超过有效期，13：商户积分类型I-自动积分，14：商户积分类型II-人工审核积分，15：商户积分类型III-指派商场积分，
            /// 16：商户积分类型IV-需服务台积分，17：商户积分类型V-需扫码积分，18：商户积分类型VI-不可积分
            /// 19：超过积分有效期，20：超过金额限制-人工审核-I，21：超过金额限制-指派商场-II，22：超过金额限制-服务台积分-III
            /// 23：不超过金额限制-商户审核配置-I-发票不可积分，24：不超过金额限制-商户审核配置-II-需发票积分
            /// 25：不超过金额限制-商户审核配置-III-发票不可自动积分，26：不超过金额限制-商户审核配置-IV-复杂规则
            /// 27：超过金额限制-商户审核配置-I-发票不可积分，28：超过金额限制-商户审核配置-II-需发票积分
            /// 29：超过金额限制-商户审核配置-III-发票不可自动积分，30：超过金额限制-商户审核配置-IV-复杂规则
            /// 31：模板类型--I-不可积分，32：模板类型-II-风险，33：模板类型-III-流水号风险
            switch (discernState)
            {
                case 1:
                    res.Code = 203;
                    //res.Message = "请核对识别结果是否准确，确认后系统将自动为你积分。如果识别结果不准确，您可重拍一张或将这张小票提交给人工审核。";
                    res.Message = "请核对识别结果是否准确，确认后系统将自动为您积分。如果识别结果不准确，您可重拍一张。";
                    break;
                case 2:
                case 3:
                case 6:
                case 7:
                    res.Code = 201;
                    res.Message = "抱歉，今日积分上传已超限，您暂时无法使用拍照积分。感谢您的理解！";
                    break;
                case 4:
                case 5:
                case 8:
                    res.Code = 202;
                    res.Message = "抱歉，您暂时无法继续使用AI自动审核功能，您可以继续提交这张小票，我们将安排人工进行审核。感谢您的理解！";
                    break;
                case 9:
                case 10:
                case 11:
                    res.Code = 204;
                    //res.Message = "抱歉，我们未能准确识别您的小票。\n您可以调整拍摄环境或角度重拍一张（请保持小票平整、光线充足、背景干净，并确保小票无遮挡、阴影或涂改；拍摄内容需包含完整店铺信息、消费时间、消费金额及消费单号；如果小票过长，可折叠商品明细部分）。\n您也可以继续提交这张小票，我们将安排人工进行审核。\n感谢您的理解！";
                    res.Message = "抱歉，我们未能准确识别您的小票。\n请保持小票平整、光线充足、背景干净，并确保小票无遮挡、阴影或涂改；拍摄内容需包含完整店铺信息、消费时间、消费金额及消费单号；如果小票过长，可折叠商品明细部分。\n感谢您的理解！";
                    break;
            }
        }
        /// <summary>
        /// 预处理转换器
        /// </summary>
        /// <param name="res"></param>
        /// <param name="discernStateList"></param>
        /// <param name="replaylist"></param>
        /// <param name="shoprule"></param>
        private void PretreatmentConverter(ReceiptDiscernV2Response res, List<int> discernStateList, List<RVMallQuickReply> replaylist, RVShopRuleConfig shoprule)
        {
            /// 识别状态V2 1:结果准确可提交，2：商场不存在或禁用，3：商场审核配置不存在或禁用，
            /// 4：超过用户单日识别上限，5：超过商场单日识别上限，6：超过用户单日提交上限，
            /// 7：超过商场单日提交上限，8：商场不支持自动审核功能，9：小票识别失败，10：小票识别结果不合法，
            /// 11：小票识别置信度低，12：超过有效期，13：商户积分类型I-自动积分，14：商户积分类型II-人工审核积分，15：商户积分类型III-指派商场积分，
            /// 16：商户积分类型IV-需服务台积分，17：商户积分类型V-需扫码积分，18：商户积分类型VI-不可积分
            /// 19：超过积分有效期，20：超过金额限制-人工审核-I，21：超过金额限制-指派商场-II，22：超过金额限制-服务台积分-III
            /// 23：不超过金额限制-商户审核配置-I-发票不可积分，24：不超过金额限制-商户审核配置-II-需发票积分
            /// 25：不超过金额限制-商户审核配置-III-发票不可自动积分，26：不超过金额限制-商户审核配置-IV-复杂规则
            /// 27：超过金额限制-商户审核配置-I-发票不可积分，28：超过金额限制-商户审核配置-II-需发票积分
            /// 29：超过金额限制-商户审核配置-III-发票不可自动积分，30：超过金额限制-商户审核配置-IV-复杂规则
            /// 31：模板类型--I-不可积分，32：模板类型-II-风险，33：模板类型-III-流水号风险，34：非商场小票-HasMall等于0
            /// 35：次优置信度判断，36：商户积分类型VII-其他渠道积分(复用218Code返回避免小程序异常)
            //16：商户积分类型IV-需服务台积分
            if (discernStateList.Contains(16))
            {
                res.Code = 216;
                var rp16 = replaylist.Where(t => t.ReplyType == "服务台积分").FirstOrDefault();
                res.Message = "抱歉，这张小票不能积分。\n";
                res.Message += rp16 != null ? rp16.ReplyContent : "";

                return;
            }
            //17：商户积分类型V-需扫码积分
            if (discernStateList.Contains(17))
            {
                res.Code = 217;
                var rp17 = replaylist.Where(t => t.ReplyType == "扫码积分").FirstOrDefault();
                res.Message = "抱歉，这张小票不能积分。\n";
                res.Message += rp17 != null ? rp17.ReplyContent : "";

                return;
            }
            //18：商户积分类型VI-不可积分
            if (discernStateList.Contains(18))
            {
                res.Code = 218;
                var rp18 = replaylist.Where(t => t.ReplyType == "不可积分商户").FirstOrDefault();
                res.Message = "抱歉，这张小票不能积分。\n";
                res.Message += rp18 != null ? rp18.ReplyContent : "";

                return;
            }
            //36：商户积分类型VII-其他渠道积分
            if (discernStateList.Contains(36))
            {
                res.Code = 218;
                var rp36 = replaylist.Where(t => t.ReplyType == "其他渠道积分").FirstOrDefault();
                res.Message = "抱歉，这张小票不能积分。\n";
                res.Message += rp36 != null ? rp36.ReplyContent : "";

                return;
            }
            //31：模板类型--I - 不可积分
            if (discernStateList.Contains(31))
            {
                res.Code = 231;
                var rp31 = replaylist.Where(t => t.ReplyType == "不可积分模版小票").FirstOrDefault();
                res.Message = "抱歉，这张小票不能积分。\n";
                res.Message += rp31 != null ? rp31.ReplyContent : "";

                return;
            }
            //12：超过有效期
            if (discernStateList.Contains(12))
            {
                res.Code = 212;
                var rp12 = replaylist.Where(t => t.ReplyType == "已过消费积分有效期").FirstOrDefault();
                res.Message = "抱歉，这张小票不能积分。\n";
                res.Message += rp12 != null ? rp12.ReplyContent : "";

                return;
            }
            ////34：非商场小票
            //if (discernStateList.Contains(34))
            //{
            //    res.Code = 212;
            //    var rp12 = replaylist.Where(t => t.ReplyType == "非商场单据").FirstOrDefault();
            //    res.Message = "抱歉，这张小票不能积分。\n";
            //    res.Message += rp12 != null ? rp12.ReplyContent : "";

            //    return;
            //}
            //22：超过金额限制-服务台积分
            if (discernStateList.Contains(22))
            {
                res.Code = 222;
                res.Message = "抱歉，该小票金额较大，不能自动审核积分。\n请您至服务台积分，感谢您的理解！";
                //var rp22 = replaylist.Where(t => t.ReplyType == "服务台积分").FirstOrDefault();
                //res.Message = "抱歉，这张小票不能积分。\n";
                //res.Message += rp22 != null ? rp22.ReplyContent : "";

                return;
            }
            //23：不超过金额限制-商户审核配置-I-发票不可积分
            if (discernStateList.Contains(23))
            {
                res.Code = 223;
                res.Message = "抱歉，该商户不超过" + shoprule.NoMoreLimitAmonut + "元不可使用发票积分，请向店铺索要正确小票进行积分。\n感谢您的理解！";
                return;
            }
            //24：不超过金额限制-商户审核配置-II-需发票积分
            if (discernStateList.Contains(24))
            {
                res.Code = 224;
                res.Message = "抱歉，该商户不超过" + shoprule.NoMoreLimitAmonut + "元需要使用发票积分，请向店铺索要发票进行积分。\n感谢您的理解！";
                return;
            }
            //27：超过金额限制-商户审核配置-I-发票不可积分
            if (discernStateList.Contains(27))
            {
                res.Code = 227;
                res.Message = "抱歉，该商户超过" + shoprule.MoreLimitAmonut + "元不可使用发票积分，请向店铺索要正确小票进行积分。\n感谢您的理解！";
                return;
            }
            //28：超过金额限制-商户审核配置-II-需发票积分
            if (discernStateList.Contains(28))
            {
                res.Code = 228;
                res.Message = "抱歉，该商户超过" + shoprule.MoreLimitAmonut + "元需要使用发票积分，请向店铺索要发票进行积分。\n感谢您的理解！";
                return;
            }
            //26：不超过金额限制-商户审核配置-IV-复杂规则
            if (discernStateList.Contains(26))
            {
                res.Code = 226;
                res.Message = "抱歉，这张小票需要提交人工审核。\n" + shoprule.NoMoreLimitAmonutDesc;
                return;
            }
            //30：超过金额限制-商户审核配置-IV-复杂规则
            if (discernStateList.Contains(30))
            {
                res.Code = 230;
                res.Message = "抱歉，这张小票需要提交人工审核。\n" + shoprule.MoreLimitAmonutDesc;
                return;
            }
            //20：超过金额限制-人工审核，21：超过金额限制-指派商场
            if (discernStateList.Contains(20) || discernStateList.Contains(21))
            {
                res.Code = 240;
                res.Message = "抱歉，这张小票金额较大，不能自动审核积分。\n请您提交这张小票，我们将安排人工进行审核。";
                return;
            }
            //14：商户积分类型II-人工审核积分，15：商户积分类型III-指派商场积分，
            if (discernStateList.Contains(14) || discernStateList.Contains(15))
            {
                res.Code = 241;
                res.Message = "抱歉，该商户小票不能自动审核积分。\n请您提交这张小票，我们将安排人工进行审核。";
                return;
            }
            //34：非商场小票
            if (discernStateList.Contains(34))
            {
                res.Code = 242;
                res.Message = "抱歉，未能识别到有效商场信息，请您提交这张小票，我们将安排人工进行审核。\n感谢您的理解！";
                return;
            }
            //25：不超过金额限制-商户审核配置-III-发票不可自动积分，
            //29：超过金额限制-商户审核配置-III-发票不可自动积分，
            //32：模板类型-II-风险，33：模板类型-III-流水号风险
            if (discernStateList.Contains(25)
                || discernStateList.Contains(29)
                || discernStateList.Contains(32)
                || discernStateList.Contains(33))
            {
                res.Code = 242;
                res.Message = "抱歉，这张小票不能自动审核积分，请您提交这张小票，我们将安排人工进行审核。\n感谢您的理解！";
                return;
            }
            //35：次优置信度-开启次优&&不满足自动阈值&&满足次优阈值
            if (discernStateList.Contains(35))
            {
                res.Code = 242;
                res.Message = "抱歉，这张小票不能自动审核积分，请您提交这张小票，我们将安排人工进行审核。\n感谢您的理解！";
                return;
            }

            res.Code = 203;
            //res.Message = "请核对识别结果是否准确，确认后系统将自动为你积分。如果识别结果不准确，您可重拍一张或将这张小票提交给人工审核。";
            res.Message = "请核对识别结果是否准确，确认后系统将自动为您积分。如果识别结果不准确，您可重拍一张。";
        }
    }
}
