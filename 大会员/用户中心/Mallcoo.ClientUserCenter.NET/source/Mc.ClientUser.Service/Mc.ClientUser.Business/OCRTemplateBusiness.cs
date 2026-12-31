using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Business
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
                DataSource=posTicketBonus.DataSource
            };
            await ocrDiscernResultDetailRepo.InsertAsync(ocrDiscernResultDetail);
        }
    }
}
