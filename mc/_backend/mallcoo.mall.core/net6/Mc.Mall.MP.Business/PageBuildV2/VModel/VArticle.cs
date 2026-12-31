using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VArticle : VPageItem
    {
        public VArticle(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
            : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<ArticlePageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as ArticlePageItem;
            var model = PageItem as ArticlePageItem;

            //update
            orginModel.Content = model.Content;

            return orginModel;
        }
    }
}
