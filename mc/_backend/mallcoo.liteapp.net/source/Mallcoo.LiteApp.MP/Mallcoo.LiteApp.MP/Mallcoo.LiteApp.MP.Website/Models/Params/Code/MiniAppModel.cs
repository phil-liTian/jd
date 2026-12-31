namespace Mallcoo.LiteApp.MP.Website.Models.Params.Code
{
    public class MiniAppModel
    {

        /// <summary>
        ///微信小程序
        /// </summary>
        public List<MiniAppItemModel> WxMiniApps;
        /// <summary>
        /// 支付宝小程序
        /// </summary>
        public List<MiniAppItemModel> AliMiniApps;
    }

    public class MiniAppItemModel {
        /// <summary>
        /// id
        /// </summary>
        public long Id { get; set; }


        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }
    }
}
