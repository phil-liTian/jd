using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Cache;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Business.Text;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniAppCode.Request;
using Mallcoo.LiteApp.Service.IRepository;
using Mallcoo.LiteApp.Service.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson.IO;
using System.Configuration;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(WxMiniAppCodeService))]
    public class WxMiniAppCodeService : BaseService
    {
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(null);
        private SchemaUtil schemaUtil = new SchemaUtil(null);
        private WxMiniAppRepository appRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private WxMiniAppAuthRepository wxMiniAppAuthRepository = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAuthRepository>();
        private WxMiniAppAuthRepository appAuthRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAuthRepository>();
        private WxMiniAppAccessTokenRepository accessTokenRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAccessTokenRepository>();
        private ShortMiniCodeRepository shortMiniCodeRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ShortMiniCodeRepository>();
        private static Dictionary<string, string> pathRules = new Dictionary<string, string>()
        {
            { ".*mallcoo.cn\\/a\\/tuan\\/(\\d*)\\/tuan\\/detail", "$1/tuan/detail"}
        };
        IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        public async Task<WxMiniAppWxaCodeModel> GetWxaCodeUnlimit(GetWxMiniAppWxaCodePathRequest param, string miniAppMainPath, bool isHandPath = true)
        {
            CheckParamMiniAppId(param.MiniAppId);
            CheckParamPath(param.MiniAppId);
            //这边增加一套逻辑，如果小程序没有授权，尝试使用小程序身份去获取
            var miniToken = await GetAndCheckMiniTokenAsync(param.MiniAppId);

            CheckCodeWidthParam(param);
            var miniApp = await appRep.GetWxMiniApp(param.MiniAppId);
            var imageBytes = await GetWxaCodeUnlimit(miniToken, miniAppMainPath, param, isHandPath);
            var base64Data = "";
            if (imageBytes != null)
            {
                base64Data = Convert.ToBase64String(imageBytes);
            }
            return new WxMiniAppWxaCodeModel()
            {
                ImageBASE64Data = base64Data
            };
        }

        /// <summary>
        /// 生成小程序码,没次数限制
        /// </summary>
        /// <param name="miniToken"></param>
        /// <param name="path"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<byte[]> GetWxaCodeUnlimit(string miniToken, string page, GetWxMiniAppWxaCodePathRequest param, bool isHandPath = true)
        {
            WxMiniAppGetWxaCodeUnlimitedRequest request = new WxMiniAppGetWxaCodeUnlimitedRequest()
            {
                access_token = miniToken,
                scene = isHandPath ? GetScene(param.Path) : param.Path,
                page = string.IsNullOrEmpty(page) ? "pages/index/index" : page,
                width = param.CodeWidth,
                auto_color = param.AutoColor,
                is_hyaline = param.IsHyaline
            };
            if (param.LineColor != null)
            {
                var lineColor = new Dictionary<string, object>();
                lineColor.Add("r", param.LineColor.Red);
                lineColor.Add("g", param.LineColor.Green);
                lineColor.Add("b", param.LineColor.Blue);
                request.line_color = lineColor;
            }

            var result = await sourceUtil.WxMiniAppGetWxaCodeUnlimited(request);
            return result;
        }

        private string GetScene(string path)
        {
            var result = "";
            var isFindRule = false;
            foreach (var pathRule in pathRules)
            {
                var rule = pathRule.Key;
                if (Regex.IsMatch(path, rule))
                {
                    var shortRule = pathRule.Value;
                    result = Regex.Replace(path, rule, shortRule);
                    isFindRule = true;
                    break;
                }
            }
            if (!isFindRule)
            {
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "参数Path找不到短域名");
            }
            if (result.Length > 32)
            {
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "参数Path短域名不能超过32");
            }
            return result;
        }

        /// <summary>
        /// 软件
        /// </summary>
        /// <param name="param"></param>
        /// <param name="miniAppMainPath"></param>
        /// <param name="indexPath"></param>
        /// <returns></returns>
        public async Task<WxMiniAppWxaCodeModel> GetWxaCode(GetWxMiniAppWxaCodeRequest param, string miniAppMainPath, string indexPath = "")
        {
            CheckParamMiniAppId(param.MiniAppId);
            var miniToken = await GetAndCheckMiniTokenAsync(param.MiniAppId);
            CheckCodeWidthParam(param);
            var miniApp = await appRep.GetWxMiniApp(param.MiniAppId);

            //这边单独写一个逻辑，如果小程序此时只能使用新的码，就切到新的码的功能，如果不是，继续保持原来的解决方案
            var path = CreatePath(miniApp, miniAppMainPath, indexPath);
            if (path?.Length > 128) ////如果长度过长，直接使用新版
            {
                //这边重新计算mallId，如果mallId传递了，就取外面的mallId，如果没有赋值，
                long mallId = param.MallId;
                if (mallId == 0)
                {
                    Regex reg = new Regex("\\d{5}");
                    if (long.TryParse(reg.Match(indexPath).Value, out mallId)) { }
                }

                //获取唯一key,如果长度大于128，indexPath肯定就不是空的
                var miniCode = await shortMiniCodeRepository.AddShortMiniCode(new ShortMiniCode()
                {
                    MallId = mallId,
                    OrignText = indexPath
                });

                //拿key去生成小程序码
                //这边暂定scene的规则是：m.mallcoo.cn/a/liteapp/10008/short/id
                string newPath = string.Format(LiteAppConfig.Get("ShortMiniCodePath"), mallId, miniCode.ID);
                var imageBytes2 = await GetWxaCodeUnlimit(miniToken, "pages/index/index", new GetWxMiniAppWxaCodePathRequest()
                {
                    Path = newPath,
                    AutoColor = param.AutoColor,
                    CodeWidth = param.CodeWidth,
                    IsHyaline = param.IsHyaline,
                    LineColor = param.LineColor,
                }, false);
                var base64Data2 = "";
                if (imageBytes2 != null)
                {
                    base64Data2 = Convert.ToBase64String(imageBytes2);
                }
                return new WxMiniAppWxaCodeModel()
                {
                    ImageBASE64Data = base64Data2
                };
            }
            var imageBytes = await GetWxaCode(miniToken, path, param);
            var base64Data = "";
            if (imageBytes != null)
            {
                base64Data = Convert.ToBase64String(imageBytes);
            }
            return new WxMiniAppWxaCodeModel()
            {
                ImageBASE64Data = base64Data
            };
        }

        public async Task<List<MallWxMiniAppWxaCodeModel>> GetMallWxaCodes(GetMallWxMiniAppWxaCodesRequest param, string miniAppMainPath)
        {
            CheckParamMallId(param.MallID);
            CheckCodeWidthParam(param);
            var appList = await GetAndCheckMallMiniAppList(param.MallID);
            var codeList = new List<MallWxMiniAppWxaCodeModel>();
            foreach (var app in appList)
            {
                try
                {
                    CheckParamMiniAppId(app.AppID);
                    var miniToken = await GetAndCheckMiniTokenAsync(app.AppID);
                    var path = CreatePath(app, miniAppMainPath, "", param.MallID);
                    var imageBytes = await GetWxaCode(miniToken, path, param);
                    var base64Data = "";
                    if (imageBytes != null)
                    {
                        base64Data = Convert.ToBase64String(imageBytes);
                    }
                    codeList.Add(new MallWxMiniAppWxaCodeModel()
                    {
                        AppId = app.AppID,
                        ImageBase64Datas = base64Data
                    });
                }
                catch (Exception ex)
                {
                    codeList.Add(new MallWxMiniAppWxaCodeModel()
                    {
                        AppId = app.AppID,
                        ImageBase64Datas = "",
                        ErrorMsg = ex.Message
                    });
                }
            }
            return codeList;
        }

        public async Task<GetMallWxMiniAppWxaCodeModel> GetMallWxaCode(GetMallWxMiniAppWxaCodeRequest param, string miniAppMainPath)
        {
            CheckParamMallId(param.MallID);
            CheckCodeWidthParam(param);
            var appList = await appRep.GetWxMiniAppList(param.MallID);
            if (appList.IsEmptyList())
            {
                var appAuthList = await appAuthRep.GetOpLiteAppList(param.MallID);
                if (appAuthList.IsEmptyList())
                {
                    throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeNoBind, "商场没有绑定小程序");
                }
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeNoRelease, "商场没有发布的小程序");
            }
            var app = appList.FirstOrDefault(x => x.MallID == param.MallID && !string.IsNullOrEmpty(x.Version) && x.Version != "系统中暂无此版本");
            if (app == null)
            {
                app = appList.FirstOrDefault(x => !string.IsNullOrEmpty(x.Version) && x.Version != "系统中暂无此版本");
                if (app == null)
                {
                    throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeNoRelease, "商场没有发布的小程序");
                }
            }
            CheckParamMiniAppId(app.AppID);
            var miniToken = await GetAndCheckMiniTokenAsync(app.AppID);
            var path = CreatePath(app, miniAppMainPath, "", param.MallID);
            var imageBytes = await GetWxaCode(miniToken, path, param);
            var base64Data = "";
            if (imageBytes != null)
            {
                base64Data = Convert.ToBase64String(imageBytes);
            }
            return new GetMallWxMiniAppWxaCodeModel()
            {
                ImageBASE64Data = base64Data
            };
        }


        /// <summary>
        /// 生成小程序码
        /// </summary>
        /// <param name="miniToken"></param>
        /// <param name="path"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<byte[]> GetWxaCode(string miniToken, string path, GetWxMiniAppWxaCodeRequestBase param)
        {
            WxMiniAppGetWxaCodeRequest request = new WxMiniAppGetWxaCodeRequest()
            {
                access_token = miniToken,
                path = path,
                width = param.CodeWidth,
                auto_color = param.AutoColor,
                is_hyaline = param.IsHyaline
            };
            if (param.LineColor != null)
            {
                var lineColor = new Dictionary<string, object>();
                lineColor.Add("r", param.LineColor.Red);
                lineColor.Add("g", param.LineColor.Green);
                lineColor.Add("b", param.LineColor.Blue);
                request.line_color = lineColor;
            }

            var result = await sourceUtil.WxMiniAppGetWxaCode(request);
            return result;
        }

        /// <summary>
        /// 创建参数path
        /// </summary>
        /// <param name="miniApp"></param>
        /// <param name="miniAppMainPath"></param>
        /// <returns></returns>
        private string CreatePath(WxMiniApp miniApp, string miniAppMainPath, string indexPath = "", long mallId = 0)
        {
            if (string.IsNullOrEmpty(indexPath) && mallId == 0)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "参数错误!");
            }
            if (string.IsNullOrEmpty(miniAppMainPath))
            {
                miniAppMainPath = "pages/index/index";
            }
            var qParam = "";
            if (!string.IsNullOrEmpty(indexPath))//有传进indexPath，就用传进来的
            {
                qParam = indexPath;
            }
            else if (miniApp != null && miniApp.ConfigParams != null && miniApp.ConfigParams.ContainsKey("homePageUrl") && !string.IsNullOrEmpty(miniApp.ConfigParams["homePageUrl"]))
            {//否则就从小程序配置里获取
                qParam = miniApp.ConfigParams["homePageUrl"];
                Regex reg = new Regex("\\d{5}");
                qParam = reg.Replace(qParam, mallId.ToString());
            }
            else //如果都没有就取默认的首页地址
            {
                //m.mallcoo.cn/a/home/10008
                string clientDomain = ConfigurationManager.AppSettings["ClientDomain"];
                qParam = clientDomain + "a/home/" + mallId;
            }
            var path = miniAppMainPath;
            if (!string.IsNullOrEmpty(qParam))
            {
                path = path + "?q=" + HttpUtility.UrlEncode(qParam);
            }
            return path;
        }

        /// <summary>
        /// 获取并验证小程序token
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        private async Task<string> GetAndCheckMiniTokenAsync(string miniAppId)
        {
            var miniToken = await GetMiniToken(miniAppId);
            if (string.IsNullOrEmpty(miniToken))
            {
                var miniAccessToken = await accessTokenRepo.GetByAppId(miniAppId);
                if (miniAccessToken == null || string.IsNullOrEmpty(miniAccessToken.AccessToken))
                {
                    throw new McException(Code.ApiReponseCode.ParameterError, "传入AppId不对，或者AppId未授权!");
                }
                return miniAccessToken.AccessToken;
            }
            return miniToken;
        }

        /// <summary>
        /// 验证参数小程序码宽度
        /// </summary>
        /// <param name="param"></param>
        private void CheckCodeWidthParam(GetWxMiniAppWxaCodeRequestBase param)
        {
            if (param.CodeWidth == 0)
            {
                param.CodeWidth = 430;
            }
            else if (param.CodeWidth > 1280 || param.CodeWidth < 280)
            {
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "参数二维码宽度超出范围280~1280!");
            }
        }

        /// <summary>
        /// 验证小程序
        /// </summary>
        /// <param name="miniToken"></param>
        private void CheckParamMiniAppId(string miniAppId)
        {
            if (string.IsNullOrEmpty(miniAppId))
            {
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "参数MiniAppId不能为空");
            }
        }

        /// <summary>
        /// 验证小程序
        /// </summary>
        /// <param name="miniToken"></param>
        private void CheckParamPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "参数Path不能为空");
            }
        }

        /// <summary>
        /// 验证参数MallId
        /// </summary>
        /// <param name="mallID"></param>
        private void CheckParamMallId(long mallID)
        {
            if (mallID <= 0)
            {
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "参数MallId无效");
            }
        }

        /// <summary>
        /// 获取商场所有有效的小程序，没有就抛出异常结束
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task<List<WxMiniApp>> GetAndCheckMallMiniAppList(long mallId)
        {
            var appList = await appRep.GetWxMiniAppList(mallId, true);
            if (appList == null || appList.Count <= 0)
                throw new McException(Code.ApiReponseCode.WxMiniAppGetWxaCodeFailt, "商场没有有效的小程序");
            return appList;
        }

        #region 

        public async Task<byte[]> CreateQRCode(string appId, string miniToken, string path, double width = 430)
        {
            WxMiniAppCreateQRCodeRequest request = new WxMiniAppCreateQRCodeRequest()
            {
                access_token = miniToken,
                path = path,
                width = width
            };
            var result = await sourceUtil.WxMiniAppCreateQRCode(request);
            return result;
        }


        public async Task<byte[]> GetWxaCodeUnlimited(string appId, string miniToken, string path, double width = 430)
        {
            WxMiniAppGetWxaCodeUnlimitedRequest request = new WxMiniAppGetWxaCodeUnlimitedRequest()
            {
                access_token = miniToken,
                scene = "a=1",//  string.Format("\"scene\":\"{0}\",", "所传参数内容1,所传参数内容2");//所要传的参数用,分看,scene: 'a=1'
                page = path,
                width = width
            };
            var result = await sourceUtil.WxMiniAppGetWxaCodeUnlimited(request);
            //if (result.errcode != 0)
            //{
            //    throw new McException(Code.ApiReponseCode.WxMiniAppCreateQRCodeFailt, "AppId:" + appId + ",Path: "+ "" + path +  ":" + result.errmsg);
            //}
            return result;

        }

        #endregion

        /// <summary>
        /// 生成短链接
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<string> GetShortUrl(GetWxaShortCodeRequest request)
        {
            if (request.MallId < 1 || string.IsNullOrEmpty(request.OrignText))
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            //获取唯一key
            var miniCode = await shortMiniCodeRepository.AddShortMiniCode(new ShortMiniCode()
            {
                MallId = request.MallId,
                OrignText = request.OrignText
            });

            //拿key去生成小程序码
            //这边暂定scene的规则是：m.mallcoo.cn/a/liteapp/10008/short/id
            return string.Format(LiteAppConfig.Get("ShortMiniCodePath"), request.MallId, miniCode.ID);
        }

        /// <summary>
        /// 添加小程序短码
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> AddShortCodeNoImage(GetWxaShortCodeRequest request)
        {
            string path = await GetShortUrl(request);
            return APIResponse<GetWxaShortCodeResponse>.Success(new GetWxaShortCodeResponse()
            {
                NewUrl = path
            });
        }

        /// <summary>
        /// 添加小程序短码
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> AddShortCode(GetWxaShortCodeRequest request)
        {
            string path = await GetShortUrl(request);
            var miniToken = await GetAndCheckMiniTokenAsync(request.AppId);
            var imageBytes = await GetWxaCodeUnlimit(miniToken, "pages/index/index", new GetWxMiniAppWxaCodePathRequest()
            {
                Path = path
            }, false);
            var base64Data = "";
            if (imageBytes != null)
            {
                base64Data = Convert.ToBase64String(imageBytes);
            }

            return APIResponse<GetWxaShortCodeResponse>.Success(new GetWxaShortCodeResponse()
            {
                NewUrl = path,
                Base64Image = base64Data
            });
        }

        /// <summary>
        /// 添加小程序短码
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeResponse>> AddShortCodeV2(GetWxaShortCodeRequest request)
        {
            string hash = TextUtil.HashText(request.OrignText+ request.MallId.ToString()+ request.AppId.ToString());
            var cacheKey = $"LiteApp:ShortCodeV2:{hash}";
            #region 取redis数据
            var imgUrl = "";
            try
            {
                imgUrl = distributedCache.Get(cacheKey);
            }
            catch (Exception)
            {
            }
            if (!string.IsNullOrEmpty(imgUrl)) {
                return APIResponse<GetWxaShortCodeResponse>.Success(new GetWxaShortCodeResponse()
                {
                    ImageUrl = imgUrl
                });
            }
            #endregion
            string path = await GetShortUrl(request);
            var miniToken = await GetAndCheckMiniTokenAsync(request.AppId);
            var imageBytes = await GetWxaCodeUnlimit(miniToken, "pages/index/index", new GetWxMiniAppWxaCodePathRequest()
            {
                Path = path
            }, false);
            var base64Data = "";
            if (imageBytes != null)
            {
                base64Data = Convert.ToBase64String(imageBytes);
            }
            if (!isJson(imageBytes)) {
                #region 存redis
                try
                {
                    var _ = Task.Run(() =>
                    {
                        var uploadRes = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadBase64(GlobalConfigContainerUtil.Instance().UploadBasePath, "data:image/png;base64," + base64Data, "sp_mall");
                        if (string.IsNullOrWhiteSpace(uploadRes.Item1))
                        {
                            distributedCache.Set(cacheKey, uploadRes.Item2, new TimeSpan(1, 0, 0));
                        }
                    });
                }
                catch (Exception)
                {

                }
                #endregion
            }
            return APIResponse<GetWxaShortCodeResponse>.Success(new GetWxaShortCodeResponse()
            {
                NewUrl = path,
                Base64Image = base64Data
            });
        }
        public bool isJson(byte[] imageBytes) {

            try
            {
                string responseText = Encoding.UTF8.GetString(imageBytes);
                var json = Newtonsoft.Json.JsonConvert.DeserializeObject<BaseResponse>(responseText);
                return json != null;
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 获取小程序码内容
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetWxaShortCodeOrignResponse>> GetShortCode(GetWxaShortCodeOrignRequest request)
        {
            string storageText = string.Empty;
            //参数判断
            if (request.Key < 1 || request.MallId < 1)
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            var result = await shortMiniCodeRepository.GetShortMiniCode(request.Key);
            if (result == null || result.MallId != request.MallId)
            {
                throw new McException(Code.ApiReponseCode.DataIsNull);
            }

            storageText = result.OrignText;
            try
            {
                //这边是获取新的地址，要获取原来的地址进行重新schema
                if (request.NewScheme && !string.IsNullOrEmpty(result.ShortOrignText))
                {
                    string shortOrignText = result.ShortOrignText;
                    //调用urlschema的接口
                    WxGenerateSchemeRequest schemeRequest = new WxGenerateSchemeRequest()
                    {
                        access_token = await GetMiniToken(result.AppId),
                        expire_time = result.IsExpire ? Convert.ToInt64(Business.Util.DateTimeToUnixtimeStamp(result.ExpireTime)) : 0,
                        is_expire = result.IsExpire,
                        expire_type = 0,
                        jump_wxa = new jump_wxa()
                        {
                            path = "pages/index/index",
                            query = "scene=" + shortOrignText
                        }
                    };

                    var result2 = await schemaUtil.UrlschemeGenerate(schemeRequest);
                    if (result2.errcode != 0)
                    {
                        throw new McException(Code.ApiReponseCode.Fail, "生成scheme失败:" + result2.errmsg);
                    }
                    storageText = result2.openlink;
                }
            }
            catch (Exception ex)
            {
                throw new McException(Code.ApiReponseCode.Fail, "生成scheme失败:超时," + ex.Message);
            }


            return APIResponse<GetWxaShortCodeOrignResponse>.Success(new GetWxaShortCodeOrignResponse()
            {
                OrignText = storageText
            });
        }

        /// <summary>
        /// url schema功能
        /// 这边注意一下：主要的功能是调用微信那边的urlschema的接口
        /// 注意短信中的功能一定要使用liteapp的url
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GenerateSchemeResponse>> GenerateScheme(GenerateSchemeRequest request)
        {
            //支持使用原始id来获取
            if (string.IsNullOrEmpty(request.AppId) && !string.IsNullOrEmpty(request.UserName))
            {
                var appAuth = await wxMiniAppAuthRepository.GetOpAppAuthMessageByUserName(request.UserName);
                if (appAuth != null)
                {
                    request.AppId = appAuth.Authorizer_Appid;
                }
            }

            if (string.IsNullOrEmpty(request.AppId) || string.IsNullOrEmpty(request.Url))
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            //插入短码的功能
            var miniCode = await shortMiniCodeRepository.AddShortMiniCode(new ShortMiniCode()
            {
                MallId = request.MallId,
                OrignText = request.Url
            });

            string path = string.Format(LiteAppConfig.Get("ShortMiniCodePath"), request.MallId, miniCode.ID);

            //调用urlschema的接口
            WxGenerateSchemeRequest schemeRequest = new WxGenerateSchemeRequest()
            {
                access_token = await GetMiniToken(request.AppId),
                expire_time = request.IsExpire ? Convert.ToInt64(Business.Util.DateTimeToUnixtimeStamp(request.ExpireTime)) : 0,
                is_expire = request.IsExpire,
                expire_type = 0,
                jump_wxa = new jump_wxa()
                {
                    path = "pages/index/index",
                    query = "scene=" + path
                }
            };

            var result = await schemaUtil.UrlschemeGenerate(schemeRequest);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.Fail, "生成scheme失败:" + result.errmsg);
            }

            var miniCodesSchema = await shortMiniCodeRepository.AddShortMiniCode(new ShortMiniCode()
            {
                MallId = request.MallId,
                OrignText = result.openlink,
                AppId = request.AppId,
                ShortOrignText = path,
                IsExpire = request.IsExpire,
                ExpireTime = request.ExpireTime
            });

            string pathSchema = string.Format(LiteAppConfig.Get("ShortMiniCodeEntirePath"), request.MallId, miniCodesSchema.ID);

            //这边插入数据库，添加schema的表，做url的短链：t.mallcoo
            var shortUrlRepository =  GlobalAppContext.ServiceProvider.GetRequiredService<IShortUrlRepository>();
            if (shortUrlRepository == null)
            {
                throw new McException(Code.ApiReponseCode.Fail, "短链功能初始化异常");
            }

            //生成短链功能
            var shortUrl = await shortUrlRepository.GetShortUrl(request.MallId, pathSchema);
            if (string.IsNullOrEmpty(shortUrl))
            {
                throw new McException(Code.ApiReponseCode.Fail, "短链功能生成失败");
            }

            return APIResponse<GenerateSchemeResponse>.Success(new GenerateSchemeResponse()
            {
                SchemaUrl = result.openlink,
                LiteAppUrl = shortUrl
            });
        }

        /// <summary>
        /// 生成猫酷短链接
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public  async Task<APIResponse<string>> GetMallShortUrl(GetMallShortUrlRequest request)
        {
            if (request.MallId < 1 || string.IsNullOrEmpty(request.OrignText))
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }

            //获取唯一key
            var miniCode = await shortMiniCodeRepository.AddShortMiniCode(new ShortMiniCode()
            {
                MallId = request.MallId,
                OrignText = request.OrignText
            });
            return APIResponse<string>.Success(string.Format(LiteAppConfig.Get("MallShortPath"), request.MallId, miniCode.Hash.Substring(0, 3), miniCode.ID));
        }
    }
}
