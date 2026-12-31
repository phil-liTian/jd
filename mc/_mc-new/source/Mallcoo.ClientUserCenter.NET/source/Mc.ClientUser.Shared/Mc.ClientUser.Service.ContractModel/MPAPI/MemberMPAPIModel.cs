using Mc.Mall.Enum;
using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.ClientUser.Service.ContractModel.MPAPI;

namespace Mc.ClientUser.Service.ContractModel
{
    #region LoginOff
    /// <summary>
    /// UserLoginOffRequest
    /// </summary>
    public class LoginOffMPRequest : RequestModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion

    #region Enable/Disable User
    public class UserChangeStatusMPRequest : RequestModel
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
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion

    #region ChangeUserMobile
    public class PostSendCodeRequest : RequestModel
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    public class PostChangeMobileRequest : RequestModel
    {
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
    #endregion

    #region 用户资料编辑
    public class UserInfoEditGetRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    public class UserInfoEditGetResponse : ResponseModel<UserInfoEditGetModel>
    {

    }

    public class UserInfoEditGetModel
    {
        public UserInfoV2CModel UserInfo;

        public string OpenID;

        public List<RegionMPModel> ProvinceList;

        //public List<RegionMPModel> RegionList; 结构体太大，不在该接口进行返回

        public MallCardSettingCModel MallCardSetting;

        public UserCModel User;

        //public List<MallCardFieldsSettingCModel> MallCardFieldsSettingList;  结构体太大，不在该接口进行返回,通过Service.MallCardFieldsSettingGetAll

        public List<MemberTagCModel> MembertagList;

        public List<MemberCardConfigModel> MccList;

        public List<MallCardFieldsSettingCModel> NoMallCardSettings;

    }

    public class RegionMPModel
    {
        //
        // 摘要:
        //     ID
        public long ID { get; set; }

        //
        // 摘要:
        //     名称
        public string Name { get; set; }

        //
        // 摘要:
        //     父级ID
        public long ParentID { get; set; }

        //
        // 摘要:
        //     级|省=1，市=2，区=3
        public int Depth { get; set; }
    }

    public class PostUserInfoEditRequest : RequestModel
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
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户资料
        /// </summary>
        public string PostData { get; set; }
    }

    #endregion

    #region LoginOff
    /// <summary>
    /// 注销会员
    /// </summary>
    public class LoginOffMallCardMPRequest : RequestModel
    {
        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion

    #region 会员禁用和启用

    public class MemberChangeStatusMPRequest : RequestModel
    {
        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion

    #region 省市区获取
    public class GetRegionListByParentIDRequest : RequestModel
    {
        /// <summary>
        /// ParentID
        /// </summary>
        public int ParentID { get; set; }
    }


    public class GetRegionListByParentIDReponse :  ResponseModel<RegionMPModelList>
    {
    }

    public class RegionMPModelList
    {
        public List<RegionMPModel> List { get; set; }
        public int TotalCount { get; set; }
    }


    #endregion

    #region 修改会员等级

    public class ChangeCardTypeRequest : RequestModel
    {

        /// <summary>
        /// 会员ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// CardTypeID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// Remark
        /// </summary>
        public string Remark { get; set; }

    }

    #endregion

    #region 用户资料修改记录明细
    public class UserInfoChangeHistoryDetailRequest : RequestModel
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
        /// 修改记录ID
        /// </summary>
        public long HistoryID { get; set; }
    }

    #endregion
}
