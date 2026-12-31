using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class GetMallCardGradeChangeResponse : ResponseModel<GetMallCardGradeChangeModel>
    {
    }

    public class GetMallCardGradeChangeModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 事件ID
        /// </summary>
        public long EventID { get; set; }
        /// <summary>
        /// 0升级，1降级
        /// </summary>
        public Enum.MallCard.GradeChangeType Type { get; set; }
        /// <summary>
        /// 旧卡等级名称
        /// </summary>
        public string OldMallCardTitle { get; set; }
        /// <summary>
        /// 旧卡等级ID
        /// </summary>
        public long OldMallCardTypeID { get; set; }
        /// <summary>
        /// 新卡等级名称
        /// </summary>
        public string NewMallCardTitle { get; set; }
        /// <summary>
        /// 新卡等级ID
        /// </summary>
        public long NewMallCardTypeID { get; set; }
        /// <summary>
        /// 升降级时间
        /// </summary>
        public DateTime GradeChangeTime { get; set; }
        /// <summary>
        /// 变动备注
        /// </summary>
        public string Desc { get; set; }
    }
}
