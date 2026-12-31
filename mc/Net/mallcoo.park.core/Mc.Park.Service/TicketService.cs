using Mc.Mall.Code;
using Mc.Park.Service.Repository;
using Mc.Park.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Enum;
using MongoDB.Driver;

namespace Mc.Park.Service
{
    public class TicketService : BasicParkService
    {
        /// <summary>
        /// 去重并新增小票记录
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="Date"></param>
        /// <param name="Time"></param>
        /// <param name="ShopNo"></param>
        /// <param name="CashNo"></param>
        /// <param name="TradeNo"></param>
        /// <param name="Amount"></param>
        /// <returns></returns>
        public async Task<GetTicketResponse> AddTicket(long MallID,string Date, string Time, string ShopNo, string CashNo, string TradeNo, decimal Amount)
        {
            GetTicketResponse result = new GetTicketResponse();
            var ticket = await ticketRepo.GetAsync(x => x.MallID == MallID && x.TradeNo == TradeNo && x.ShopNo == ShopNo && x.Date == Date && x.Amount == Amount);
            if (ticket != null && ticket.Status == VerifyStatus.VerifySuccess)
            {
                result.Code = Code.CodeEnum.TicketExistError.GetValue();
                result.Message = Code.CodeEnum.TicketExistError.GetDesc();
                return result;
            }

            if ((ticket == null) || (ticket != null && ticket.Status != VerifyStatus.NotVerify))
            {
                Ticket model = new Ticket();
                model.MallID = MallID;
                model.Date = Date;
                model.Time = Time;
                model.ShopNo = ShopNo;
                model.CashNo = CashNo;
                model.Amount = Amount;
                model.TradeNo = TradeNo;

                await ticketRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);
            }

            result.Data = new TicketModel();
            var newmodel = await ticketRepo.GetAsync(x => x.MallID == MallID && x.TradeNo == TradeNo && x.ShopNo == ShopNo && x.Date == Date && x.Amount == Amount);
            if (newmodel == null)
            {
                result.Code = Code.CodeEnum.TicketNoExistError.GetValue();
                result.Message = Code.CodeEnum.TicketNoExistError.GetDesc();
                return result;
            }
            result.Data.ID = newmodel.ID;
            result.Data.Date = newmodel.Date;
            result.Data.Time = newmodel.Time;
            result.Data.ShopNo = newmodel.ShopNo;
            result.Data.Amount = newmodel.Amount;
            result.Data.TradeNo = newmodel.TradeNo;

            return result;

        }

        /// <summary>
        /// 核销或者回滚核销小票
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<GetTicketResponse> CheckAndUnCheckTicket(string IDs, VerifyStatus status)
        {
            GetTicketResponse result = new GetTicketResponse();
            string[] idlist = IDs.Split(',');
            var ticket =await ticketRepo.GetListAsync(x => idlist.Contains(x.ID) && x.Status == VerifyStatus.NotVerify);
            if (ticket == null)
            {
                result.Code = Code.CodeEnum.TicketNoExistError.GetValue();
                result.Message = Code.CodeEnum.TicketNoExistError.GetDesc();
                return result;
            }
            ticket.ForEach(x => {
                x.Status = status;
                x.UpdateTime = DateTime.Now;
            });
            
            await ticketRepo.UpdateManyAsync(x => idlist.Contains(x.ID) && x.Status == VerifyStatus.NotVerify, u => u.Set(m => m.Status, status).Set(m => m.UpdateTime, DateTime.Now));
            return result;
        }
    }


    public class DZHuaRunSettingSevice : BasicParkService
    {
        /// <summary>
        /// 获取成都万象城后台配置的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDZHuaRunCDResponse> GetDZHuaRunCDSetting(GetDZHuaRunCDRequest request)
        {
            GetDZHuaRunCDResponse result = new GetDZHuaRunCDResponse();
            var model =await dzHuaRunCDSettingRepo.GetAsync(x => x.MallID == request.MallID);
            if (model != null)
            {
                result.Data = new DZHuaRunCDModel();
                result.Data.ConsumAmountNotMember = model.ConsumAmountNotMember;
                result.Data.DayTopMin = model.DayTopMin;
                result.Data.DayTopType = model.DayTopType;
                result.Data.DisountMinNotMember = model.DisountMinNotMember;
                result.Data.MallID = model.MallID;
            }
            else
            {
                result.Data = new DZHuaRunCDModel();
            }
            return result;
        }
    }
}