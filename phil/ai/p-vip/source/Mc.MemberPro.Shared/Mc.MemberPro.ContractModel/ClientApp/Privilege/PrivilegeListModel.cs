using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp
{
    /// <summary>
    /// 权益列表
    /// </summary>
    public class PrivilegeListModel
    {

        /// <summary>
        /// 付费会员名称/标题（例：超级会员）
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 付费会员简称
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 权益列表
        /// </summary>
        public List<PrivilegeOneModel> PrivilegeList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PrivilegeListModel()
        {
            PrivilegeList = new List<PrivilegeOneModel>();
        }

    }

    /// <summary>
    /// 会员权益
    /// </summary>
    public class PrivilegeOneModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubName { get; set; }

        /// <summary>
        /// 权益图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
    }

    /// <summary>
    /// 权益列表请求
    /// </summary>
    public class PrivilegeListRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }      
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 卡级ID,可为空
        /// </summary>
        public long? CardLevelID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},UserID:{1}", MallID.ToString(), UserID.ToString());
        }
    }

    /// <summary>
    /// 权益列表返回报文
    /// </summary>
    public class PrivilegeListResponse : ResponseModel<PrivilegeListModel> { }
}
