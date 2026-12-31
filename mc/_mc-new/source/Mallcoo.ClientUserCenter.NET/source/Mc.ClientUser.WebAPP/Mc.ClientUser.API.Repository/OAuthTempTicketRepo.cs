using System.Threading.Tasks;
using Mc.ClientUser.API.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum.OpenPlatform;

namespace Mc.ClientUser.API.Repository
{
    /// <summary>
    /// 临时票据表-仓储
    /// </summary>
    public class OAuthTempTicketRepo: Ext_OpenPlatformBaseRepositoryAsync_Mongo<OAuthTempTicket,string>
    {
        /// <summary>
        /// 通过Ticket和用户类型查询
        /// </summary>
        /// <param name="Ticket">Ticket</param>
        /// <param name="type">用户类型</param>
        /// <returns></returns>
        public Task<OAuthTempTicket> GetTicket(string Ticket, UserType type = UserType.SP_Lapp)
        {
            var filter = Filter.And(Filter.Eq(nameof(OAuthTempTicket.Ticket), Ticket),
                Filter.Eq(nameof(OAuthTempTicket.Type), type));
            return this.GetAsync(filter);
        }
    }
}
