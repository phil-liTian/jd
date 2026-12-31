using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Service.IRepository;
using Mc.MessageCenter.Client.Std;
using Raven.Rpc.HttpProtocol;

namespace Mallcoo.LiteApp.ClientWrap
{
    /// <summary>
    /// 短码功能
    /// </summary>
    [DependencyIoc(typeof(IShortUrlRepository))]
    public class ShortUrlClientWrapRepository : IShortUrlRepository
    {
        static ShortUrlClientWrapRepository()
        {
            //消息中心client
            string MessageServiceDomain = GlobalConfigContainerUtil.Instance().MessageServiceDomain;
            var ShortUrlServiceClient = new RpcHttpClient(MessageServiceDomain);
            ShortUrlService.Init(ShortUrlServiceClient);
        }

        /// <summary>
        /// 生成短链功能
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orignUrl"></param>
        /// <returns></returns>
        public async Task<string> GetShortUrl(long mallId, string orignUrl)
        {
            var shortUrl = string.Empty;
            var result = await ShortUrlService.Instance.GenerateShortUrl(new Mc.MessageCenter.Protocol.Std.GenerateShortUrlRequest()
            {
                MallId = mallId,
                OrginUrl = orignUrl,
                ShortUrlSupplier = MessageCenter.Enum.Std.ShortUrlSupplier.JD
            });
            if (result.Code == 1 && result.Data != null)
            {
                shortUrl = result.Data.ShortUrl;
            }
            return shortUrl;
        }
    }
}
