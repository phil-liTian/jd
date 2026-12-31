using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity.MiniApp.jd;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Mp.Repository.lite;
using Mallcoo.LiteApp.Wechat;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public  class JdMiniAppConfigService
    {
        private JdMiniAppConfigRepository jdMiniAppConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<JdMiniAppConfigRepository>();
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());

        /// <summary>
        /// 新增或修改授权登录配置
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="mallID"></param>
        /// <param name="appID"></param>
        /// <param name="appSecrect"></param>
        /// <returns></returns>
        public async Task AddOrUpdateJdMiniAppConfig(JdMiniAppConfig config)
        {
            if (config.ID < 1)
            {
                await jdMiniAppConfigRepository.InsertAsync(config);
                return;
            }
            await jdMiniAppConfigRepository.updateOne(config);
        }

        /// <summary>
        /// 获取授权登录配置
        /// </summary>
        /// <param name="iD"></param>
        /// <returns></returns>
        public Task<JdMiniAppConfig> GetJdMiniAppConfig(long iD)
        {
            return jdMiniAppConfigRepository.GetAsync(iD);
        }

        /// <summary>
        /// 获取授权登录配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWord"></param>
        /// <param name=""></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<JdMiniAppConfig>, long>> GetJdMiniAppConfigList(long mallID, string keyWord, int pageIndex, int pageSize)
        {
            return await jdMiniAppConfigRepository.GetPageList(pageIndex, pageSize, mallID);
        }

        /// <summary>
        /// 删除小程序配置
        /// </summary>
        /// <param name="ConfigId"></param>
        /// <returns></returns>
        public async Task DeleteOne(long ConfigId)
        {
            await jdMiniAppConfigRepository.DeleteOne(ConfigId);
        }

        public async Task<AppScrectIsValidate> GetAppSecrectIsValidate(string appId, string appSecrect)
        {
            var response = await sourceUtil.SnsJscode2session(new WechatEnity.SnsJscode2sessionRequest()
            {
                AppId = appId,
                AppSecret = appSecrect
            });
            if (response.errcode != 0 && !response.errmsg.Contains("invalid code")) return AppScrectIsValidate.InValidate;
            return AppScrectIsValidate.Validate;
        }

        //public async Task UpdateIsCanGetToken(long id)
        //{
        //    var miniAppConfig = await jdMiniAppConfigRepository.GetAsync(id);
        //    if (miniAppConfig == null)
        //    {
        //        //参数错误
        //        throw new McException(Code.ApiReponseCode.ParameterError, "");
        //    }

        //    var isOpenGetToken = false;
        //    if ((!miniAppConfig.IsOpenGetToken.HasValue) || (miniAppConfig.IsOpenGetToken.HasValue && !miniAppConfig.IsOpenGetToken.Value))
        //    {
        //        //未开启改为开启
        //        isOpenGetToken = true;
        //    }
        //    else if (miniAppConfig.IsOpenGetToken.HasValue && miniAppConfig.IsOpenGetToken.Value)
        //    {
        //        //开启改为未开启
        //        isOpenGetToken = false;
        //    }
        //    //更新
        //    await jdMiniAppConfigRepository.UpdateIsCanGetToken(id, isOpenGetToken);
        //}
    }
}
