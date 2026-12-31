using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// FuLuProductTemplateRequest
    /// </summary>
    public class FuluProductTemplateModel
    {
        /// <summary>
        /// 商品模板编号
        /// </summary>
        public string addressId { get; set; }

        /// <summary>
        /// 包括元素
        /// </summary>
        public string elementInfo { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string addressName { get; set; }

        /// <summary>
        /// 是否有区服
        /// </summary>
        public bool isServiceArea { get; set; }

        /// <summary>
        /// 游戏区服模板信息
        /// </summary>
        public string gameTplPreviewList { get; set; }
    }

    public class ElementInfo
    {
        /// <summary>
        /// 充值账号元素
        /// </summary>
        public List<InputInfo> Inputs { get; set; }

        /// <summary>
        /// 充值数量元素
        /// </summary>
        public ChargeNum ChargeNum { get; set; }
    }

    public class InputInfo
    {
        /// <summary>
        /// 元素类型,代表输入框
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 属性名称：ChargeAccount
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 标识名称，一般放在充值账号输入框前或输入框内做提示使用
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public string SortId { get; set; }
    }

    public class ChargeNum
    {

        /// <summary>
        /// 属性名称：ChargeNum
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 标识名称，一般放在充值账号输入框前或输入框内做提示使用
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 充值数量取值，一般会有三种模式：1:区间【1-1000】，2:分段【1│2│5│10│50│100│500】，3:综合，前两种模板的组合模式【1-10│20│30│50】
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 元素类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public string SortId { get; set; }

        /// <summary>
        /// 单位(非必填)，一般只做显示；例如:在某些游戏中有金币这样的虚拟币
        /// </summary>
        public Unit Unit { get; set; }
    }

    public class Unit
    {

        /// <summary>
        /// 换算前的单位，比如：100金币
        /// </summary>
        public string DefalutUnit { get; set; }

        /// <summary>
        /// 换算后的单位，比如：1元
        /// </summary>
        public string DefalutUnitAfter { get; set; }

        /// <summary>
        /// 换算比例，换算前的单位除以换算后的单位得来的：100
        /// </summary>
        public string DefalutUnitRatio { get; set; }
    }

    public class GameTplPreviewList
    {

        /// <summary>
        /// 第一个游戏名称
        /// </summary>
        public string ChargeGame { get; set; }

        /// <summary>
        /// 游戏列表，用于存储多个游戏名称
        /// </summary>
        public GameListInfo GameList { get; set; }
    }


    public class GameListInfo
    {
        /// <summary>
        /// 区
        /// </summary>
        public List<ChargeRegion> ChargeRegion { get; set; }

        /// <summary>
        /// 服
        /// </summary>
        public List<ChargeServer> ChargeServer { get; set; }

        /// <summary>
        /// 充值方式
        /// </summary>
        public List<ChargeType> ChargeType { get; set; }
    }

    public class ChargeRegion
    {

        /// <summary>
        /// 区名称
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// 服
        /// </summary>
        public List<ChargeServer> ChargeServer { get; set; }

        /// <summary>
        /// 充值方式
        /// </summary>
        public List<ChargeType> ChargeType { get; set; }
    }

    public class ChargeServer
    {
        /// <summary>
        /// 区名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 充值方式
        /// </summary>
        public List<ChargeType> ChargeType { get; set; }
    }

    public class ChargeType
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Code { get; set; }

    }
}
