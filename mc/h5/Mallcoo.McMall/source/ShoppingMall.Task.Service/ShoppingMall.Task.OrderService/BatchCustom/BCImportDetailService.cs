using Mc.HF.ContractModels;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Task.Repository.BatchCustom;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    ///  批量定制单 商品导入记录
    /// </summary>
    public class BCImportDetailService
    {
        #region GetInstance
        private static Lazy<BCImportDetailService> _instance = new Lazy<BCImportDetailService>(() => new BCImportDetailService());
        public static BCImportDetailService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        BCImportDetailRepository bCImportDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<BCImportDetailRepository>();

        #endregion

        private string baseUrl = WebConfig.CBase_Url;
        private readonly string postUrl = "api/dawn/puppeteer/h5screenshot";
        private readonly string url = "a/view/shopping/showImg?data=";

       

        /// <summary>
        /// 更新寄语合成图
        /// </summary>
        /// <param name="env"></param>
        /// <returns></returns>
        public async Task<JobResponse> UpdateWishImg() {
            var result = new JobResponse();
            var list= bCImportDetailRep.GetList(x => x.ImportStatus == Enum.BatchCustom.BCImportStatus.UnPreImg, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Descending, limit: 10);
            if (list.Count == 0) {
                return result;
            }
            try
            {
                foreach (var item in list)
                {
                    var wishTitleImg = await GetImg(item.WishTitle, 2, item.Year, item.WTFont, "");
                    var wishContentImg = await GetImg(item.WishContent, 3, "", item.WCFont, item.WCFontSize);
                    bCImportDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.WishTitleImg, wishTitleImg).Set(t => t.WishContentImg, wishContentImg).Set(t=>t.ImportStatus,Enum.BatchCustom.BCImportStatus.UnGenerate));
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.ToString();
            }
           
            return result;

        }

        /// <summary>
        /// 生成图片时的字体 大小
        /// </summary>
        private Dictionary<string, string> dictFontSizeObj = new Dictionary<string, string> {
            { "S_22","0"},
            { "S_26","33"},
            { "S_30","66"},
            { "S_34","99"},
        };

        /// <summary>
        /// type == 2 是主标题 type ==3 是寄语
        /// </summary>
        /// <param name="wish"></param>
        /// <param name="type"></param>
        /// <param name="year"></param>
        /// <param name="fontType"></param>
        /// <param name="fontSize"></param>
        /// <returns></returns>
        private async Task<string> GetImg(string wish, int type = 3, string year = "", string fontType = "", string fontSize = "")
        {
            var text = wish.Replace("\r", "").Replace("\n", "<br/>");
            var data = new
            {
                type = type,
                text = HttpUtility.UrlEncode(text).Replace("+", "%20"),
                year = year,
                fontType = fontType,
                fontSize = dictFontSizeObj.ContainsKey("S_" + fontSize) ? dictFontSizeObj["S_" + fontSize] : fontSize
            };

            var obj = new
            {
                url = baseUrl + url + HttpUtility.UrlEncode(JsonConvert.SerializeObject(data)),
                className = "part" + type
            };
            var resStr = await HttpHelper.PostAsync(baseUrl + postUrl, JsonConvert.SerializeObject(obj));
            var res = JsonConvert.DeserializeObject<MedalResponse<string>>(resStr);
            return res.Data;
        }
    }
}
