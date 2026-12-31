using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 小票二维码主表
    /// </summary>
    public class SmallTicketQrCodeRepo : MallSPBaseRepository_Mongo<SmallTicketQrCode, long>
    {
        /// <summary>
        /// 获取对应的小票二维码 规则信息
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="id">主键ID</param>
        /// <param name="jumpType"></param>
        /// <returns></returns>
        public async Task<SmallTicketQrCode> GetInfo(long mid, long id, JumpType jumpType)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mid && x.JumpType == jumpType && x.State == State.Normal);
            var projection = Projection.Include(nameof(SmallTicketQrCode.ID))
                .Include(nameof(SmallTicketQrCode.Name)).Include(nameof(SmallTicketQrCode.JumpType))
                .Include(nameof(SmallTicketQrCode.JumpLink)).Include(nameof(SmallTicketQrCode.Points)).Include(nameof(SmallTicketQrCode.EPCount))
                .Include(nameof(SmallTicketQrCode.EndTime)).Include(nameof(SmallTicketQrCode.ThirdPartyID)).Include(nameof(SmallTicketQrCode.ThirdPartyTypeID)).Include(nameof(SmallTicketQrCode.ThirdPartyUrl));
            return await base.GetAsync(filter: filter, projection: projection);
        }
    }
}
