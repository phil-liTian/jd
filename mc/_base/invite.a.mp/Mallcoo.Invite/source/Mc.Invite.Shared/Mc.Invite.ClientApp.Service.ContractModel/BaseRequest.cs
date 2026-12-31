using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 前端请求参数基类
    /// </summary>
    public class BaseRequest : RequestModel
    {
        /// <summary>
        /// 参数验证
        /// </summary>
        /// <returns></returns>
        public virtual string verify()
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// 含有用户信息的请求基类
    /// </summary>
    public class UserinfoRequest : BaseRequest, IUserinfoRequest
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        public override string verify()
        {
            return base.verify();
        }
    }

    /// <summary>
    /// 包含商场id的请求基类
    /// </summary>
    public class BaseMallIdRequest : BaseRequest, IMallIdRequest
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long Mallid { get; set; }
    }

    /// <summary>
    /// 包含用户id和商场id的请求参数
    /// </summary>
    public class BaseMallIdUIDRequest : BaseRequest, IUserinfoRequest, IMallIdRequest
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long Mallid { get; set; }
    }

    public interface IUserinfoRequest
    {
        /// <summary>
        /// 用户id
        /// </summary>
        long UID { get; set; }
    }
    public interface IMallIdRequest
    {
        /// <summary>
        /// 商场id
        /// </summary>
        long Mallid { get; set; }
    }

    public class BusinessSourceModel: BaseRequest
    {
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID {
            get { if (businessSourceid == 0) { return 20000; } else { return businessSourceid; } }
            set { businessSourceid = value; }
        }
        private int businessSourceid;
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData
        {
            get { if (string.IsNullOrEmpty(businessSourcedata)) { return "定制站点功能(默认)"; } else { return businessSourcedata; } }
            set { businessSourcedata = value; }
        }
        private string businessSourcedata;
    }
}
