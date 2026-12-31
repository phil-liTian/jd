using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{

    #region 恒隆 查询 自助积分配置

    public class HLPointSettingRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }//商场编号
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }
    /// <summary>
    /// 自助积分配置
    /// </summary>
    public class HLPointSettingResponse : ResponseModel<HLPointSettingModel>
    {

    }
    /// <summary>
    /// 自助积分配置
    /// </summary>
    public class HLPointSettingModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 首页按钮名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 首页按钮图片
        /// </summary>
        public string HomeIcon { get; set; }

        /// <summary>
        /// 是否拍照积分
        /// </summary>
        public bool IsPhotoPoint { get; set; }

        /// <summary>
        /// 是否扫码积分
        /// </summary>
        public bool IsScanPoint { get; set; }

        /// <summary>
        /// v拍照积分描述
        /// </summary>
        public string PhotoContent { get; set; }

        /// <summary>
        /// 拍照积分图片
        /// </summary>
        public string PhotoIcon { get; set; }

        /// <summary>
        /// 扫码积分图片
        /// </summary>
        public string ScanIcon { get; set; }


        /// <summary>
        /// 扫码积分描述
        /// </summary>
        public string ScanContent { get; set; }



    }

    #endregion


}