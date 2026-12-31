using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Model
{
    public class SwitchCrmModel
    {
        public long ID { get; set; } = 0;

        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 业务模块
        /// </summary>
        public int Business { get; set; }

        /// <summary>
        /// 商场开通服务
        /// </summary>
        public List<MallOpenServiceModel> ProviderList { get; set; }
    }


    public class MallOpenServiceModel {
        /// <summary>
        /// 服务提供商 
        /// </summary>
        public int ServiceProvider { get; set; }
        public string ServiceProviderStr { get; set; }

        /// <summary>
        /// 服务版本
        /// </summary>
        public int ServiceVersion { get; set; }

        /// <summary>
        /// 版本示意图
        /// </summary>
        public string VerDiagram { get; set; }

        /// <summary>
        /// 跟地址
        /// </summary>
        public string BaseUrl { get; set; }

        /// <summary>
        /// 基础参数设定
        /// </summary>
        public List<FixedParamDTO> ParamList { get; set; }

        /// <summary>
        /// 开通接口(其他业务使用)
        /// </summary>
        public List<string> SelectMethods { get; set; }

        /// <summary>
        /// 接口总数
        /// </summary>
        public int InterfaceCount { get; set; }

    }


    /// <summary>
    /// 
    /// </summary>
    public class FixedParamDTO
    {
        public FixedParamDTO() { }
        public FixedParamDTO(string name,string key,string value) {
            this.Name = name;
            this.Value = value;
            this.Key = key;
        }


        /// <summary>
        /// 参数名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 参数Key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 参数Value
        /// </summary>
        public string Value { get; set; }
    }

}
