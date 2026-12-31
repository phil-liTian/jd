using Raven.Rpc.IContractModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{

    /// <summary>
    /// 前端请求参数基类
    /// </summary>
    public class BaseRequest : RequestModel,ISearchKey
    {
        private static ConcurrentDictionary<Type, FieldInfo[]> cache = new ConcurrentDictionary<Type, FieldInfo[]>();
        public virtual string GetSearchKey()
        {
            string result = string.Empty;
            var type = this.GetType();
            var fields = cache.GetOrAdd(type, x =>
            {
                return x.GetFields();
            });
            foreach (var f in fields)
            {
                result += $"{f.GetValue(f)};";
            }
            return string.Empty;
        }

        /// <summary>
        /// 参数验证
        /// </summary>
        /// <returns></returns>
        public virtual string verify()
        {
            return string.Empty;
        }
    }

    public class IdRequest: BaseRequest
    {
        public long Id { get; set; }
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
        public override string GetSearchKey()
        {
            return $"UID:{UID}" +base.GetSearchKey();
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
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid}" + base.GetSearchKey();
        }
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
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long Mallid { get; set; }

        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid},UID:{UID},CardNo:{CardNo}";
        }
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
        public override string GetSearchKey()
        {
            return $"BusinessSourceID:{BusinessSourceID},businessSourcedata:{BusinessSourceData}";
        }
    }

}
