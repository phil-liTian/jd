using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Common
{
    /// <summary>
    /// 合乐城 更新用户信息
    /// </summary>
    public class HLCUpdateMemberRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDNum { get; set; }
   
        /// <summary>
        /// 城市地区
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 城市代码
        /// </summary>
        public string CityCodes { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 卡等级 ID
        /// </summary>
        public string MemberCardConfigID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 合乐城 会员更新
    /// </summary>
    public class UpdateMemberModel
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string telephone { get; set; }

        /// <summary>
        /// 证件类型，1=身份证，2=士官证，3=台胞证，4=驾驶证，5=护照，6=港澳同胞来往大陆通行证，7=其他
        /// </summary>
        public string certificate_type { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
        public string id_no { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string zone { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string address { get; set; }
    }


    /// <summary>
    /// 更新用户信
    /// </summary>
    public class HLCResponse : ResponseModel
    {

    }
  

}
