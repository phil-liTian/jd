using Mc.ClientUser.Entity;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    /// <summary>
    /// 会员卡实体列表
    /// </summary>
    public class MallCardListModel
    {
        /// <summary>
        /// 列表
        /// </summary>
        public List<Mc.ClientUser.Entity.MallCard> MallCardModelList { get; set; }
        /// <summary>
        /// 总页数
        /// </summary>
        public long PageCount { get; set; }
    }

    public class MallCardDModel : BaseModel
    {
        public MallCard MallCard { get; set; }
    }
}
