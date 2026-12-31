using Mc.MPUserIdentity.AuthService.HostCore.Filters;
using Mc.MPUserIdentity.ContractModel;
using Mc.OPService.ContractModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService.HostCore.Controllers
{
    public class ScanCodeController : BaseApiController
    {
        /// <summary>
        /// 微信回调
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.HttpPost]
        public WeixinContentResponse CallBackScanMPUserCode()
        {
            ///返回数据
            var result = new WeixinContentResponse();
            //返回dto
            var contentDTO = new WeixinContentDTO();
            contentDTO.MsgType = ResponseMsgType.News;
            Article article = new Article();
            article.Description = ConfigurationManager.AppSettings["PicDesc"];
            article.PicUrl = ConfigurationManager.AppSettings["PicUrl"];
            article.Title = "快来激活猫管家商户工具吧";
            article.Url = ConfigurationManager.AppSettings["ScanCodeUrl"];
            var articleList = new List<Article>();
            articleList.Add(article);
            contentDTO.ArticleList = articleList;

            result.Code = OPService.Code.CodeEnum.Success;
            result.Data = contentDTO;
            return result;
        }
    }
}
