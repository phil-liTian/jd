using Mc.Content.Entity.CM;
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
    public class CMMessageModel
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
        /// 用户手机号   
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
        /// 客户经理手机号   
        /// </summary>
        public string ManagerMobile { get; set; }

        /// <summary>
        /// 留言内容   
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否已读   
        /// </summary>
        public bool IsRead { get; set; }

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
        /// 创建时间   
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建时间   
        /// </summary>
        public DateTime? UpdateTime { get; set; }

    }

    public class CMMessageRequest : RequestModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 客户经理userID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int pageSize { get; set; }

    }

    public class CMMessageResponse : ResponseModel<List<CMMessageModel>>
    {

    }

}
