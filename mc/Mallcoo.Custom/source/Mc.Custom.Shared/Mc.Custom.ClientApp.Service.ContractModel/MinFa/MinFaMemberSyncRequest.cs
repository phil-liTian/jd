using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MinFa
{
    /// <summary>
    /// 开绑卡事件通知
    /// </summary>
    public class MinFaBindRequest : BaseMallIdRequest
    {
        /// <summary>
        /// uid
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{Mallid},uid:{UID},mobile:{Mobile}";
        }

    }
    ///// <summary>
    ///// 民发集团同步增量数据
    ///// </summary>
    //public class MinFaMemberSyncRequest : RequestModel, ISearchKey
    //{
    //    /// <summary>
    //    /// mallid
    //    /// </summary>
    //    public long MallID { get; set; }
    //    /// <summary>
    //    /// uid
    //    /// </summary>
    //    public long UID { get; set; }
    //    /// <summary>
    //    /// 手机号
    //    /// </summary>
    //    public string Mobile { get; set; }
    //    /// <summary>
    //    /// key
    //    /// </summary>
    //    /// <returns></returns>
    //    public string GetSearchKey()
    //    {
    //        return $"mid:{MallID},uid:{UID},mobile:{Mobile}";
    //    }
    //}
    /// <summary>
    /// 民发集团同步存量数据
    /// </summary>
    public class MemberSyncRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 身份证
        /// </summary>
        public string IDNum { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// 出生日期
        /// </summary>
        public string Birthday { get; set; }
        /// <summary>
        /// mallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string  CardNo { get; set; }
        /// <summary>
        /// 标签ID
        /// </summary>
        public long? MallTagID { get; set; }
        /// <summary>
        /// 请求次数
        /// </summary>
        public long PostIndex { get; set; } = 0;

        #region 额外字段
        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        public string OpenTime { get; set; } 
        /// <summary>
        /// 绑卡时间
        /// </summary>
        public string BindTime { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        #endregion 
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"Mobile:{Mobile},MallID:{MallID},UID:{UID}";
        }

    }
}
