using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 跑道协议配置
    /// </summary>
    public class RunwayAgreementConfigModel
    {
        /// <summary>
        ///主键ID
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 跑道介绍
        /// </summary>
        public string RunwayDesc { get; set; }
        /// <summary>
        ///是否每次均要授权
        /// </summary>
        public bool IsRealTimeAuth { get; set; } = false;
        /// <summary>
        /// 跑道图片
        /// </summary>

        public string RunwayPicture { get; set; }
        /// <summary>
        /// 协议
        /// </summary>
        public List<AgreementConfigModel> Agreements { get; set; }
        /// <summary>
        /// 是否确认
        /// </summary>

        public bool IsConfirm { get; set; }

        /// <summary>
        ///跑道协议下面一段
        /// </summary>
        public string RunwayDescV2 { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class AgreementConfigModel
    {
        /// <summary>
        /// 协议名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 协议内容
        /// </summary>
        public string Content { get; set; }
    }

}
