using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YYTC
{
    /// <summary>
    /// 无锡 榆樾天成 获取会员 token
    /// </summary>
    public class YYTCGetMemberTokenRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Timestamp { get; set; }
        /// <summary>
        /// 
        /// </summary> 
        public string Mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>   
         public string RedirectUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>   
        public string Sign { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }

    }
    /// <summary>
    /// 
    /// </summary>
    public class GetMemberTokenResponse: ResponseModel<GetMemberTokenModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class GetMemberTokenModel
    {
        //
        // 摘要:
        //     用户ID
        public long UID { get; set; }
        //
        // 摘要:
        //     MallID
        public long MallID { get; set; }
        //
        // 摘要:
        //     登陆Token
        public string Token { get; set; }
        //
        // 摘要:
        //     项目类型
        public long ProjectType { get; set; }
        //
        // 摘要:
        //     手机号
        public string Mobile { get; set; }
    }



}
