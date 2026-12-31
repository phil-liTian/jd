using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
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

namespace Mc.ClientUser.EBService.ReceiptDiscernBackTacticCenter
{
    using ResponseModel = ClientUser.Service.ContractModel.ResponseModel;
    public class ReceiptDiscernBackManager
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

            var rdResult = await receiptDiscernResultRepo.GetAsync(t => t.MallID == posTicketBonus.MallID && t.RefID == posTicketBonus.ID);
            ///识别状态集合(1,2,3为用户浏览过识别结果)
            List<int> DiscernStateList = new List<int>() { 1, 2, 3 };
            try
            {
                var request = new MVip.Contract.Param.RecognizeReceiptBackParam()
                {
                    MallID = posTicketBonus.MallID,
                    BrandID = (posTicketBonus.ShopID.HasValue ? posTicketBonus.ShopID.Value.ToString() : ""),
                    Amount = posTicketBonus.Amount,
                    DateTime = (posTicketBonus.TradeTime.HasValue ? posTicketBonus.TradeTime.Value : DateTime.MinValue),
                    PurNo = posTicketBonus.SerialNo,
                    TraceId = posTicketBonus.ReceiptSerialNo
                };
                if (posTicketBonus.Status == Mall.Enum.PosTicketBonusStatus.Reject)
                {
                    if (rdResult != null && DiscernStateList.Contains(rdResult.DiscernState))
                    {
                        request.IsRead = true;
                    }
                    request.Result = 3;
                    request.ReturnType = posTicketBonus.RVReplyMaxType.GetValue();
                }
                else
                {
                    //if (posTicketBonus.Status == Mall.Enum.PosTicketBonusStatus.Approved)
                    //{
                    if (rdResult != null && DiscernStateList.Contains(rdResult.DiscernState))
                    {
                        request.IsRead = true;
                    }
                    request.Result = 2;
                    if (posTicketBonus.IsInvoiceAutomaticPass)
                    {
                        request.IsRead = true;
                        request.Result = 1;
                    }
                    //} 
                }
                var response = await MallCardHelper.MallCardOutSideHelper.RecognizeReceiptBackAsync(request);
                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                ///设置是否回调成功
                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == posTicketBonus.ID, PosTicketBonusRepo.Update.Set(t => t.IsBackInterface, true));

            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
            }

            return res;
        }
    }
}
