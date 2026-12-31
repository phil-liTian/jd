using Mc.Park.Enum;
using Mc.Park.BaseRepository.ElasticSearch;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Nest;

namespace Mc.Park.MP.Repository
{
    public class ParkFeeOrderRepoAsync_ES : ParkBaseRepositoryAsync_ES<ParkFeeOrder, long>
    {
        public ParkFeeOrderRepoAsync_ES() : base("parkfeeorder")
        {

        }

        public async Task<Tuple<List<ParkFeeOrder>, long>> GetList(long mallId, DateTime? startTime = null, DateTime? endTime = null, string plateNo = "", string barcode = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", long userId = -1, string phoneNo = "", int pageIndex = 1, int pageSize = 10, long pageID = 0, PageType pageType = PageType.HomePage)
        {

            //var node = new Uri("http://bizes-t.mallcoo.cn/");
            //var settings = new ConnectionSettings(node).DefaultIndex("parkfeeorder");
            //var client = new ElasticClient(settings);


            //SearchRequest sr = new SearchRequest("parkfeeorder", "parkfeeorder");

            //TermQuery tq = new TermQuery();
            //tq.Field = "MemberInfo.UserMobile";
            //tq.Value = phoneNo;
            //sr.Query = tq;

            //sr.From = 0;
            //sr.Size = 10;



            //var result = client.Search<ParkFeeOrder>(sr);

            //var rqs = System.Text.Encoding.Default.GetString(result.ApiCall.RequestBodyInBytes);
            //var rep = System.Text.Encoding.Default.GetString(result.ApiCall.ResponseBodyInBytes);

            //var temp = result.Documents.ToList<ParkFeeOrder>();

            //取得查询条件
            var filter = GetSelectWhere(mallId, startTime, endTime, plateNo , barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType
                , OrderStatus, ParkDiscountStatus, ParkRefundStatus, ParkOrderStatus, rights, orderRecords, userId, phoneNo);

            //获取当前条件下的总数量
            long sumCount = await GetPageWithOutPageNumberSumCount(filter);
            if (sumCount <= 0)
            {
                return new Tuple<List<ParkFeeOrder>, long>(new List<ParkFeeOrder>(), 0);
            }

            //分页
            Tuple<QueryContainer, SortOrder> pageTup = GetPageWhere(pageID, pageType, filter);

            var data = await base.GetListAsync(filterFunc: x => pageTup.Item1, limit: pageSize, sortExp: p => p.ID, sortType: pageTup.Item2);
            List<ParkFeeOrder> dataList = new List<ParkFeeOrder>(data.Item2);
            if (pageTup.Item2 == SortOrder.Ascending) //重新按照倒序排列
            {
                dataList.Reverse();
            }
            return new Tuple<List<ParkFeeOrder>, long>(dataList, sumCount);

            //跳过的数量, 有页码。数据太多，尾页出现无数据问题
            //int skip = (pageIndex - 1) * pageSize;

            //var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.CreateTime, sortType: SortOrder.Descending);
            //return new Tuple<List<ParkFeeOrder>, long>(data.Item2, data.Item1);
        }



        #region 分页只是上下页


        /// <summary>
        /// 获取无页码分页的总数据量
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<long> GetPageWithOutPageNumberSumCount(QueryContainer filter)
        {
            Tuple<long, List<ParkFeeOrder>> dataTup = await base.GetListAsync(filterFunc: x => filter, limit: 1);
            return dataTup.Item1;
        }

        /// <summary>
        /// 获取分页处理
        /// </summary>
        /// <param name="param"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        private Tuple<QueryContainer, SortOrder> GetPageWhere(long pageID, PageType pageType, QueryContainer filter)
        {
            SortOrder sortType = SortOrder.Descending;
            switch (pageType)
            {
                //首页
                case PageType.HomePage:
                    sortType = SortOrder.Descending;
                    break;
                //上一页
                case PageType.PrevPage:
                    sortType = SortOrder.Ascending;
                    filter = filter && new QueryContainer(new TermRangeQuery() { Field = nameof(ParkFeeOrder.ID), GreaterThan = pageID.ToString() });
                    break;
                case PageType.NextPage:
                    sortType = SortOrder.Descending;
                    filter = filter && new QueryContainer(new TermRangeQuery() { Field = nameof(ParkFeeOrder.ID), LessThan = pageID.ToString() });
                    break;
                case PageType.EndPage:
                    sortType = SortOrder.Ascending;
                    break;
            }

            return new Tuple<QueryContainer, SortOrder>(filter, sortType);
        }

        #endregion

        #region 获取查询条件

        private const string wildcardStr = "*";

        private string GetWildcarStr(string inputStr, bool isNeedPrefix = true)
        {
            return $"{(isNeedPrefix ? wildcardStr : "")}{inputStr}{wildcardStr}";
        }

        private bool CheckReg(string text)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(text, @"[\u4e00-\u9fbb]");
        }


