using Mallcoo.LiteApp.Alipay;
using Mallcoo.LiteApp.AlipayEntity.Url;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.ShortCode;
using Mallcoo.LiteApp.Mp.Repository.lite;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.Service
{
    public class QRCodeBusinessConfigService
    {
        private QRCodeBusinessConfigRepository qrCodeRepo = GlobalAppContext.ServiceProvider.GetRequiredService<QRCodeBusinessConfigRepository>();

        private UniversalCodeRepository universalCodeRepository = GlobalAppContext.ServiceProvider.GetRequiredService<UniversalCodeRepository>();

        private ShortMiniCodeRepository shortMiniCodeRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ShortMiniCodeRepository>();

        private QRCodeUtil weixinqrcodeUtil = new QRCodeUtil(new LiteLogService());

        private AliQRCodeUtil aliQRCodeUtil = new AliQRCodeUtil(new LiteLogService());
        /// <summary>
        /// 获取二维码配置列表
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<QRCodeBusinessConfig>, long>> GetQrCodeConfigList(int pageIndex, int pageSize)
        {
            return await qrCodeRepo.GetPageList(pageIndex, pageSize);
        }


        /// <summary>
        /// 添加或更新普通二维码域名配置
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        public async Task AddOrUpdateQRCodeConfig(QRCodeBusinessConfig config)
        {
            if (string.IsNullOrEmpty(config.ID))
            {
                config.CreateTime = DateTime.Now;
                await qrCodeRepo.AddOne(config);
            }
            else
            {
                await qrCodeRepo.UpdateOne(config);
            }
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task DelQRCodeConfig(string Id, string username)
        {
            await qrCodeRepo.DeleteQrCodeConfig(Id, username);
        }

        /// <summary>
        /// 获取二维码域名规则
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<QRCodeBusinessConfig> GetQRCodeConfig(string ID)
        {
            return await qrCodeRepo.GetOne(ID);
        }

        /// <summary>
        /// 获取普通二维码域名配置列表
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<QRCodeBusinessConfig>, long>> GetQRCodeList(int pageIndex, int pageSize)
        {
            return await qrCodeRepo.GetQRCodeList(pageIndex, pageSize);
        }

        #region 通用码
        /// <summary>
        /// 添加小程序
        /// </summary>
        /// <param name="liteApp"></param>
        /// <returns></returns>
        public async Task AddUniversalCode(UniversalCode universalCode, string aliMiniToken, string wxMiniToken,string domainUrl)
        {
            if (await universalCodeRepository.exists(universalCode.WxMiniAppId,universalCode.AliMiniAppId)) {
                throw new McException(Code.ApiReponseCode.Error,
                   "规则已存在，请勿重复设置");
            }
            await universalCodeRepository.InsertAsync(universalCode);
            string prefixUrl = domainUrl + universalCode.ID + "/";
            #region 设置微信的普通二维码规则
            //1、设置小程序二维码规则
            QRCodeJumpAddRequest requestForQrCodeAdd = new QRCodeJumpAddRequest()
            {
                access_token = wxMiniToken,
                prefix = prefixUrl,
                permit_sub_rule = "1",
                path = "pages/index/index",
                open_version = "3",
                is_edit = "0"
            };

            var resultQrCode = await weixinqrcodeUtil.QRCodeJumpAdd(requestForQrCodeAdd);
            if (resultQrCode.errcode != 0 && resultQrCode.errcode != 85071) //85071 表示未发布
            {
                //删除配置
                await universalCodeRepository.DeteleOne(universalCode);
                //添加二维码规则失败
                throw new McException(Code.ApiReponseCode.QRCodeJumpAddFail,
                    resultQrCode.errcode + " " + resultQrCode.errmsg);
            }
            await QRCodeJumpPublish(requestForQrCodeAdd.prefix, wxMiniToken);
            #endregion
            #region 设置支付宝的二维码规则
            //添加通用码
            MiniQrcodeBindEntity miniQrcodeBindEntity = new MiniQrcodeBindEntity()
            {
                authToken = aliMiniToken,
                route_url = prefixUrl,
                mode = "FUZZY",
                page_redirection = "v/index/index"
            };

            var result = await aliQRCodeUtil.MiniQrcodeBind(miniQrcodeBindEntity);
            if (result.IsSuccess())
            {
                //更新配置
                await universalCodeRepository.updateAliRouteGroup(universalCode.ID, result.route_group);
            }
            else 
            {
                //删除配置
                await universalCodeRepository.DeteleOne(universalCode);
                //删除微信
                if (!string.IsNullOrEmpty(universalCode.WxMiniAppId)) {
                    //获取已设置的二维码规则
                    //获取已设置的二维码规则
                    QRCodeJumpGetRequest request = new QRCodeJumpGetRequest
                    {
                        access_token = wxMiniToken
                    };
                    QRCodeJumpGetResponse qrCodeRule = await weixinqrcodeUtil.QRCodeJumpGet(request);
                    if (qrCodeRule != null && qrCodeRule.Rule_List != null)
                    {
                        var rules = qrCodeRule.Rule_List.Where(l => l.prefix.Contains(prefixUrl)).ToList();
                        foreach (var rule in rules)
                        {
                            QRCodeJumpDeleteRequest requestForQrCodeDelete = new QRCodeJumpDeleteRequest()
                            {
                                access_token = wxMiniToken,
                                prefix = rule.prefix
                            };
                            var delResultQrCode = await weixinqrcodeUtil.QRCodeJumpDelete(requestForQrCodeDelete);
                            if (delResultQrCode.errcode != 0)
                            {
                                //删除二维码规则失败
                                throw new McException(Code.ApiReponseCode.QRCodeJumpDeleteFail,
                                    delResultQrCode.errcode + " " + delResultQrCode.errmsg);
                            }
                        }
                    }
                }
            }
            #endregion

        }

        //2、发布小程序二维码规则

        private async Task QRCodeJumpPublish(string prefix, string miniToken)
        {
            QRCodeJumpPublishRequest requestForQrCodePublish = new QRCodeJumpPublishRequest()
            {
                prefix = prefix,
                access_token = miniToken
            };

            var resultPublish = await weixinqrcodeUtil.QRCodeJumpPublish(requestForQrCodePublish);
            if (resultPublish.errcode != 0)
            {
                //发布二维码规则失败
                throw new McException(Code.ApiReponseCode.QRCodeJumpPublishFail,
                    resultPublish.errcode + " " + resultPublish.errmsg);
            }
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Pager<UniversalCode>> GetUniversalCodeList(long? MallID, int pageSize, int pageIndex)
        {
            return await universalCodeRepository.GetUniversalCodes(MallID, pageSize, pageIndex);
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task DelUniversalCode(long  Id)
        {
            var universalCode = await universalCodeRepository.GetUniversalCode(Id);
            if (universalCode == null)
            {
                //参数错误
                throw new McException(Code.ApiReponseCode.ParameterError, "");
            }
            await universalCodeRepository.DeteleOne(universalCode);
        }

        /// <summary>
        /// 生成猫酷短链接
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetUniversalUrl(long mallid ,string orignText)
        {
            if (mallid < 1 || string.IsNullOrEmpty(orignText))
            {
                throw new McException(Code.ApiReponseCode.ParameterError);
            }
            //获取唯一key
            var miniCode = await shortMiniCodeRepository.AddShortMiniCode(new ShortMiniCode()
            {
                MallId = mallid,
                OrignText = orignText
            });
            return miniCode.ID;
        }
        #endregion
    }
}
