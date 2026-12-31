using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 会员更新
    /// </summary>
    public class UpdateMemberRequest : BaseRequest
    {
        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public string userInfo { get; set; }


        /// <summary>
        /// openId
        /// </summary>
        public string openId { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public int snsType { get; set; }

        /// <summary>
        /// 卡样类型ID
        /// </summary>
        public long? memberCardConfigId { get; set; }

        /// <summary>
        /// 会员标签ID
        /// </summary>
        public List<long> tagIdList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 修改状态备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 修改等级备注
        /// </summary>
        public string gradeRecordRemark { get; set; }

        /// <summary>
        /// 升降级变更类型：1代表自动升降级，2代表手工调整
        /// </summary>
        public int gradeChangeType { get; set; }

        /// <summary>
        /// 操作人id
        /// </summary>
        public long operateId { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        /// <returns></returns>
        public string @operator { get; set; }
        /// <summary>
        /// 变更来源
        /// </summary>
        public int modifySource { get; set; } = 0;


        /// <summary>
        /// 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
        /// </summary>
        public int businessType { get; set; }
        /// <summary>
        /// 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
        /// </summary>        
        public string businessName { get; set; }

        /// <summary>
        /// 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
        /// </summary>
        public string businessParameter { get; set; }

        public UpdateMemberRequest()
        {
            this.tagIdList = new List<long>();

        }
    }

    //出参是bool
}
