using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class PageTemplateDataHelperExt
    {
        #region 模板json数据文件路径
        private static readonly string _PageContainerJsonPathFormat =Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"JsonV2","PageTemplate_PageContainer{0}.json");
        private static readonly string _PageItemsJsonPathFormat =Path.Combine(AppDomain.CurrentDomain.BaseDirectory , "JsonV2","PageTemplate_PageItems{0}.json");
        private static List<Tuple<string, string>> _TemplateJsonPaths
        {
            get
            {
                var list = new List<Tuple<string, string>>();
                for (var i = 1; i <= 4; i++)
                {
                    var pageContainerJsonPath = string.Format(_PageContainerJsonPathFormat, i);
                    var pageItemsJsonPath = string.Format(_PageItemsJsonPathFormat, i);
                    list.Add(new Tuple<string, string>(pageContainerJsonPath, pageItemsJsonPath));
                }
                return list;
            }
        }
        #endregion

        public static List<object> GetMiniIndexPageTemplates(Entity.Mall mall)
        {
            var retObjects = new List<object>();

            foreach(var jsonPathTuple in _TemplateJsonPaths)
            {
                var retObject = GetOneMiniIndexPageTemplate(mall.ID, mall.Name, jsonPathTuple.Item1, jsonPathTuple.Item2);
                retObjects.Add(retObject);
            }

            return retObjects;
        }

        private static object GetOneMiniIndexPageTemplate(long mallID, string mallName, string containerJsonPath, string pageItemsJsonPath)
        {
            // 小程序首页
            var platForm = PlatForm.WeixinMini;
            var pageType = PageType.IndexPage;

            // 页面整体
            var containerJson = File.ReadAllText(containerJsonPath);
            var page = JsonConvert.DeserializeObject<IndexPageDraft>(containerJson);
            page.MallID = mallID;
            page.MallName = mallName;
            page.PlatForm = platForm;
            page.PageType = pageType;

            // 组件
            var pageItemsJson = File.ReadAllText(pageItemsJsonPath);
            var exPageItemList = DeserializePageItemList(pageItemsJson);
            foreach (var item in exPageItemList)
            {
                (item as BasePageItem).MallID = mallID;
            }

            // 组装结果
            var vPage = new VPageDraft(page, exPageItemList, mallID, 0, "");
            object retObject = new
            {
                VPage = vPage,
                ResList = new List<SysfunctionRes>()
            };

            return retObject;
        }


        private static List<IPageItem> DeserializePageItemList(string strPageItemList)
        {
            var pageItemList = new List<IPageItem>();
            try
            {
                var jArray = JArray.Parse(strPageItemList);
                foreach (var jToken in jArray)
                {
                    IPageItem pageItem = null;

                    var pageAsse = (PageAsse)System.Enum.Parse(typeof(PageAsse), jToken["PageAsse"].ToString());
                    switch (pageAsse)
                    {
                        case PageAsse.Navigator:
                            pageItem = JsonConvert.DeserializeObject<IndexNavigatorDraft>(jToken.ToString());
                            break;

                        case PageAsse.FocusPhotos:
                            pageItem = JsonConvert.DeserializeObject<FocusPhotosDraft>(jToken.ToString());
                            break;

                        case PageAsse.Menu:
                            pageItem = JsonConvert.DeserializeObject<IndexMenuDraft>(jToken.ToString());
                            break;

                        case PageAsse.Row:
                        case PageAsse.LongGraph:
                            pageItem = JsonConvert.DeserializeObject<RowDraft>(jToken.ToString());
                            break;

                        case PageAsse.Article:
                            pageItem = JsonConvert.DeserializeObject<ArticlePageItemDraft>(jToken.ToString());
                            break;

                        case PageAsse.Activity:
                        case PageAsse.Discount:
                        case PageAsse.Integral:
                        case PageAsse.Member:
                        case PageAsse.DyLongGraph:
                        case PageAsse.GoodsFlow:
                            pageItem = JsonConvert.DeserializeObject<FlowPageItemDraft>(jToken.ToString());
                            break;

                        case PageAsse.Custom:
                            pageItem = JsonConvert.DeserializeObject<CustomPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_UserInfo:
                            pageItem = JsonConvert.DeserializeObject<UserInfoPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_UserCard:
                            pageItem = JsonConvert.DeserializeObject<UserCardPageItem>(jToken.ToString());
                            break;

                        case PageAsse.UC_UserCardPlus:
                            pageItem = JsonConvert.DeserializeObject<UserCardPlusPageItem>(jToken.ToString());
                            break;

                        case PageAsse.Empty:
                            pageItem = JsonConvert.DeserializeObject<EmptyPageItem>(jToken.ToString());
                            break;

                        default:
                            continue;
                    }

                    pageItemList.Add(pageItem);
                }
            }
            catch
            {
                return new List<IPageItem>();
            }

            return pageItemList;
        }

    }
}
