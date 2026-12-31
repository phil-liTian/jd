using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 前滩太古里 标签图片
    /// </summary>
    public class TGLTagContentRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        public long UID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }

    }

    /// <summary>
    /// 
    /// </summary>
    public class TGLTagContentModel
    {

        /// <summary>
        ///标签
        /// </summary>
        public List<TagModel> TagList { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }
    }

    /// <summary>
    /// tags
    /// </summary>
    public class TagModel
    {
        public string ID { get; set; }

        public string Name { get; set; }

    }



}
