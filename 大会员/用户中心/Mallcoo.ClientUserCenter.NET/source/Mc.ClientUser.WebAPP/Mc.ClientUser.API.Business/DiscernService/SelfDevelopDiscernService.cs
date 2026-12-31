using Mc.ClientUser.API.Business.Interface;
using Mc.MVip.Contract.Model;
using Mc.MVip.Contract.Param;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.Business.DiscernService
{
    public class SelfDevelopDiscernService : IDiscernService
    {
        public async Task<ApiResult<RecognizeReceiptModel>> GetRecognizeReceipt(RecognizeReceiptParam param, int dataSource = 0)
        {
            var tempResult = await OCR.Client.Factories.OcrRecognizeServiceFactory.Instance.PostAsync(param.MallID, new OCR.Client.Models.OcrRecognizeRequest()
            {
                ImageUrl = param.ImageData,
                TraceID = param.TraceId,
                DataSource = dataSource
            });
            return BuildApiResult(tempResult);
        }

        public async Task<ApiResult<RecognizeReceiptModel>> GetRecognizeReceiptForGroupMall(RecognizeReceiptParam param, int dataSource = 0)
        {
            var tempResult = await OcrRecognizeGroupMallServiceFactory.Instance.PostAsync(param.MallID, new OCR.Client.Models.OcrRecognizeRequest()
            {
                ImageUrl = param.ImageData,
                TraceID = param.TraceId,
                DataSource = dataSource
            });
            return BuildApiResult(tempResult);
        }

        private ApiResult<RecognizeReceiptModel> BuildApiResult(OCR.Client.Models.OcrRecognizeResponse tempResult)
        {
            var result = new ApiResult<RecognizeReceiptModel>();
            result.Data = new RecognizeReceiptModel();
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
