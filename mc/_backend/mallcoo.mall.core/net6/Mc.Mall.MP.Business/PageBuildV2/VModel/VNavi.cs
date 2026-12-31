using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using Mc.Mall.MP.Repository;
using Mc.Mall.Enum;
using Newtonsoft.Json;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VNavi : VPageItem
    {
        public VNavi(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel) 
            :base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<IndexNavigator>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as IndexNavigator;
            var model = PageItem as IndexNavigator;

            //update
            orginModel.NaviLeftStyle = model.NaviLeftStyle;
            orginModel.NaviLeftAlign = model.NaviLeftAlign;
            orginModel.NaviLeftPhoto = model.NaviLeftPhoto;
            orginModel.NaviLeftText = model.NaviLeftText;

            orginModel.NaviRightStyle = model.NaviRightStyle;
            orginModel.NaviRightCustomerButton = model.NaviRightCustomerButton;
            orginModel.NaviRightPhoto = model.NaviRightPhoto;
            orginModel.SysfunctionResID = model.SysfunctionResID;
            orginModel.ResDesc = model.ResDesc;

            orginModel.IsNaviFloat = model.IsNaviFloat;

            //侧边栏
            orginModel.HasSideBar = model.HasSideBar;
            orginModel.SideBar = model.SideBar;
            orginModel.IsVertical = model.IsVertical;
            orginModel.IsCustomerSideBarMenuIcon = model.IsCustomerSideBarMenuIcon;
            orginModel.SideBarOpenIcon = model.SideBarOpenIcon;
            orginModel.SideBarCloseIcon = model.SideBarCloseIcon;
            orginModel.SideBarTopStyle = model.SideBarTopStyle;
            orginModel.SideBarTopPhoto = model.SideBarTopPhoto;
            orginModel.SideBarButtonStyle = model.SideBarButtonStyle;
            orginModel.SideBarButtonList = model.SideBarButtonList;
            orginModel.SideBarContent = model.SideBarContent;
            orginModel.PublishState = model.PublishState;
            orginModel.MallIDList = model.MallIDList;
            orginModel.SideBarStyle4Content = model.SideBarStyle4Content;

            return orginModel;
        }

        protected override List<ISysfunctionRes> GetResList()
        {
            var model = PageItem as IndexNavigator;
            var itemList = model.SideBarButtonList;
            var iResList = model.HasSideBar && itemList != null ? itemList.Select(t => t as ISysfunctionRes).ToList() : new List<ISysfunctionRes>();

            var modelIRes = model as ISysfunctionRes;
            if (modelIRes != null)
            {
                iResList.Insert(0, modelIRes);
            }
            return iResList;
        }

        protected override List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            var model = orgPageItem as IndexNavigator;
            if (model == null)
            {
                return null;
            }
            var itemList = model.SideBarButtonList;
            var orgResIDList = model.HasSideBar && itemList != null ? itemList.Select(t => t.SysfunctionResID).ToList() : new List<long>();
            
            //navi right res
            orgResIDList.Insert(0, model.SysfunctionResID);
            return orgResIDList;
        }
    }
}
