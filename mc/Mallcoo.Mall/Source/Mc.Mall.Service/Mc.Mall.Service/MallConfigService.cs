using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;

namespace Mc.Mall.Service
{
    public class MallConfigService
    {
        private static MallConfigRepo mallConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepo>(); }
        }

        private static InternationalMobileCodeRepo InterMobileCodeRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<InternationalMobileCodeRepo>();
            }
        }

        public static async Task<GetMallConfigResponse> GetMallConfig(GetMallConfigRequest request)
        {
            var res = new GetMallConfigResponse();
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallConfig == null)
            {
                res.Code = 0;
                res.Message = "找不到商场配置信息";
                return res;
            }
            var model = new MallConfigModel();
            model.IsRegVerifiCode = mallConfig.IsRegVerifiCode;
            model.IsUseBlockMap = mallConfig.IsUseBlockMap;//街区地图
            model.IsCheckPhoneForLogin = mallConfig.IsCheckPhoneForLogin;//是否开启猫管家登录手机号验证
            model.IsUseFengMap = false;
            if (mallConfig.ProductModuleList != null && mallConfig.ProductModuleList.Count > 0)
            {
                var map = mallConfig.ProductModuleList.Where(x => x.ModuleCode == "Map").FirstOrDefault();
                if (map != null)
                {
                    var mapversion = mallConfig.ProductModuleList.Where(x => x.ParentID == map.ID).FirstOrDefault();
                    if (mapversion!=null) {
                        model.ModuleCode = mapversion.ModuleCode;
                    }
                    if (!string.IsNullOrEmpty(mapversion.ModuleCode) && mapversion.ModuleCode == "FengNiao3D")
                    {
                        model.IsUseFengMap = true;
                    }
                    else if (!string.IsNullOrEmpty(mapversion.ModuleCode) && mapversion.ModuleCode == "ThirdMap")
                    {
                        model.ThirdMapUrl = mapversion.ModelUrl;
                    }
                    else if (!string.IsNullOrEmpty(mapversion.ModuleCode) && mapversion.ModuleCode == "BaseNavigate2.0")
                    {
                        model.LiteAppPluginVersion = mapversion.LiteAppPluginVersion;
                        model.LiteAppPluginAppID = mapversion.LiteAppPluginAppID;
                        model.LiteAppPluginUrl = mapversion.LiteAppPluginUrl;
                        model.H5Url = mapversion.ModelUrl;
                    }
                }
            }
            model.IsInternationalMobileNumber = mallConfig.IsInternationalMobileNumber;
            model.InternationalMobileIDList = mallConfig.InternationalMobileIDList;
            model.IsAllowChangeMobile = mallConfig.IsAllowChangeMobile;
            model.IsChangeAccount = mallConfig.IsChangeAccount;
            model.IsGroup = mallConfig.IsGroup;
            model.HasPasswordForVerify = mallConfig.HasPasswordForVerify;
            model.PasswordForVerify = mallConfig.PasswordForVerify;
            model.OauthLogin = mallConfig.OauthLogin;
            res.Data = model;
            return res;
        }

        /// <summary>
        ///获取国际手机号代码集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetInterMobileCodeResponse> GetInterMobileCode(GetInterMobileCodeRequest request)
        {
            GetInterMobileCodeResponse res = new GetInterMobileCodeResponse();
            res.Data = new List<InternationalMobileCodeModel>();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var list = await InterMobileCodeRepo.GetList(request.IDList);
            if (list != null && list.Count > 0)
            {
                list.ForEach(t => res.Data.Add(new InternationalMobileCodeModel()
                {
                    ID = t.ID,
                    Name = t.Name,
                    ENName = t.ENName,
                    AbbreviationName = t.AbbreviationName,
                    Code = t.Code,
                    Order = t.Order,
                    TimeDifference = t.TimeDifference
                }));
            }

            return res;
        }

    }
}
