using Mc.CatCoupon.Util;
using Mc.MessageCenter.Protocol.Std;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 消息中心服务
    /// </summary>
    [DependencyIoc(typeof(MallNewsMessageService))]
    public class MallNewsMessageService
    {
        //获取素材Id
        public async Task<string> GetMediaId(long mallId, string imgUrl)
        {
            try
            {
                var message = new UploadForeverMediaModel()
                {
                    MallId = mallId,
                    FileUrl = imgUrl
                };
                var respone = Mc.MessageCenter.Client.Std.NewsMessageService.Instance.UploadForeverMedia(message);
                if (respone != null && respone.Success)
                {
                    return respone.Data;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("素材上传失败，请重新上传素材！");
            }

            return "";
        }
    }
}
