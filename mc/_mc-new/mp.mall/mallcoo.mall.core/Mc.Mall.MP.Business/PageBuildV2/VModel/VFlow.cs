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
    public class VFlow : VPageItem
    {
        public VFlow(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
            : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<FlowPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as FlowPageItem;
            var model = PageItem as FlowPageItem;

            //update
            orginModel.TitlePhoto = model.TitlePhoto;
            orginModel.MarginTop = model.MarginTop;
            orginModel.CategoryID = model.CategoryID;
            orginModel.SubCategoryID = model.SubCategoryID;
            orginModel.ExhibitNum = model.ExhibitNum;
            orginModel.Attributes = model.Attributes;
            orginModel.BtnPhoto = model.BtnPhoto;
            orginModel.ProductDisplayStyle = model.ProductDisplayStyle;
            orginModel.ProductDataSource = model.ProductDataSource;
            orginModel.ShoppingChoiseClassify = model.ShoppingChoiseClassify;
            orginModel.ProductShowType = model.ProductShowType;
            orginModel.IsOpenDefray = model.IsOpenDefray;
            orginModel.SupportApplyList = model.SupportApplyList;
            orginModel.AlipayMallID = model.AlipayMallID;
            return orginModel;
        }
    }
}
