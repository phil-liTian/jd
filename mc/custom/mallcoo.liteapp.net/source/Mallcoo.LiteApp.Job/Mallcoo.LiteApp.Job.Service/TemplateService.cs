using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(TemplateService))]
    public class TemplateService
    {
        private TemplateRepository templateRepo = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();

        /// <summary>
        /// 获取最新稳定标准版模板
        /// </summary>
        /// <returns></returns>
        public async Task<Template> GetNewestStabilityTemplate()
        {
            var templateList = await templateRepo.GetNewestTemplateList();
            if (templateList != null && templateList.Count > 0)
            {
                var versionList = new List<string>();
                foreach (var item in templateList)
                {
                    item.Version = Regex.Replace(item.Version, @"0*(\d+)", "$1");//先去掉每段版本号前边的0，23.1
                    item.Version = Regex.Replace(item.Version, @"(\d+)", "00$1");//再给每个段子版本号的数字加上两个00,  0023.001 
                    item.Version = Regex.Replace(item.Version, @"0*(\d{3})", "$1");//然后将每个数字用它的后3位替换，023.001
                }
                //对version字段和OP_TemplateID字段排序，version字段权重大于OP_TemplateID
                templateList.Sort(delegate (Template template1, Template template2)
                {
                    //降序排列
                    return template2.Version.CompareTo(template1.Version) * 3 + template2.OP_TemplateID.CompareTo(template1.OP_TemplateID) * 2 + template2.ID.CompareTo(template1.ID);
                });

                var template = templateList.FirstOrDefault();
                template.Version = Regex.Replace(template.Version, @"0*(\d+)", "$1");//023.001，变回23.1
                return template;
            }
            return null;
        }
    }
}
