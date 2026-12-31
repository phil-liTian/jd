using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using ShoppingMall.Inventory.Helper;
using ShoppingMall.Inventory.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ShoppingMall.Inventory
{
    /// <summary>
    /// 第三方接口统一调用类
    /// </summary>
    public class ItemInventory
    {
        /// <summary>
        /// 锁定库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="saleList">需要锁定的商品信息集合</param>
        /// <param name="strStoreCode">店铺号</param>
        /// <param name="orderTime">交易时间</param>
        /// <param name="strreservationdocno">锁定库存单号（OrderNo）</param>
        /// <param name="strVipCode">会员号（商场的会员卡号 没有为空）</param>
        /// <returns></returns>
        public Result Reservation(long mid, List<Sales> saleList, string strStoreCode, DateTime orderTime, string strreservationdocno, string strVipCode)
        {
            Result result = new Result();
            if (saleList.Count == 0)
            {
                result.Code = CodeEnum.SalesIsNull;
                result.Message = "没有需要锁定的货品清单";
                return result;
            }
            try
            {
                //交易日期(日期格式YYYYMMDD)
                string strSalesDate_YYYYMMDD = orderTime.ToString("yyyyMMdd");
                //交易时间(时间格式HHMISS)
                string strSalesTime_HHMISS = orderTime.ToString("HHmmss");
                StringBuilder sb_Item = new StringBuilder();
                foreach (var sale in saleList)
                {
                    sb_Item.Append("{" + string.Format("{0},{1}", sale.SkuCode, sale.Quantity) + "},");
                }
                string strItems = sb_Item.ToString().TrimEnd(',');
                var requestObjs = new List<string>() {
                strStoreCode,
                strSalesDate_YYYYMMDD,
                strSalesTime_HHMISS,
                strreservationdocno,
                strVipCode,
                strItems
                };
                var ret = MallCardOutSideHelper.Any(mid, "AnyReservation", requestObjs);
                if (ret.m == 1)
                {
                    if (!ret.d.IsSuccess)
                    {
                        throw new Exception(ret.d.ExceptionMessage);
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 取消锁定库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strStoreCode">店铺号</param>
        /// <param name="orderTime">交易时间</param>
        /// <param name="strreservationdocno">锁定库存单号（原始请求锁定库存的单号）</param>
        /// <returns></returns>
        public Result<Tuple<string, string>> CancelReservation(long mid, string strStoreCode, DateTime orderTime, string strreservationdocno)
        {
            //item1:Request,item2:response
            Result<Tuple<string, string>> result = new Result<Tuple<string, string>>();
            try
            {
                //交易日期(日期格式YYYYMMDD)
                string strSalesDate_YYYYMMDD = orderTime.ToString("yyyyMMdd");
                //交易时间(时间格式HHMISS)
                string strSalesTime_HHMISS = orderTime.ToString("HHmmss");
                var requestObjs = new List<string>() {
                strStoreCode,
                strSalesDate_YYYYMMDD,
                strSalesTime_HHMISS,
                strreservationdocno
                };
                var ret = MallCardOutSideHelper.Any(mid, "AnyCancelReservation", requestObjs);
                result.Data = new Tuple<string, string>(ret.d.Request, ret.d.Response);
                if (ret.m == 1)
                {
                    if (!ret.d.IsSuccess)
                    {
                        throw new Exception(ret.d.ExceptionMessage);
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 上传/撤销  销售单
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strStoreCode">店铺号</param>
        /// <param name="saleType">交易类型</param>
        /// <param name="orderTime">交易时间</param>
        /// <param name="strSalesDocNo">交易单号(OrderNo)</param>
        /// <param name="strreservationno">锁定库对应单号(OrderNo)</param>
        /// <param name="strVipCode">会员号</param>
        /// <param name="tender">付款方式代号</param>
        /// <param name="strRemark">备注</param>
        /// <param name="saleList">销售货品清单</param>
        /// <returns></returns>
        public Result<Tuple<string, string>> PostSales(long mid, string strStoreCode, SaleType saleType, DateTime orderTime, string strSalesDocNo, string strreservationno, string strVipCode, Tender tender, string strRemark, List<Sales> saleList)
        {
            //item1:Request,item2:response
            Result<Tuple<string, string>> result = new Result<Tuple<string, string>>();
            if (saleList.Count == 0)
            {
                result.Code = CodeEnum.SalesIsNull;
                result.Message = "没有货品清单";
                return result;
            }
            try
            {
                //交易日期(日期格式YYYYMMDD)
                string strSalesDate_YYYYMMDD = orderTime.ToString("yyyyMMdd");
                //交易时间(时间格式HHMISS)
                string strSalesTime_HHMISS = orderTime.ToString("HHmmss");

                //付款方式代号
                string strTenderCode = "{" + string.Format("{0},{1},{2},{3}", tender.TenderCode.ToString(), tender.PayAmount, tender.ChangeAmount, tender.ExcessAmount) + "}";
                //销售货品清单
                StringBuilder sb_Item = new StringBuilder();
                foreach (var sale in saleList)
                {
                    sb_Item.Append("{" + string.Format("{0},{1},{2}", sale.SkuCode, sale.Quantity, sale.Price) + "},");
                }
                string strItems = sb_Item.ToString().TrimEnd(',');
                var requestObjs = new List<string>() {
                strStoreCode,
                strSalesDate_YYYYMMDD,
                strSalesTime_HHMISS,
                strSalesDocNo,
                strreservationno,
                strVipCode,
                strTenderCode,
                strRemark,
                strItems
                };
                Mc.MallCardHelper.Result<HttpReturn> ret = null;
                if (saleType == SaleType.SA)
                {
                    ret = MallCardOutSideHelper.Any(mid, "AnyPostSales", requestObjs);
                }
                else if (saleType == SaleType.SR || saleType == SaleType.VI)
                {
                    ret = MallCardOutSideHelper.Any(mid, "AnyReturnSales", requestObjs);
                }
                result.Data = new Tuple<string, string>(ret.d.Request, ret.d.Response);
                if (ret.m == 1)
                {
                    if (!ret.d.IsSuccess)
                    {
                        throw new Exception(ret.d.ExceptionMessage);
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 良币兑换
        /// 将各个大悦城的会员积分兑换为良食局对应良币
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strMallid">良食局需要的MallID</param>
        /// <param name="Strvipaccountno">该会员对应所属大悦城的会员卡号</param>
        /// <param name="Strvipaccountnolocal">良食局中会员对应的会员卡号</param>
        /// <param name="Strbonus">兑换良币消耗的积分</param>
        /// <returns></returns>
        public Result LiangExchange(long mid, string strMallid, string Strvipaccountno, string Strvipaccountnolocal, decimal Strbonus)
        {
            Result result = new Result();
            try
            {
                var requestObjs = new List<string>() {
                strMallid,
                Strvipaccountno,
                Strvipaccountnolocal,
                Strbonus.ToString(),
                Strbonus.ToString()
                };
                var ret = MallCardOutSideHelper.Any(mid, "AnyLiangExchange", requestObjs);
                if (ret.m == 1)
                {
                    if (!ret.d.IsSuccess)
                    {
                        throw new Exception(ret.d.ExceptionMessage);
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 销售单核销状态更新
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strStoreCode">店铺号</param>
        /// <param name="orderTime">交易时间</param>
        /// <param name="strreservationdocno">销售单号（原始请求锁定库存的单号）</param>
        /// <returns></returns>
        public Result<Tuple<string, string>> SalesStatusUpdate(long mid, string strStoreCode, DateTime orderTime, string strreservationdocno)
        {
            //item1:Request,item2:response
            Result<Tuple<string, string>> result = new Result<Tuple<string, string>>();
            try
            {
                //交易日期(日期格式YYYYMMDD)
                string strSalesDate_YYYYMMDD = orderTime.ToString("yyyyMMdd");
                //提货状态（30  为已提货 其他为未发货）
                string salesstatusupdate = "30";
                var requestObjs = new List<string>() {
                strStoreCode,
                strSalesDate_YYYYMMDD,
                strreservationdocno,
                salesstatusupdate
                };
                var ret = MallCardOutSideHelper.Any(mid, "AnySalesStatusUpdate", requestObjs);
                result.Data = new Tuple<string, string>(ret.d.Request, ret.d.Response);
                if (ret.m == 1)
                {
                    if (!ret.d.IsSuccess)
                    {
                        throw new Exception(ret.d.ExceptionMessage);
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 根据库存地和商品编码获取该商品信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strStoreCode">库存地编码</param>
        /// <param name="strItemCode">商品编码</param>
        /// <returns></returns>
        public Result<ItemInfo> GetItem(long mid, string strStoreCode, string strItemCode)
        {
            Result<ItemInfo> result = new Result<ItemInfo>();
            try
            {
                var requestObjs = new List<string>()
                {
                    strStoreCode,
                    strItemCode,
                    ""
                };
                var ret = MallCardOutSideHelper.Any(mid, "AnyGetItemList", requestObjs);
                if (ret.m == 1)
                {
                    XDocument xDoc = XDocument.Parse(ret.d.Response);
                    var elements = xDoc.Descendants("Item").Select(r => ((XNode)r).ToString().ToXml().DeSerialize<Model.Item>()).ToList();
                    var rawItem = elements.FirstOrDefault(r => r.SKU == strItemCode);
                    if (rawItem != null)
                    {
                        var item = new ItemInfo()
                        {
                            Bonus = rawItem.BONUS,
                            Name = rawItem.DESCRIPTION,
                            Price = rawItem.UPRICE,
                            Remark = rawItem.REMARKS,
                            SkuCode = rawItem.SKU,
                            Stock = rawItem.STOCK,
                            GroupCode = rawItem.GROUP0CODE,
                            GroupName = rawItem.GROUP0DESC
                        };
                        result.Data = item;
                    }
                    else
                    {
                        throw new Exception("商品数据不存在");
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 根据库存低和商品组别代码获取该组别下所有的商品信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="strStoreCode">库存地编码</param>
        /// <param name="strItemGroup0">货品组别编码</param>
        /// <returns></returns>
        public Result<List<ItemInfo>> GetItemListByGroupCode(long mid, string strStoreCode, string strItemGroup0)
        {
            Result<List<ItemInfo>> result = new Result<List<ItemInfo>>();
            try
            {
                var requestObjs = new List<string>()
                {
                    strStoreCode,
                    "",
                    strItemGroup0
                };
                var ret = MallCardOutSideHelper.Any(mid, "AnyGetItemList", requestObjs);
                if (ret.m == 1)
                {
                    XDocument xDoc = XDocument.Parse(ret.d.Response);
                    var elements = xDoc.Descendants("Item").Select(r => ((XNode)r).ToString().ToXml().DeSerialize<Model.Item>()).ToList();
                    if (elements != null && elements.Count > 0)
                    {
                        result.Data = new List<ItemInfo>();
                        foreach (var rawItem in elements)
                        {
                            var item = new ItemInfo()
                            {
                                Bonus = rawItem.BONUS,
                                Name = rawItem.DESCRIPTION,
                                Price = rawItem.UPRICE,
                                Remark = rawItem.REMARKS,
                                SkuCode = rawItem.SKU,
                                Stock = rawItem.STOCK,
                                GroupCode = rawItem.GROUP0CODE,
                                GroupName = rawItem.GROUP0DESC
                            };
                            result.Data.Add(item);
                        }
                    }
                    else
                    {
                        throw new Exception("商品数据不存在");
                    }
                }
                else
                {
                    throw new Exception(ret._e);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ThridInterfaceError;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
