using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class PageDemo
    {
        private static IndexPageDraftRepo pageDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }


        public static async Task Test2(string name = "page1")
        {
            long mallID = 10003;

            string strPage = "{\"PlatForm\":1,\"PageTemplateStyle\":1,\"PageSettingName\":\"" + name + "\",\"ThirdIndexUrl\":null,\"BottomMenu\":null,\"PageItemList\":null,\"PublishState\":0,\"IsActive\":false,\"MallName\":null,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null}";
            string strPageItemList = "[{\"NaviLeftStyle\":1,\"NaviLeftAlign\":1,\"NaviLeftPhoto\":\"\",\"NaviLeftText\":\"posbox测试商场\",\"NaviRightStyle\":2,\"NaviRightCustomerButton\":1,\"NaviRightPhoto\":null,\"NaviRightSysfunctionResID\":0,\"IsNaviFloat\":false,\"HasSideBar\":false,\"SideBar\":null,\"IsVertical\":null,\"IsCustomerSideBarMenuIcon\":false,\"SideBarOpenIcon\":null,\"SideBarCloseIcon\":null,\"SideBarTopStyle\":null,\"SideBarTopPhoto\":null,\"SideBarButtonStyle\":0,\"SideBarButtonList\":null,\"PublishState\":0,\"PageAsse\":5,\"PageAsseID\":0,\"PlatForm\":1,\"BgColor\":null,\"FontColor\":null,\"MarginTop\":0,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null,\"_pageItemIndex\":0,\"tmpSideBarButtonList\":[]},{\"IndexMenuStyle\":4,\"HasBackgroundPhoto\":false,\"BackgroundPhoto\":null,\"MenuItemList\":[{\"Photo\":\"sp_mall/b6/f4/24/5e-709a-47af-b89d-28d3ecd027ff.png\",\"Name\":\"商户列表\",\"SysfunctionResID\":0,\"ResDesc\":\"商户列表\",\"TargetPageType\":0,\"Type\":0,\"CategoryID\":0,\"CategoryName\":null,\"SubCategoryID\":0,\"SubCategoryName\":null,\"ActivityID\":0,\"ActivityName\":null,\"Url\":null,\"SysfunctionRes\":{\"CmsType\":1,\"Url\":null,\"OptionType\":2,\"OptionLevel1\":50,\"OptionLevel2\":51,\"CategoryID\":null,\"CategoryName\":null,\"SubCategoryID\":null,\"SubCategoryName\":null,\"RefID\":null,\"RefName\":null,\"JsEvent\":null,\"ResDesc\":\"商户>商户列表\",\"Usage\":0,\"PublishState\":0,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null,\"success\":true}},{\"Photo\":\"sp_mall/08/2f/34/91-1757-45c5-941b-f3a351c37282.png\",\"Name\":\"商场简介\",\"SysfunctionResID\":0,\"ResDesc\":\"商场简介\",\"TargetPageType\":0,\"Type\":0,\"CategoryID\":0,\"CategoryName\":null,\"SubCategoryID\":0,\"SubCategoryName\":null,\"ActivityID\":0,\"ActivityName\":null,\"Url\":null,\"SysfunctionRes\":{\"CmsType\":1,\"Url\":null,\"OptionType\":2,\"OptionLevel1\":120,\"OptionLevel2\":125,\"CategoryID\":null,\"CategoryName\":null,\"SubCategoryID\":null,\"SubCategoryName\":null,\"RefID\":null,\"RefName\":null,\"JsEvent\":null,\"ResDesc\":\"应用功能>商场简介\",\"Usage\":0,\"PublishState\":0,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null,\"success\":true}}],\"MallName\":null,\"PublishState\":0,\"PageAsse\":2,\"PageAsseID\":0,\"PlatForm\":1,\"BgColor\":null,\"FontColor\":null,\"MarginTop\":0,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null,\"_pageItemIndex\":1},{\"PageAsse\":9,\"MallID\":\"10003\",\"TemplateID\":107,\"TmplClass\":\"temp7\",\"Attributes\":[{\"Name\":\"margin-top\",\"Value\":\"1px\"}],\"Blocks\":[{\"Variables\":[{\"VarType\":4,\"Attributes\":[],\"ImgConstraint\":{\"WhType\":2,\"Width\":750,\"Height\":0,\"SugWidth\":750,\"SugHeight\":300,\"DisplayWidth\":750,\"DisplayHeight\":400,\"Size\":4,\"Remark\":null}},{\"VarType\":5,\"Attributes\":[],\"ImgConstraint\":null}],\"BlockType\":1,\"Contents\":[{\"DisplayWidth\":750,\"DisplayHeight\":400,\"Photo\":\"sp_mall/54/v1/rf/2f-412c-4679-8e27-74451d6f85aa.png\",\"Width\":\"750\",\"Height\":\"160\",\"SysfunctionRes\":{\"success\":true,\"err\":\"\",\"ID\":0,\"MallID\":\"10003\",\"CmsType\":\"1\",\"Url\":null,\"OptionType\":2,\"OptionLevel1\":\"10\",\"OptionLevel2\":\"11\",\"TypeLevel1\":1,\"TypeLevel2\":2,\"CategoryID\":null,\"SubCategoryID\":null,\"RefID\":null,\"RefName\":null,\"JsEvent\":null,\"ResDesc\":\"电影>影院列表\"},\"url\":\"//m-t.mallcoo.cn/a/movie/10003\"}],\"Animation\":null}],\"_pageItemIndex\":2}]";
            string strResList = "[null,{\"CmsType\":1,\"Url\":null,\"OptionType\":2,\"OptionLevel1\":50,\"OptionLevel2\":51,\"CategoryID\":null,\"CategoryName\":null,\"SubCategoryID\":null,\"SubCategoryName\":null,\"RefID\":null,\"RefName\":null,\"JsEvent\":null,\"ResDesc\":\"商户>商户列表\",\"Usage\":0,\"PublishState\":0,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null,\"success\":true},{\"CmsType\":1,\"Url\":null,\"OptionType\":2,\"OptionLevel1\":120,\"OptionLevel2\":125,\"CategoryID\":null,\"CategoryName\":null,\"SubCategoryID\":null,\"SubCategoryName\":null,\"RefID\":null,\"RefName\":null,\"JsEvent\":null,\"ResDesc\":\"应用功能>商场简介\",\"Usage\":0,\"PublishState\":0,\"ID\":0,\"MallID\":10003,\"Status\":1,\"CreateTime\":\"2017-11-15 10:35:08\",\"CreatorID\":0,\"Creator\":null,\"UpdateTime\":\"2017-11-15 10:35:08\",\"UpdatorID\":0,\"Updator\":null,\"success\":true}]";
            string strRowResList = "[{\"success\":true,\"err\":\"\",\"ID\":0,\"MallID\":\"10003\",\"CmsType\":\"1\",\"Url\":null,\"OptionType\":2,\"OptionLevel1\":\"10\",\"OptionLevel2\":\"11\",\"TypeLevel1\":1,\"TypeLevel2\":2,\"CategoryID\":null,\"SubCategoryID\":null,\"RefID\":null,\"RefName\":null,\"JsEvent\":null,\"ResDesc\":\"电影>影院列表\"}]";
            string strBottomResList = "";

            var pageBuilder = new PageBuilder(mallID, 139, "tt2", null);
            await pageBuilder.SaveDraft(strPage, strPageItemList, strResList, strRowResList, strBottomResList, "[]");
        }

        public static async Task Test()
        {
            long mallID = 10003;

            var sysResList = new List<SysfunctionRes>();
            var rowResList = new List<SysfunctionRes>();
            var bottomResList = new List<SysfunctionRes>();
            var pageBiz = new PageBuilder(mallID, 137, "tt1 chged", null);

            //var page = await pageDraftRepo.GetOne(445);
            var page = new IndexPageDraft() { MallID = mallID };
            var pageItemList = new List<IPageItem>();
            var x1 = getMenu();
            var x2 = getNavi();
            var x3 = getRow();
            pageItemList.Add(x1);
            pageItemList.Add(x2);
            pageItemList.Add(x3);

            page.PageItemList = pageItemList.Select(t => new PageItem() { PageAsse = t.PageAsse, PageAsseID = t.PageAsseID }).ToList();
            //await pageBiz.SaveDraft(page, pageItemList);
        }

        private static IndexMenuDraft getMenu(string c = "#101")
        {
            return new IndexMenuDraft() { BgColor = c } ;
        }

        private static IndexNavigatorDraft getNavi(string c = "#201")
        {
            return new IndexNavigatorDraft() { BgColor = c };
        }

        private static RowDraft getRow(string c = "#301")
        {
            return new RowDraft() { BgColor = c } ;
        }
    }
}
