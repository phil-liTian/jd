using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VMenu : VPageItem
    {
        public VMenu(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel) 
            :base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<IndexMenu>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as IndexMenu;
            var model = PageItem as IndexMenu;

            orginModel.IndexMenuStyle = model.IndexMenuStyle;
            orginModel.HasBackgroundPhoto = model.HasBackgroundPhoto;
            orginModel.BgChoise = model.BgChoise;
            orginModel.BgColor = model.BgColor;
            orginModel.ButtonNumPerRow = model.ButtonNumPerRow;
            orginModel.Name = model.Name;
            orginModel.Photo = model.Photo;
            orginModel.PhotoWidth = model.PhotoWidth;
            orginModel.PhotoHeight = model.PhotoHeight;
            orginModel.MenuItemList = model.MenuItemList;

            orginModel.PublishState = model.PublishState;

            return orginModel;
        }

        protected override List<ISysfunctionRes> GetResList()
        {
            var model = PageItem as IndexMenu;
            var itemList = model.MenuItemList;
            var iResList = itemList != null ? itemList.Select(t => t as ISysfunctionRes).ToList() : null;
            return iResList;
        }

        protected override List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            var model = orgPageItem as IndexMenu;
            if (model == null)
            {
                return null;
            }
            var itemList = model.MenuItemList;
            var orgResIDList = itemList != null ? itemList.Select(t => t.SysfunctionResID).ToList() : null;
            return orgResIDList;
        }

    }
}
