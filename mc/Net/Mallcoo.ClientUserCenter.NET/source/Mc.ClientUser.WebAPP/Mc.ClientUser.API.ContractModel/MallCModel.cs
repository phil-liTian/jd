using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    //[DataContract]
    public class MallCModel
    {
        public long ID { get; set; }
        /// <summary>
        ///地址
        /// </summary>
        //[DataMember( Name ="adr")]
        public string Address;
        /// <summary>
        /// 新浪微博
        /// </summary>
        //[DataMember(Name="si")]
        public string SinaWeibo;
        /// <summary>
        ///文字简介
        /// </summary>
        public string Desc;

        /// <summary>
        ///商城图片
        /// </summary>  
        //[DataMember(Name="p")]
        public string Photo;
        /// <summary>
        /// 商城名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// APP用户协议
        /// </summary>
        public string APPAgreement;
    }
}
