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
    public class CMManagerModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 账号ID   
        /// </summary>
        public long CmsUserID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string CmsUserName { get; set; }
        /// <summary>
        /// 真是姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        public string WeChat { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 格言
        /// </summary>
        public string Motto { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> Labels { get; set; }
        /// <summary>
        /// 角色类型ID
        /// </summary>
        public RoleType RoleTypeID { get; set; }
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

        /// <summary>
        /// 点赞数   
        /// </summary>
        public int Land { get; set; }

        /// <summary>
        /// 登录用户ID   
        /// </summary>
        public long CustomerUserID { get; set; }
    }

    public class CMManagerRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }

    }

    public class CMManagerResponse : ResponseModel<CMManagerModel>
    {

    }

}
