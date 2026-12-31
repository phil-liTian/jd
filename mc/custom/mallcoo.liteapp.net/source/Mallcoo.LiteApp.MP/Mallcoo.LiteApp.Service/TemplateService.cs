using Mallcoo.LiteApp.Alipay;
using Mallcoo.LiteApp.AlipayEntity.SourceCode;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Configuration;
using System.Text.RegularExpressions;

namespace Mallcoo.LiteApp.Service
{
    public class TemplateService
    {
        private TemplateRepository templateRepo = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();
        private static TemplateUtil templateUtil = new TemplateUtil(new LiteLogService());
        //private static string access_token = "12345678";


        /// <summary>
        /// 添加模板
        /// </summary>
        /// <param name="desc"></param>
        /// <param name="extjson"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Template> AddTemplate(string version, string desc, long configID, long oP_TemplateID)
        {
            var template = new Template()
            {
                Desc = desc,
                Version = version,
                ConfigID = configID,
                OP_TemplateID = oP_TemplateID,
                Creator = "",
                Updator = "",
                State = State.Enable
            };

            await templateRepo.InsertAsync(template);

            return template;
        }

        /// <summary>
        /// 更新小程序模板的类型
        /// </summary>
        /// <returns></returns>
        public async Task UpdateTemplateType()
        {
            await templateRepo.UpdateTemplateType();
        }

        /// <summary>
        /// 添加或更新模板
        /// </summary>
        /// <param name="id"></param>
        /// <param name="version"></param>
        /// <param name="desc"></param>
        /// <param name="configID"></param>
        /// <param name="oP_TemplateID"></param>
        /// <returns></returns>
        public async Task AddOrUpdateTemplate(Template template)
        {
            if (template.ID < 1)
            {
                await templateRepo.AddOne(template);
            }
            else
            {
                await templateRepo.UpdateOne(template);
            }
        }

        /// <summary>
        /// 获取模板
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Template> GetTemplate(long id)
        {
            return templateRepo.GetAsync(id);
        }

        /// <summary>
        /// 获取模板列表
        /// </summary>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Template>, long>> GetTemplateList(int pageIndex, string version, int pageSize, string desc, bool isStanded = true, bool isStabiity = false, MiniAppType miniAppType = MiniAppType.None)
        {
            var restult = await templateRepo.GetTemplateList(pageIndex, version, pageSize, desc, isStanded, isStabiity, miniAppType);
            return restult;
        }

        public async Task<Template> GetLastestTemplate()
        {
            var templateList = await templateRepo.GetListAsync(x => x.IsDel == false, null, x => x.ID, SortType.Descending);
            if (templateList != null && templateList.Count > 0)
            {
                return templateList.First();
            }
            return null;
        }

        /// <summary>
        /// 删除模板
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Template> DeleteTemplate(long id)
        {
            return templateRepo.FindOneAndUpdateAsync(x => x.ID == id, s => s.Set(x => x.State, State.Delete)
            .Set(x => x.IsDel, true)
            .Set(x => x.Updator, "")
            .Set(x => x.LastUpdateTime, DateTime.Now));
        }

        public async Task<bool> GetIsStandardTemplate(long id)
        {
            var templateInfo = await templateRepo.GetAsync(id);
            if (templateInfo == null)
            {
                return false;
            }
            var reg = new Regex(@"^\d+(\.\d+)+$");
            if (reg.IsMatch(templateInfo.Version)) return true;
            return false;
        }

        ///// <summary>
        ///// 获取草稿
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //public async Task<TemplateManager> GetDraft(string id)
        //{
        //    var templateRes = await templateUtil.GetTempleTemplate(new TemplateManagerRequest() { access_token = access_token });
        //    if (templateRes.errcode == 0)
        //    {
        //        return templateRes.draft_list.Where(x => x.draft_id == id).FirstOrDefault();
        //    }

        //    return null;
        //}



        /// <summary>
        /// 修改小程序模板稳定性
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public async Task UpdateStabiityAttribute(long templateId)
        {
            var templateInfo = await templateRepo.GetAsync(templateId);
            if (templateInfo == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }

            var isStabiity = false;
            if ((!templateInfo.IsStabiity.HasValue) || (templateInfo.IsStabiity.HasValue && !templateInfo.IsStabiity.Value))
            {
                //非稳定版本改为稳定版本
                isStabiity = true;
            }
            else if (templateInfo.IsStabiity.HasValue && templateInfo.IsStabiity.Value)
            {
                //稳定版本改为非稳定版本
                isStabiity = false;
            }
            //更新小程序模板是否可跳转小程序
            await templateRepo.UpdateStabiityAttribute(templateId, isStabiity);
        }


