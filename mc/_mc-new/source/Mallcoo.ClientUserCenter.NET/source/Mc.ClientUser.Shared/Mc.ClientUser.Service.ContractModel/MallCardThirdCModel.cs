
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Raven.Rpc.IContractModel;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MallCardThirdCModel
    {
        /// <summary>
        /// 卡用户名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 卡关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNO { get; set; }
        /// <summary>
        /// 卡名称（卡等级名称）
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡图片
        /// </summary>
        public string CardPhoto { get; set; }

    }
    #region GET

    /// <summary>
    /// 
    /// </summary>
    public class MallCardThirdGetRequest : RequestModel,ISearchKey
    {

        #region 查询方式一
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        #region 查询方式二
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        #endregion

        #region 绑卡字段
        /// <summary>
        /// 绑卡资料 Json
        /// </summary>
        public string UserInfo { get; set; }
        /// <summary>
        /// 绑卡查询类型
        /// </summary>
        public BindSearchType BindSearchType { get; set; }
        #endregion
        /// <summary>
        /// OauthID
        /// </summary>
        public string OauthID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
    }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MallCardThirdGetResponse : ResponseModel<List<MallCardThirdCModel>>
    {

    }
    #endregion



}
