using Mc.Content.Enum.Article;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class CMCustomerDetialModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 真实姓名   
        /// </summary>
        public string UserRealName { get; set; }

        /// <summary>
        /// 手机号   
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 会员卡号   
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 客户经理ID   
        /// </summary>
        public long? ManagerID { get; set; }

        /// <summary>
        /// 账号ID 
        /// </summary>
        public long? CmsUserID { get; set; }

        /// <summary>
        /// 账号   
        /// </summary>
        public string CmsUserName { get; set; }

        /// <summary>
        /// 真实姓名   
        /// </summary>
        public string ManagerRealName { get; set; }

        /// <summary>
        /// 昵称  
        /// </summary>
        public string ManagerNickName { get; set; }

        /// <summary>
        /// 分配状态   
        /// </summary>
        public AssignStatus AssignStatus { get; set; }

        /// <summary>
        /// 分配时间   
        /// </summary>
        public DateTime? AssignTime { get; set; }

        /// <summary>
        /// 商场ID   
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称   
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 状态   
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 是否删除   
        /// </summary>
        public bool IsDelete { get; set; }

        /// <summary>
        /// 创建人ID   
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人   
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间   
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID   
        /// </summary>
        public long? UpdatorID { get; set; }

        /// <summary>
        /// 修改人   
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间   
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 备注   
        /// </summary>
        public string Remark { get; set; }
    }

    public class CMCustomerDetialRequest : RequestModel
    {
        /// <summary>
        /// 客户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 客户经理ID
        /// </summary>
        public long ManagerUserID { get; set; }

    }

    public class CMCustomerDetialResponse : ResponseModel<CMCustomerDetialModel>
    {

    }

}
