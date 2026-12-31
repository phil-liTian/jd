using Mc.Mall.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus
{
    public interface IQueue
    {
        /// <summary>
        /// 领号
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="userID"></param>
        /// <param name="peopleNum"></param>
        /// <param name="userName"></param>
        /// <param name="mobile"></param>
        /// <param name="GenderType"></param>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <returns></returns>
        Task<TicketDetailDModel> LineUp(long millisecondsTime, string tshopID, long shopticketID, string mobile, int peopleNum);
        /// <summary>
        /// 取消领号
        /// </summary>
        /// <param name="tshopID"></param>
        /// <param name="partyTicketID"></param>
        /// <returns></returns>
        Task<TicketDetailDModel> CancelLineUp(string tshopID, string partyTicketID);
        /// <summary>
        /// 批量获取用户排号列表
        /// </summary>
        /// <param name="ticketlist"></param>
        /// <returns></returns>
        Task<List<TicketDModel>> GetUserQueue(List<Entity.Ticket> ticketlist);
        /// <summary>
        /// 排号详情
        /// </summary>
        /// <returns></returns>
        TicketDetailDModel GetTicketDetail(string tshopID, long userID, long ticketID);
        /// <summary>
        /// 商户排号状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        ShopQueueDModel GetShopQueue(string tshopID);
        /// <summary>
        ///批量商户排号状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        Task<List<ShopQueueDModel>> GetShopQueue(Dictionary<string, long> tshopIDs);
    }
}