        /// <summary>
        /// 注意:// 字母和数字混合的，支持完全匹配(如：OrderTradeNo，FeeID)
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="userId"></param>
        /// <param name="phoneNo"></param>
        /// <returns></returns>
        private QueryContainer GetSelectWhere(long MallID, DateTime? startTime, DateTime? endTime, string plateNo, string barcode, string OrderTradeNo, string PaymentPlatformTradeNo, string FeeID, int? PayChannel, int? PayType
            , int? OrderStatus, int? ParkDiscountStatus, int? ParkRefundStatus, int? ParkOrderStatus, string rights, string orderRecords, long userId, string phoneNo)
        {
            //商场ID
            QueryContainer allQuery = new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.MallID), Value = MallID });

            //车费大于0
            allQuery = allQuery && new QueryContainer(new NumericRangeQuery() { Field = nameof(ParkFeeOrder.ParkingFee), GreaterThan = 0 });

            //订单时间
            if (startTime.HasValue && startTime.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ParkFeeOrder.CreateTime), GreaterThanOrEqualTo = startTime.Value.ToUniversalTime().ToString(_dateTimeFormat) });
            }
            if (endTime.HasValue && endTime.Value > DateTime.MinValue)
            {
                allQuery = allQuery && new QueryContainer(new TermRangeQuery() { Field = nameof(ParkFeeOrder.CreateTime), LessThanOrEqualTo = endTime.Value.AddDays(1).ToUniversalTime().ToString(_dateTimeFormat) });
            }

            if (!string.IsNullOrWhiteSpace(phoneNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = "MemberInfo.UserMobile", Value = phoneNo });
                //allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = "MemberInfo.UserMobile", Value = GetWildcarStr(phoneNo) });
            }

            if (!string.IsNullOrEmpty(plateNo))
            {
                QueryContainer allQuery1 = new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.MallID), Value = MallID });
                if (CheckReg(plateNo))
                {
                    if (plateNo.Length >= 7)
                    {
                        allQuery1 = (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PlateNo) + _keyword, Value = (plateNo) }));
                    }
                    else
                    {
                        var tempK = plateNo.Substring(0, 1);
                        var tempKK = plateNo.Substring(1);
                        plateNo = plateNo.ToLower();
                        allQuery1 = ((new QueryContainer(new WildcardQuery() { Field = nameof(ParkFeeOrder.PlateNo), Value = GetWildcarStr(tempK.ToLower()) })) && (new QueryContainer(new WildcardQuery() { Field = nameof(ParkFeeOrder.PlateNo), Value = GetWildcarStr(tempKK.ToLower()) })));
                    }
                }
                else
                {
                    plateNo = plateNo.ToLower();
                    allQuery1 = (new QueryContainer(new WildcardQuery() { Field = nameof(ParkFeeOrder.PlateNo), Value = GetWildcarStr(plateNo) }));
                }
                allQuery = allQuery && (allQuery1);
            }

            if (!string.IsNullOrWhiteSpace(barcode))
            {
                // barcode中出现中文，需要按车牌的方式处理
                QueryContainer allQuery1 = new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.MallID), Value = MallID });
                if (CheckReg(barcode))
                {
                    List<string> segments = SplitByChinese(barcode);

                    allQuery1 = GenerateAllQuery(segments);
                    // allQuery1 = (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.Barcode) + _keyword, Value = (barcode) }));
                }
                else
                {
                    barcode = barcode.ToLower();
                    allQuery1 = (new QueryContainer(new WildcardQuery() { Field = nameof(ParkFeeOrder.Barcode), Value = GetWildcarStr(barcode) }));
                }
                allQuery = allQuery && (allQuery1);
                // allQuery = allQuery && (new QueryContainer(new WildcardQuery() { Field = nameof(ParkFeeOrder.Barcode), Value = GetWildcarStr(barcode) }));
            }

            if (!string.IsNullOrEmpty(OrderTradeNo))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.OrderTradeNo) + _keyword, Value = OrderTradeNo });
            }

            if (!string.IsNullOrEmpty(PaymentPlatformTradeNo))
            {
                allQuery = allQuery && new QueryContainer(new WildcardQuery() { Field = nameof(ParkFeeOrder.PaymentPlatformTradeNo), Value = GetWildcarStr(PaymentPlatformTradeNo) });
            }

            if (!string.IsNullOrEmpty(FeeID))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.FeeID) + _keyword, Value = (FeeID) });
            }
            //return allQuery;
            if (PayChannel.HasValue)
            {
                if (PayChannel.Value == 10)
                {
                    // 查找同一字段，多个精准匹配值
                    //List<int> intList = new List<int>()
                    //{
                    //    0,
                    //    1
                    //};
                    //new QueryContainer(new TermsQuery() { Field = nameof(ParkFeeOrder.PayChannel), Terms = intList.Select(x => (object)x) });

                    allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = 0 }) ||
                        new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = 2 }));
                }
                else
                {
                    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = PayChannel.Value });
                }
            }
            else
            {
                allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = 0 }) ||
                        new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = 1 }) ||
                        new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = 2 }) ||
                        new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = 4 }));
            }

            if (PayType.HasValue)
            {
                switch ((PayTypeMapping)(PayType.Value))
                {
                    case PayTypeMapping.AliPay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliPayWap }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliAppPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliWapPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliNoSec }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliJsPay }) || 
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.AliMinPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.YunGuAliMinPay })
                            );
                        break;
                    case PayTypeMapping.WeixinPay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.MpPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.WeixinPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.WxNoSec }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.WxMin }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.WxPointNoSec }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.JsbWxPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.CCBWxMinPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.YunGuWxMinPay })
                            );
                        break;
                    case PayTypeMapping.UnionPayAllWay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.EBank }) ||
                           new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.UnionPay }) ||
                           new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.UnionPayControl }) ||
                           new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.UnionPayAllWay })
                           );
                        break;
                    case PayTypeMapping.Cash:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.Cash }));
                        break;
                    case PayTypeMapping.PaPay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.PaPay }));
                        break;
                    case PayTypeMapping.WftWx:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.WftWx }));
                        break;
                    case PayTypeMapping.UmsWxPay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.UmsWxPay }) ||
                           new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.UmsMinPay }));
                        break;
                    case PayTypeMapping.No:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.NoSelect }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayChannel), Value = Enum.PayType.MemberPoint })
                            );
                        break;
                    case PayTypeMapping.CmbPay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.CmbPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.CmbNoSecPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.CmbQRPay }));
                        break;
                    case PayTypeMapping.JdPay:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.JdPay }) ||
                            new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.JdNoSecPay }));
                        break;
                    case PayTypeMapping.YunShanFu:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.YunShanFuMinPay }));
                        break;
                    case PayTypeMapping.ICBC:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.ICBCWxMin }));
                        break;
                    case PayTypeMapping.CustomerPayment:
                        allQuery = allQuery && (new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayType), Value = Enum.PayType.CustomerPayment }));
                        break;
                }
            }

            if (OrderStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.PayStatus), Value = (PayOrderStatus)OrderStatus.Value });
            }

            if (ParkDiscountStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.ParkDiscountStatus), Value = (Enum.ParkDiscountStatus)ParkDiscountStatus.Value });
            }

            if (ParkRefundStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.ParkRefundStatus), Value = (Enum.ParkRefundStatus)ParkRefundStatus.Value });
            }

            if (ParkOrderStatus.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.ParkOrderStatus), Value = (Enum.ParkOrderStatus)ParkOrderStatus.Value });
            }

            if (!string.IsNullOrWhiteSpace(orderRecords))
            {
                var _keyword_test = ".keyword";
                //NULL 已经再映射的时候转成了"0"
                var defalutValue = "NULL";
                List<int> orderRecordsList = orderRecords.Split(',').Select(x => int.Parse(x)).ToList();
                if (orderRecordsList.Count == 1)
                {
                    var item1 = orderRecordsList[0];
                    string nameAmount = (item1 > 10 ? "CustomFeeAmountOffest" : "StandardFeeAmountOffest") + item1;
                    string nameTime = (item1 > 10 ? "CustomFeeTimeOffset" : "StandardFeeTimeOffset") + item1;

                    //var orderQuery = (!new QueryContainer(new TermQuery() { Field = nameAmount + _keyword_test, Value = "0" }) || !new QueryContainer(new TermQuery() { Field = nameTime + _keyword_test, Value = "0" }));
                    var orderQuery = !(new QueryContainer(new TermQuery() { Field = nameAmount + _keyword_test, Value = defalutValue }) && new QueryContainer(new TermQuery() { Field = nameTime + _keyword_test, Value = defalutValue }));
                    allQuery = allQuery && (orderQuery);
                }
                else if (orderRecordsList.Count > 1)
                {
                    var shouldList = new List<QueryContainer>() { };
                    for (int i = 0; i < orderRecordsList.Count; i++)
                    {
                        var item1 = orderRecordsList[i];
                        string nameAmount = (item1 > 10 ? "CustomFeeAmountOffest" : "StandardFeeAmountOffest") + item1;
                        string nameTime = (item1 > 10 ? "CustomFeeTimeOffset" : "StandardFeeTimeOffset") + item1;
                        var tempQuery = !(new QueryContainer(new TermQuery() { Field = nameAmount + _keyword_test, Value = defalutValue }) && new QueryContainer(new TermQuery() { Field = nameTime + _keyword_test, Value = defalutValue }));
                        shouldList.Add(tempQuery);
                    }
                    var orderQuery = new QueryContainer(new BoolQuery()
                    {
                        Should = shouldList,
                        MinimumShouldMatch = new MinimumShouldMatch(1)
                    });
                    allQuery = allQuery && (orderQuery);
                }
            }

            //if (userId != -1)
            //{
            //    allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(ParkFeeOrder.UID), Value = userId });
            //}

            return allQuery;
        }


        private List<string> SplitByChinese(string text)
        {
            List<string> result = new List<string>();
            Regex chineseRegex = new Regex(@"[\u4e00-\u9fff]");

            int lastPos = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (chineseRegex.IsMatch(text[i].ToString()))
                {
                    if (i > lastPos)
                    {
                        result.Add(text.Substring(lastPos, i - lastPos));
                    }
                    result.Add(text[i].ToString());
                    lastPos = i + 1;
                }
            }

            if (lastPos < text.Length)
            {
                result.Add(text.Substring(lastPos));
            }

            return result;
        }

        private QueryContainer GenerateAllQuery(List<string> segments)
        {
            QueryContainer allQuery = new QueryContainer();

            foreach (var segment in segments)
            {
                string tempK = segment;
                QueryContainer query = new QueryContainer(new WildcardQuery()
                {
                    Field = nameof(ParkFeeOrder.Barcode),
                    Value = GetWildcarStr(tempK.ToLower())
                });

                allQuery = allQuery && query;
            }

            return allQuery;
        }
        #endregion

    }
}