        /// <summary>
        /// 获取最新稳定标准版模板
        /// </summary>
        /// <returns></returns>
        public async Task<Template> GetNewestStabilityTemplate()
        {
            var templateList = await templateRepo.GetNewestTemplateList();

            if (templateList != null && templateList.Count > 0)
            {

                List<string> versionList = new List<string>();

                foreach (var item in templateList)
                {
                    item.Version = Regex.Replace(item.Version, @"0*(\d+)", "$1");
                    item.Version = Regex.Replace(item.Version, @"(\d+)", "00$1");//先给每个IP的数字加上00  
                    item.Version = Regex.Replace(item.Version, @"0*(\d{3})", "$1");//然后将每个数字用它的后3位替换
                }
                //对version字段和OP_TemplateID字段排序，version字段权重大于OP_TemplateID
                templateList.Sort(delegate (Template template1, Template template2)
                {
                    //降序排列
                    return template2.Version.CompareTo(template1.Version) * 3 + template2.OP_TemplateID.CompareTo(template1.OP_TemplateID) * 2 + template2.ID.CompareTo(template1.ID);
                });

                var template = templateList.FirstOrDefault();
                template.Version = Regex.Replace(template.Version, @"0*(\d+)", "$1");
                return template;
            }
            return null;
        }


        #region 开放平台模板管理

        /// <summary>
        /// 获取开放平台模板列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<TemplateList>> GetOPTemplateList(string opToken)
        {
            GetTemplateListRequest request = new GetTemplateListRequest()
            {
                access_token = opToken
            };
            var response = await templateUtil.GetTemplateList(request);
            if (response.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.GetOpTemplateListFail, response.errmsg);
            }
            return response.template_list.OrderByDescending(x => x.create_time).ToList();
        }


        /// <summary>
        /// 获取开放平台模板列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<AppVersionInfo>> GetAliOPTemplateList(string opToken)
        {
            var response = await aliSourceCodeUtil.MiniVersionListQuery(new MiniVersionListQueryEntity()
            {
                authToken = opToken
            });
            if (response.code != "10000")
            {
                throw new McException(Code.ApiReponseCode.GetOpTemplateListFail, response.msg);
            }
            return response.app_version_infos.OrderByDescending(x => x.create_time).ToList();
        }

        /// <summary>
        /// 删除开放平台模板
        /// </summary>
        /// <param name="opToken"></param>
        /// <returns></returns>
        public async Task DeleteOPTemplate(string opToken, string template_id)
        {
            DeleteTemplateRequest request = new DeleteTemplateRequest()
            {
                access_token = opToken,
                template_id = template_id,
            };
            var response = await templateUtil.DeleteTemplate(request);
            if (response.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.DeleteOpTemplateFail, response.errmsg);
            }
        }

        AliSourceCodeUtil aliSourceCodeUtil = new AliSourceCodeUtil(new LiteLogService());
        AliAuthUtil aliAuthUtil = new AliAuthUtil(new LiteLogService());

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<TemplateManager>> GetDraftList(string access_token)
        {
            var templateRes = await templateUtil.GetTempleTemplate(new TemplateManagerRequest() { access_token = access_token });
            if (templateRes.errcode == 0)
            {
                return templateRes.draft_list.OrderByDescending(x => x.create_time).ToList();
            }
            return new List<TemplateManager>();
        }

        /// <summary>
        /// 获取草稿列表
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<AppVersionInfo>> GetAliDraftList(string access_token)
        {
            var response = await aliSourceCodeUtil.MiniVersionListQuery(new AlipayEntity.SourceCode.MiniVersionListQueryEntity()
            {
                appId = ConfigurationManager.AppSettings["AliTemplateMiniAppId"],
                authToken = access_token
            });
            return response.app_version_infos.OrderByDescending(l => l.app_version).ToList();
        }


        /// <summary>
        /// 将草稿箱的草稿选为小程序代码模版
        /// </summary>
        /// <param name="opToken"></param>
        /// <param name="draft_id"></param>
        /// <returns></returns>
        public async Task AddDraftToTemplate(string opToken, long draft_id)
        {
            AddTemplateRequest request = new AddTemplateRequest()
            {
                access_token = opToken,
                draft_id = draft_id,
            };
            var response = await templateUtil.AddTemplate(request);
            if (response.errcode != 0)
            {
                if (response.errcode == 85064)
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, "找不到草稿");
                }
                else if (response.errcode == 85065)
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, "模板库已满");
                }
                else
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, response.errmsg);
                }

            }
        }

        #endregion





    }
}
