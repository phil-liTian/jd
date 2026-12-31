using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [更新会员等级接口]参数
    /// </summary>
    public class UpdateMemberGradeInfoParam : BaseParam
    {
        /// <summary>
        /// 会员卡号（与手机号二选一）
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 手机号（与会员卡号二选一）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 变更后卡等级（卡代码），若使用中文命名，需UTF8编码（二选一）
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 变更后卡等级（猫酷会员卡类型ID）（二选一）
        /// </summary>
        public long MallCardTypeID { get; set; }

        /// <summary>
        /// 变更备注，UTF8编码
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///  业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填，UTF8编码
        /// </summary>
        public string BusinessParameter { get; set; }
    }
}
