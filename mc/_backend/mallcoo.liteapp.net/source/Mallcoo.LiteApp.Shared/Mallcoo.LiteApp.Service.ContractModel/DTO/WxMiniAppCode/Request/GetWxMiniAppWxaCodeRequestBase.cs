using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetWxMiniAppWxaCodeRequestBase : RequestModel
    {
       
        /// <summary>
        /// 小程序码宽度
        /// </summary>
        public double CodeWidth { get; set; }

        /// <summary>
        /// 是否自动配置线条颜色，如果颜色依然是黑色，则说明不建议配置主色调
        /// </summary>
        public bool AutoColor { get; set; }

        /// <summary>
        /// 线条RGB颜色，AutoColor为false时候才生效
        /// </summary>
        public RGB LineColor { get; set; }

        /// <summary>
        /// 是否需要透明底色，为 true 时，生成透明底色的小程序码
        /// </summary>
        public bool IsHyaline { get; set; }

    }

    /// <summary>
    /// RGB三原色
    /// </summary>
    public class RGB
    {
        /// <summary>
        /// R
        /// </summary>
        public string Red { get; set; }

        /// <summary>
        /// G
        /// </summary>
        public string Green { get; set; }

        /// <summary>
        /// B
        /// </summary>
        public string Blue { get; set; }
    }
}
