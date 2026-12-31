using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YDYun
{
    /// <summary>
    /// 查询用户勋章
    /// </summary>
    public class UserMedalRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 0 全部获取 
        /// </summary>
        public int Limit { get; set; } = 0;
    }

    /// <summary>
    /// 获取最新的Limit个勋章
    /// </summary>
    public class UserLimitMedalsResponse : ResponseModel<List<UserMedalModel>>
    {

    }

    /// <summary>
    /// 用户获取的勋章
    /// </summary>
    public class UserMedalsResponse : ResponseModel<UserMedalListModel>
    {

    }

    /// <summary>
    /// 所有勋章及用户获取的勋章
    /// </summary>
    public class UserMedalListModel
    {
        /// <summary>
        /// 运动勋章
        /// </summary>
        public List<UserMedalsModel> MotionMedals { get; set; }

        /// <summary>
        /// 跑步勋章
        /// </summary>
        public List<UserMedalsModel> RuningMedals { get; set; }

        /// <summary>
        /// 社区徽章
        /// </summary>
        public List<UserMedalsModel> CommunityMedals { get; set; }
    }

    /// <summary>
    /// 用户勋章
    /// </summary>
    public class UserMedalsModel: UserMedalModel
    {
        /// <summary>
        /// 用户勋章ID
        /// </summary>
        public long UMID { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// mobile
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 是否获取该勋章
        /// </summary>
        public bool IsGet { get; set; }
    }

    /// <summary>
    /// 勋章
    /// </summary>
    public class UserMedalModel {

        /// <summary>
        /// 勋章ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }


        /// <summary>
        /// 徽章类别
        /// </summary>
        public int MedalType { get; set; }
    }
}
