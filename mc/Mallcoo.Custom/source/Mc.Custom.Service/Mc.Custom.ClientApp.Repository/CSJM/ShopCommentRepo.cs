using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ShopComment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.CSJM
{
    /// <summary>
    /// 长沙金茂览秀城 商户评论
    /// </summary>
    public class ShopCommentRepo : CustomBaseRepository_Mongo<ShopComment, long>
    {
        public async Task<List<ShopComment>> GetListAsync(long mallId, List<long> shopIDs)
        {
            return await base.GetListAsync(o => o.MallID == mallId && shopIDs.Contains(o.ShopID) && !o.IsDel);
        }
    }
}
