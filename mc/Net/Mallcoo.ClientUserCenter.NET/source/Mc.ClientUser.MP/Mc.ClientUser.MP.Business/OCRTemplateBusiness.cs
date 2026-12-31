using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Mc.OCR.Client.Models;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business
{
    public class OCRTemplateBusiness
    {
        private PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private OcrDiscernResultDetailRepo ocrDiscernResultDetailRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrDiscernResultDetailRepo>();
            }
        }

        public async Task<string> GetSelfDevOcrReceipt(long mallId,string traceId, string url)
        {
            try
            {
                var result = string.Empty;
                var tempResult = await OCR.Client.Factories.OcrRecognizeServiceFactory.Instance.PostAsync(mallId, new OCR.Client.Models.OcrRecognizeRequest()
                {
                    ImageUrl = url,
                    TraceID = traceId
                });
                if (tempResult.Code == 1)
                    result = JsonConvert.SerializeObject(tempResult.Data, Formatting.Indented);
                else
                    result = tempResult.Message;
                return result;
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        /// <summary>
        /// 写入自研小票识别结果明细处理任务
        /// </summary>
        /// <param name="posTicketBonusId"></param>
        /// <returns></returns>
        public async Task InsertOcrDiscernResultDetail(long posTicketBonusId)
        {
            var posTicketBonus = await posTicketBonusRepo.GetAsync(x => x.ID == posTicketBonusId, readPreference: ReadPreference.PrimaryPreferred);
            if (posTicketBonus == null)
                return;
            var resultDetail = await ocrDiscernResultDetailRepo.GetAsync(x => x.TraceID == posTicketBonus.ReceiptSerialNo);
            if (resultDetail != null)
                return;
            var ocrDiscernResultDetail = new OcrDiscernResultDetail
            {
                PosTicketBonusID = posTicketBonus.ID,
                TraceID = posTicketBonus.ReceiptSerialNo,
                ShopID = posTicketBonus.ShopID,
                ShopName = posTicketBonus.ShopName,
                MallID = posTicketBonus.MallID,
                MallName = posTicketBonus.MallName,
                PosTicketPhoto = posTicketBonus.PosTicketPhotoList?.FirstOrDefault(),
                SerialNo = posTicketBonus.SerialNo,
                TradeTime = posTicketBonus.TradeTime,
                Amount = posTicketBonus.Amount,
                ApplyTime = posTicketBonus.CreateTime,
                AuditType = posTicketBonus.IsInvoiceAutomaticPass ? 2 : 1,
                AuditStatus = posTicketBonus.Status == PosTicketBonusStatus.Reject ? PosTicketBonusStatus.Reject : PosTicketBonusStatus.Approved,
                RVReplyMaxType = posTicketBonus.RVReplyMaxType,
                RVReplyReason = posTicketBonus.RVReplyReason,
                TaskStatus = Enum.OcrTemplate.QueueTaskStatus.Awaiting,
                DataSource = posTicketBonus.DataSource
            };
            await ocrDiscernResultDetailRepo.InsertAsync(ocrDiscernResultDetail);
        }
    }
}
