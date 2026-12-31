using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class MallConfigCModel
    {
        /// <summary>
        /// CRM支持的平台方
        /// </summary>
        public List<SNSType> CRMSNSTypeList { get; set; }
        /// <summary>
        /// 支付宝平台类型(口碑：1，支付宝云Mall：2)
        /// </summary>
        public List<int> AliPaySNSTypeList { get; set; }

        #region 拍照积分配置
        /// <summary>
        /// 用户上传时是否填写资料
        /// </summary>
        public bool IsUserInfo { get; set; }
        /// <summary>
        /// 拍照积分资料信息
        /// </summary>
        public List<PosTicketBonusData> PosTicketBonusDataList { get; set; }
        /// <summary>
        /// 是否上传多张图片
        /// </summary>
        public bool IsManyPhoto { get; set; }
        /// <summary>
        /// 上传多张图片类型（0:走默认配置；1:区间配置）
        /// </summary>
        public int ManyPhotoType { get; set; }
        /// <summary>
        /// 上传图片最小数量
        /// </summary>
        public int ManyPhotoMinNumber { get; set; }
        /// <summary>
        /// 上传图片最大数量
        /// </summary>
        public int ManyPhotoMaxNumber { get; set; }
        /// <summary>
        /// 上传图片数量
        /// </summary>
        public int PhotoNumber { get; set; }
        /// <summary>
        /// 拍照积分页底部提示文案
        /// </summary>
        public string PosTicketBonusBottomDesc { get; set; }
        #endregion

        #region 第三方授权登录
        /// <summary>
        /// 第三方授权登录
        /// </summary>
        public List<int> OauthLogin { get; set; }
        #endregion

        #region 个人资料导出
        /// <summary>
        /// 是否支持用户导出个人资料
        /// </summary>
        public bool CanExportPersonalData { get; set; }
        /// <summary>
        /// 导出前是否需要短信验证
        /// </summary>
        public bool EnableExportSmsCheck { get; set; }
        #endregion
    }

    public class GetMallConfigResponse : ResponseModel<MallConfigCModel>
    {

    }

    public class GetMallConfigRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class MallBonusConfigCModel
    {
        /// <summary>
        /// 自助积分页提示文案
        /// </summary>
        public string ConsumeDesc { get; set; }
        /// <summary>
        /// 自助积分分页中间文案
        /// </summary>
        public string ConsumeCenterDesc { get; set; }
        /// <summary>
        /// 自助积分分页中间文案超链接地址
        /// </summary>
        public string ConsumeCenterDescURL { get; set; }
    }

    public class GetMallBonusConfigResponse : ResponseModel<MallBonusConfigCModel>
    {

    }

    public class PosTicketBonusData
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 前端显示名称
        /// </summary>
        public string ShowName { get; set; }
        /// <summary>
        /// 是否必填
        /// </summary>
        public bool IsRequired { get; set; }
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool IsShow { get; set; }
    }
}
