using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TemplateType = Mc.Mall.Enum.PageBuild.TemplateType;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public static class DataDict
    {
        /// <summary>
        /// 属性字典
        /// </summary>
        public static Dictionary<int, string> AttributeDict = new Dictionary<int, string>()
        {
            {1,"margin-top" },
            {2,"margin-left" },
            {5,"margin-between" },
            {11,"font-size" },
            {12,"color" },
            {13,"text-align" },
        };

        /// <summary>
        /// 图文模板类型字典
        /// </summary>
        public static Dictionary<TemplateType, string> TemplateTypeDict = new Dictionary<TemplateType, string>()
        {
            { TemplateType.Photo,"图片模板" },
            { TemplateType.RichText,"图文模板" },
            { TemplateType.Dynamic,"动态模板" },
            //{ TemplateType.LessPhoto,"少图模板" },
            //{ TemplateType.Photo3,"三图模板" },
            //{ TemplateType.Photo4,"四图模板" },
            //{ TemplateType.MorePhoto,"多图模板" },
            { TemplateType.Title,"标题模板" },
        };
    }
}
