using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Business.PageBuildV2.ViewModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    /// <summary>
    /// 页面管理C端Json数据处理
    /// </summary>
    public static class PageCDataHelper
    {
        public static string GetCDataJson(VPage vPage, PageJsonSettings settings, bool inMP)
        {
            var timeFormat = new IsoDateTimeConverter();
            timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

            var cdatas = GetCData(vPage, settings, inMP);
            var finalVModel = new
            {
                Page = vPage.Page,
                ExItemList = cdatas
            };
            var finalJson = JsonConvert.SerializeObject(finalVModel, timeFormat);
            return finalJson;
        }
        public static List<Entity.BasePageItem> GetCData(VPage vPage, PageJsonSettings settings, bool inMP)
        {
            var res = new List<Entity.BasePageItem>();
            var mallID = vPage.Page.MallID;

            string imageDomain = settings.ImageDomain;
            string noImageSrc = settings.NoImageSrc;
            string ucCenterUrl = settings.UcSiteDomain + mallID + "/center";
            string imgKoubei = settings.ImgKoubei;
            string imgLoading = settings.ImgLoading;

            //SetFinalUrl
            vPage.SetFinalUrl((tMallID, resIDs) =>
            {
                var result = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = mallID,
                    SysfunctionResIDList = resIDs
                });
                if (result.Code == (int)Code.CodeEnum.Success && result.Data != null)
                {
                    var dict = result.Data.Select(t => new Tuple<long, string, Enum.MSysfunctionList?>(t.SysfunctionResID, t.Url, t.TarOption)).ToDictionary((t) => { return t.Item1; });
                    return dict;
                }
                return new Dictionary<long, Tuple<long, string, Enum.MSysfunctionList?>>();
            });

            var pageType = vPage.Page.PageType;
            var exPageItemList = vPage.ExItemList;

            //全屏模式
            SetCFullScreen(exPageItemList);

            foreach (var exPageItem in exPageItemList)
            {
                var resItem = exPageItem as Entity.BasePageItem;

                switch (exPageItem.PageAsse)
                {
                    case Enum.PageAsse.Navigator:
                        resItem = (exPageItem as Entity.IndexNavigator).GetCData(ucCenterUrl);
                        break;
                    case Enum.PageAsse.Row:
                        resItem = new RowCDataHandler().GetCData((exPageItem as Row), inMP, imageDomain, noImageSrc);
                        break;
                    case Enum.PageAsse.Article:
                        (resItem as Entity.ArticlePageItem).Content = System.Web.HttpUtility.HtmlEncode((resItem as Entity.ArticlePageItem).Content);
                        break;

                    default:
                        break;
                }

                //uc
                //if (pageType != PageType.UCPage)
                //{
                //    res.Add(resItem);
                //    continue;
                //}
                switch (exPageItem.PageAsse)
                {
                    case Enum.PageAsse.UC_UserInfo:
                        resItem = (exPageItem as Entity.UserInfoPageItem).GetCData(imageDomain);
                        break;

                    case Enum.PageAsse.UC_UserCard:
                        resItem = (exPageItem as Entity.UserCardPageItem).GetCData(imgKoubei, imgLoading);
                        break;

                    case Enum.PageAsse.Menu:
                        //resItem = (exPageItem as Entity.IndexMenu).GetCData(pageType,imageDomain);
                        //break;
                        var currentMenu = (exPageItem as Entity.IndexMenu);
                        int[] userMenberPageAsses = new int[] { 101, 102, 103 };
                        if (currentMenu.IndexMenuStyle.HasValue && userMenberPageAsses.Contains((int)currentMenu.IndexMenuStyle.Value))
                        {
                            resItem = (exPageItem as Entity.IndexMenu).GetCData(pageType, imageDomain);
                        }
                        break;

                    case Enum.PageAsse.Empty:
                        resItem = (exPageItem as Entity.EmptyPageItem).GetCData();
                        break;

                    default:
                        break;
                }

                res.Add(resItem);
            }

            return res;
        }


        private static void SetCFullScreen(List<Entity.IPageItem> pageItemList)
        {
            //全屏模式：页面只有一个组件且是滚屏，或者只有两个组件一个滚屏一个导航，且滚屏又选了全屏样式时为true
            Entity.IndexNavigator navi = null;
            Entity.FocusPhotos fp = null;
            if (pageItemList.Count == 1 && pageItemList[0] != null && pageItemList[0].PageAsse == Enum.PageAsse.FocusPhotos)
            {
                fp = pageItemList[0] as Entity.FocusPhotos;
            }
            else if (pageItemList.Count == 2 && pageItemList[0] != null && pageItemList[0].PageAsse == Enum.PageAsse.Navigator
                && pageItemList[1] != null && pageItemList[1].PageAsse == Enum.PageAsse.FocusPhotos)
            {
                navi = pageItemList[0] as Entity.IndexNavigator;
                fp = pageItemList[1] as Entity.FocusPhotos;
            }

            if (fp != null)
            {
                fp.IsFull = fp.FocusPhotoStyle == Enum.PageFocusPhotoStyle.BannerFullScreen;
                if (navi != null)
                {
                    navi.IsNaviFloat = true;
                }
            }
        }
    }

    /// <summary>
    /// 页面管理C端Json数据处理
    /// </summary>
    public class RowCDataHandler
    {
        //获取row组件所需数据。inMP在MP后台的预览有做些特殊处理
        public RowViewModel GetCData(Row row, bool inMP, string imageDomain, string noImgSrc)
        {
            RowViewModel res = Mc.Util.ModelConverter.ConvertObject<Row, RowViewModel>(row);
            res.IsFull = false;
            res.inMP = inMP;
            res.textFloatClass = row.IsTextFloat ? "tempmask" : "";
            res.Blocks = new List<Block>();
            res.TitleBlocks = new List<Block>();//标题block列表
            res.DyBlocks = new List<Block>();
            res.VDyBlocks = new List<Block>();
            res.VDyTitleBlocks = new List<Block>();
            var mpUrlMark = inMP ? "#" : "";//防止后台点击链接跳转或异常

            //row css style
            res.ClassEx = this.GetClassEx(row.Attributes);
            res.WholeStyle = this.GetWholeStyle(row.Attributes);//整体样式

            var imgType = (row.TemplateID != 5 && row.TemplateID != 7 && row.TemplateID != 14) ? 1 : 3;
            for (var m = 0; m < row.Blocks.Count; m++)
            {
                BlockViewModel blockEx = Mc.Util.ModelConverter.ConvertObject<Block, BlockViewModel>(row.Blocks[m]);
                switch (blockEx.BlockType)
                {
                    case BlockType.Normal:
                        res.Blocks.Add(blockEx);
                        break;
                    case BlockType.Title:
                        res.TitleBlocks.Add(blockEx);
                        break;
                    case BlockType.ScrollHorz:
                        res.DyBlocks.Add(blockEx);
                        break;
                    case BlockType.ScrollVert:
                        res.VDyBlocks.Add(blockEx);
                        break;
                    case BlockType.ScrollVert_Title:
                        res.VDyTitleBlocks.Add(blockEx);
                        break;
                    default:
                        break;
                }

                for (var ci = 0; ci < blockEx.Contents.Count; ci++)
                {
                    blockEx.Contents[ci] = GetContentViewModel(blockEx.Contents[ci], row.TmplClass, mpUrlMark, inMP, imageDomain, imgType, noImgSrc);
                }

                //动态列表为空时后台展现处理
                if (inMP && (blockEx.BlockType == BlockType.ScrollHorz || blockEx.BlockType == BlockType.ScrollVert) && blockEx.Contents.Count == 0)
                {
                    var emContent = this.GetDyEmptyContent(blockEx.Variables, noImgSrc);
                    blockEx.Contents.Add(emContent);
                    if (row.TemplateID == 120 || row.TemplateID == 121)
                    {
                        blockEx.Contents.Add(emContent);
                    }
                }

                //block css style
                blockEx.Styles = GetBlockStyles(blockEx, m == 0);
            }

            SetDyInfo(res.DyBlocks, inMP);

            return res;
        }

        private ContentViewModel GetContentViewModel(Content oriContent, string tmplClass, string mpUrlMark, bool inMP, string imageDomain, int imgType, string noImgSrc)
        {
            ContentViewModel content = Mc.Util.ModelConverter.ConvertObject<Content, ContentViewModel>(oriContent);
            content.Url = !string.IsNullOrEmpty(content.Url) ? mpUrlMark + content.Url : "";
            var photoSrc = ImgUrlHelper.FormatImgUrl(imageDomain, content.Photo, content.Width.HasValue ? content.Width.Value : 0, content.Height.HasValue ? content.Height.Value : 0, imgType);
            content.photoSrc = !string.IsNullOrEmpty(content.Photo) ? photoSrc : (inMP ? noImgSrc : "");
            content.TimeRegion = content.StartTime.HasValue && content.EndTime.HasValue ? content.StartTime.Value.ToString("yyyy-MM-dd") + "～" + content.EndTime.Value.ToString("yyyy-MM-dd") : "";
            var width = !string.IsNullOrEmpty(content.Photo) && content.Width > 0 ? content.Width.Value : content.DisplayWidth;
            var height = !string.IsNullOrEmpty(content.Photo) && content.Height > 0 ? content.Height.Value : content.DisplayHeight;
            content._Width = width;
            content._Height = height;
            content.divStyle = height <= 0 ? "" : ("padding-top:" + (height * 1.0) / (width > 0 ? width : height) * 100 + "%;");
            if (tmplClass == "temp24" || tmplClass == "temp25")
            {
                if (width > 0)
                {
                    content.divStyle += "width:" + width * 1.0 / 2 + "px;";
                }
                if (height > 0)
                {
                    content.divStyle += "height:" + height * 1.0 / 2 + "px;";
                }
            }
            return content;
        }

        private string GetClassEx(List<Entity.PageBuild.Attribute> attrs)
        {
            var classEx = "";
            if (attrs == null)
            {
                return classEx;
            }
            foreach (var item in attrs)
            {
                if (item.Name == "margin-between")
                {
                    if (item.Value == "1px")
                    {
                        classEx = "imgstyle1";
                    }
                    else if (item.Value == "10px")
                    {
                        classEx = "imgstyle2";
                    }
                    break;
                }
            }
            return classEx;
        }

        private string GetWholeStyle(List<Entity.PageBuild.Attribute> attrs)
        {
            var style = "";
            if (attrs == null)
            {
                return style;
            }
            foreach (var item in attrs)
            {
                //if (item.Name == "margin-top") {
                style += item.Name + ":" + item.Value + ";";
                //}
            }
            return style;
        }

        private Dictionary<string, string> GetBlockStyles(BlockViewModel blockEx, bool isFirstBlock)
        {
            //dynamic blockStyles = new
            //{
            //    Title = "",
            //    SubTitle = "",
            //    Remark = "",
            //    TimeRegion = "",
            //    CountDown = "",
            //};
            var blockStyles = new Dictionary<string, string>();
            blockStyles.Add("Title", "");
            blockStyles.Add("SubTitle", "");
            blockStyles.Add("Remark", "");
            blockStyles.Add("TimeRegion", "");
            blockStyles.Add("CountDown", "");

            if (blockEx == null || blockEx.Variables == null)
            {
                return blockStyles;
            }

            foreach (var item in blockEx.Variables)
            {
                //$(blockEx.Variables).each(function(index, item) {
                var style = GetAttrStyle(item.Attributes);
                if (blockEx.BlockType == BlockType.Title && style.IndexOf("color:;") >= 0 && isFirstBlock)
                {//标题默认颜色
                    style = style.Replace("color:;", "color:#f37474;");
                }
                switch (item.VarType)
                {
                    case VariableType.Title://标题
                        blockStyles["Title"] = style;
                        break;
                    case VariableType.SubTitle://副标题
                        blockStyles["SubTitle"] = style;
                        break;
                    case VariableType.Remark://备注
                        var i0 = style.IndexOf("color:");
                        if (i0 >= 0)
                        {
                            var i1 = style.IndexOf(";", i0 + 6);
                            if (i1 >= 0)
                            {
                                style = style.Substring(0, i1) + " !important" + style.Substring(i1);
                            }
                        }
                        blockStyles["Remark"] = style;
                        break;
                    case VariableType.TimeRegion://活动开始结束时间
                        blockStyles["TimeRegion"] = style;
                        break;
                    case VariableType.CountDown://倒计时
                        blockStyles["CountDown"] = style;
                        break;

                    default:
                        break;
                }
                //});
            }
            return blockStyles;
        }

        private ContentViewModel GetDyEmptyContent(List<Variable> vars, string noImgSrc)
        {
            var content = new ContentViewModel() { photoSrc = noImgSrc, Url = "" };
            if (vars == null)
            {
                return content;
            }
            foreach (var item in vars)
            {
                if (item.VarType == VariableType.Photo && item.ImgConstraint != null)
                {
                    content.DisplayWidth = item.ImgConstraint.DisplayWidth;
                    content.DisplayHeight = item.ImgConstraint.DisplayHeight;
                    var width = content.DisplayWidth;
                    var height = content.DisplayHeight;
                    content.divStyle = height <= 0 ? "" : ("padding-top:" + height * 1.0 / (width > 0 ? width : height) * 100 + "%;");
                    return content;
                }
            }
            return content;
        }

        //根据属性值生成css style
        private string GetAttrStyle(List<Entity.PageBuild.Attribute> attrs)
        {
            var style = "";
            if (attrs == null)
            {
                return style;
            }
            foreach (var item in attrs)
            {
                style += item.Name + ":" + item.Value + ";";
            }
            return style;
        }

        //设置动态内容的信息
        private void SetDyInfo(List<Block> dyBlocks, bool inMP)
        {
            if (dyBlocks == null || dyBlocks.Count == 0)
            {
                return;
            }
            for (var m = 0; m < dyBlocks.Count; m++)
            {
                var block = dyBlocks[m] as BlockViewModel;
                block._SlideCount = block.Animation != null ? block.Animation.SlideCount : 0;

                var isVert = block.Animation != null && block.Animation.Direction == SlideDirection.Vert ? true : false;
                block._DirectionClass = isVert ? "tmpl-slide-vert" : "tmpl-slide-horz";
                //上下滚动图片最高值
                var vertMaxHeight = 0;
                if (isVert)
                {
                    for (var ci = 0; ci < block.Contents.Count; ci++)
                    {
                        var content = block.Contents[ci] != null ? block.Contents[ci] as ContentViewModel : new ContentViewModel();
                        var hg = content._Height > 0 ? content._Height : content.DisplayHeight;
                        if (hg > vertMaxHeight)
                        {
                            vertMaxHeight = hg;
                        }
                    }
                }
                if (inMP && vertMaxHeight > 0)
                {//后台预览宽为320
                    vertMaxHeight = vertMaxHeight * 640 / 750;
                }
                if (inMP)
                {
                    block._HeightStyle = isVert && vertMaxHeight > 0 ? "height:" + vertMaxHeight * 1.0 / 2 + "px;" : "";
                }
                else
                {
                    block._HeightStyle = isVert && vertMaxHeight > 0 ? "height:" + vertMaxHeight * 1.0 / 2 * 2 / 75 + "rem;" : "";//*2/75是将px转换为rem
                }

            }
        }
    }

    public static class NaviCDataHandler
    {
        public static NaviViewModel GetCData(this Entity.IndexNavigator pageItem, string ucCenterUrl)
        {
            var vm = Mc.Util.ModelConverter.ConvertObject<Entity.IndexNavigator, NaviViewModel>(pageItem);
            vm._CenterUrl = ucCenterUrl;
            return vm;
        }
    }

    public static class UserInfoCDataHandler
    {
        public static UserInfoViewModel GetCData(this Entity.UserInfoPageItem pageItem, string imageDomain)
        {
            var vm = Mc.Util.ModelConverter.ConvertObject<Entity.UserInfoPageItem, UserInfoViewModel>(pageItem);
            var photoSrc = ImgUrlHelper.FormatImgUrl(imageDomain, vm.UserInfoBgPhoto, 750, 0, 3);
            vm._UserInfoBgPhotoUrl = !string.IsNullOrEmpty(vm.UserInfoBgPhoto) ? photoSrc : "";

            //buttonlist
            var buttonList = vm.ButtonList;
            if (buttonList==null || buttonList.Count < 3)
            {
                vm._DisplayBtnCount = 0;
            }
            else
            {
                vm._DisplayBtnCount = (buttonList[0].Display ? 1 : 0) + (buttonList[1].Display ? 1 : 0) + (buttonList[2].Display ? 1 : 0);
            }

            //buttonlistext
            var buttonListExt = vm.ButtonListExt;
            if (buttonListExt != null)
            {
                foreach(var button in buttonListExt)
                {
                    button.PhotoFullSrc = ImgUrlHelper.FormatImgUrl(imageDomain, button.Photo);
                }
            }


            return vm;
        }
    }

    public static class UserCardCDataHandler
    {
        public static UserCardViewModel GetCData(this Entity.UserCardPageItem pageItem,string imgKoubei, string imgLoading)
        {
            var vm = Mc.Util.ModelConverter.ConvertObject<Entity.UserCardPageItem, UserCardViewModel>(pageItem);
            vm._ImgKoubei = imgKoubei;
            vm._ImgLoading = imgLoading;
            return vm;
        }
    }

    public static class UcMenuCDataHandler
    {
        public static IndexMenuViewModel GetCData(this Entity.IndexMenu pageItem, PageType pageType, string imageDomain)
        {
            var vm = Mc.Util.ModelConverter.ConvertObject<Entity.IndexMenu, IndexMenuViewModel>(pageItem);
            var itemList = vm.MenuItemList;
            if (itemList==null)
            {
                return vm;
            }
            if (vm.IndexMenuStyle == Enum.IndexMenuStyle.TwoLevel_UpDown)
            {
                var classCol = GetColClass(itemList.Count, vm.ButtonNumPerRow, pageType);
                if (!classCol.Contains("col-md"))
                {
                    classCol = classCol.Replace("col", "col-md");
                }
                vm._ClassCol = classCol;
            }
            vm._PhotoSrc = ImgUrlHelper.FormatImgUrl(imageDomain, vm.Photo, 92, 92, 3);

            foreach (var menuItem in itemList)
            {
                var menuItemVM = Mc.Util.ModelConverter.ConvertObject<Entity.MenuItem, MenuItemViewModel>(menuItem);
                menuItemVM._PhotoSrc = ImgUrlHelper.FormatImgUrl(imageDomain, menuItemVM.Photo, 92, 92, 3);
            }
            return vm;
        }

        private static string GetColClass(int count,int colNum, PageType pageType)
        {
            var classCol = "col-3";
            if (colNum == 0)
            {
                if (count > 8 || count == 5)
                {
                    classCol = "col-5";
                }
                else if (count > 6 || count == 4)
                {
                    classCol = "col-4";
                }
                else
                {
                    classCol = "col-3";
                }
            }
            else
            {
                classCol = "col-" + colNum;
            }

            if (pageType ==  PageType.UCPage)
            {
                classCol = classCol.Replace("col", "col-md");
            }
            return classCol;
        }
    }

    public static class EmptyPageItemCDataHandler
    {
        public static EmptyPageItemViewModel GetCData(this Entity.EmptyPageItem pageItem)
        {
            return Mc.Util.ModelConverter.ConvertObject<Entity.EmptyPageItem, EmptyPageItemViewModel>(pageItem);
        }
    }
}
