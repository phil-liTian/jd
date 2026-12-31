using Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.Interface;
using Mc.MVip.Contract.Model;
using Mc.MVip.Contract.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReceiptDiscernTacticCenter.DiscernService
{
    public class SelfDevelopDiscernService : IDiscernService
    {
        public async Task<ApiResult<RecognizeReceiptModel>> GetRecognizeReceipt(RecognizeReceiptParam param)
        {
            var result = new ApiResult<RecognizeReceiptModel>();
            result.Data = new RecognizeReceiptModel();
            var tempResult = await OCR.Client.Factories.OcrRecognizeServiceFactory.Instance.PostAsync(param.MallID, new OCR.Client.Models.OcrRecognizeRequest()
            {
                ImageUrl = param.ImageData,
                TraceID = param.TraceId
            });
            result.Code = tempResult.Code;
            result.Message = tempResult.Message;
            if (tempResult.Code == 1)
            {
                result.Data.code = 200;
                result.Data.message = tempResult.Message;
                result.Data.result = new RecognizeReceiptResult
                {
                    rotated_image_width = tempResult.Data.RotatedImageWidth,
                    rotated_image_height = tempResult.Data.RotatedImageHeight,
                    image_angle = tempResult.Data.RotatedImageAngle,
                    TemplateNumber = tempResult.Data.TemplateNumber,
                    ReceiptTemplateConfidence = tempResult.Data.ReceiptTemplateConfidence,
                    WholeConfidence = tempResult.Data.WholeConfidence,
                    ocr_data_list = tempResult.Data.ItemList.Select(x => new OcrDataList
                    {
                        Code = x.Code,
                        confidence = x.Confidence,
                        description = x.Description,
                        key = x.Key,
                        position = x.Position,
                        RefID = x.RefID,
                        value = x.Value
                    }).ToList(),
                    ocr_object_data_list = tempResult.Data.SkuList.Select(x => new OcrObjectDataList
                    {
                        object_key = x.Key,
                        value = x.Values.Select(s => new Value
                        {
                            amount = s.Count,
                            data = s.Data,
                            price = s.Price
                        }).ToList()
                    }).ToList(),
                    TemplateType = tempResult.Data.TemplateType,
                    Reason = tempResult.Data.Reason,
                    PicScore = tempResult.Data.PicScore,
                    HasMall = tempResult.Data.HasMall,
                    StopType = tempResult.Data.StopType,
                };
            }
            else
            {
                result.Data.code = tempResult.Code;
                result.Data.message = tempResult.Message;
            }
            return result;
        }
    }
}
