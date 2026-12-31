using System.Collections.Generic;

namespace Mc.Custom.MP.WebSite.Models.JinMaoTags
{
    public class MallTagsModel
    {
        public string TagID { get; set; }
        public string TagName { get; set; }
        /// <summary>
        /// 是否禁用
        /// </summary>
        public bool Disable { get; set; } = false;
    }

    public class MallTagsTypeModel
    {
        public int TagTypeID { get; set; }
        public string TagTypeName { get; set; }
        public List<MallTagsModel> MallTags { get; set; }
        public MallTagsTypeModel()
        {
            MallTags = new List<MallTagsModel>();
        }
    }

    public class TagsNameList {
        public string TagName { get; set; }
    }

}