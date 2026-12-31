using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 三里屯销售请求
    /// </summary>
    public class SltSalesRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string Docno { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string StoreCode { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public string PageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public string PageSize { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return "MallID:" + MallID + ",UserID:" + UserID;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class SalesListModel
    {
        /// <summary>
        /// 
        /// </summary>
        public List<Sales> SalesList { get; set; }
        /// <summary>
        /// 总记录数
        /// </summary>
        public int count { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public SalesListModel()
        {
            SalesList = new List<Sales>();
            count = 0;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class Sales
    {
        /// <summary>
        /// 销售日期
        /// </summary>
        public string txdate { get; set; }
        /// <summary>
        /// 单号
        /// </summary>
        public string docno { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string storecode { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string storename { get; set; }
        /// <summary>
        /// 类型：0：销售，1：退货
        /// </summary>
        public string txtype { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class SaleDetailsModel
    {
        /// <summary>
        /// 
        /// </summary>
        public SaleDetailsModel()
        {
            tender = new List<TenderEntity>();
            items = new List<ItemEntity>();
        }
        public List<TenderEntity> tender { get; set; }
        public List<ItemEntity> items { get; set; }
        /// <summary>
        /// 销售日期
        /// </summary>
        public string txdate { get; set; }
        /// <summary>
        /// 单号
        /// </summary>
        public string docno { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string storecode { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string storename { get; set; }
        /// <summary>
        /// 类型：0：销售，1：退货
        /// </summary>
        public string txtype { get; set; }
        /// <summary>
        /// 收银机编号
        /// </summary>
        public string tillid { get; set; }
        /// <summary>
        /// 收银员编号
        /// </summary>
        public string cashier { get; set; }
        /// <summary>
        /// 该笔销售获得积分
        /// </summary>
        public string bonusearn { get; set; }
        /// <summary>
        /// 会员当前积分
        /// </summary>
        public string currentbonus { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string vipcode { get; set; }
    }

    public class TenderEntity
    {
        /// <summary>
        /// 付款方式
        /// </summary>
        public string tenderdesc { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public string baseamount { get; set; }
        /// <summary>
        /// 付款金额
        /// </summary>
        public string payamount { get; set; }
        /// <summary>
        /// 找零金额
        /// </summary>
        public string zlamount { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ItemEntity
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public string itemorgid { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string itemdesci { get; set; }
        /// <summary>
        /// 商品数量
        /// </summary>
        public string qty { get; set; }
        /// <summary>
        /// 商品金额
        /// </summary>
        public string amount { get; set; }
        public string itemdis { get; set; }
        public string totaldis { get; set; }
    }
}
