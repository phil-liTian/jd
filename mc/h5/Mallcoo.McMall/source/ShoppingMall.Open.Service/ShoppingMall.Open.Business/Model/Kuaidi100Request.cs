using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Open.Business
{
    public class Kuaidi100Request
    {
        /// <summary>
        /// /*监控状态:
        /// polling:监控中，
        /// shutdown:结束，
        /// abort:中止，
        /// updateall：重新推送。
        /// 其中当快递单为已签收时status=shutdown，
        /// 当message为“3天查询无记录”或“60天无变化时”status= abort ，
        /// 对于stuatus=abort的状度，需要增加额外的处理逻辑，详见本节最后的说明 */
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// /*包括got、sending、check三个状态，由于意义不大，已弃用，请忽略*/
        /// </summary>
        public string billstatus { get; set; }

        /// <summary>
        ///  /*监控状态相关消息，如:3天查询无记录，60天无变化*/
        /// </summary>
        public string message { get; set; }

        /// <summary>
        ///  订单编号
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// /*最新查询结果，全量，倒序（即时间最新的在最前）*/
        /// </summary>
        public LastResult lastResult { get; set; }

        public ExpressCurrentStatus ToCurrentStatus()
        {
            if (this.lastResult.state == "0")
            {
                return ExpressCurrentStatus.OnWay;
            }
            if (this.lastResult.state == "1")
            {
                return ExpressCurrentStatus.ExpressSign;
            }
            if (this.lastResult.state == "2")
            {
                return ExpressCurrentStatus.Difficult;
            }
            if (this.lastResult.state == "3")
            {
                return ExpressCurrentStatus.CustomerSign;
            }
            if (this.lastResult.state == "4")
            {
                return ExpressCurrentStatus.CustomerRefusal;
            }
            if (this.lastResult.state == "5")
            {
                return ExpressCurrentStatus.SendPieces;
            }
            if (this.lastResult.state == "6")
            {
                return ExpressCurrentStatus.Return;
            }
            if (this.lastResult.state == "7")
            {
                return ExpressCurrentStatus.ChangeDelivery;
            }
            throw new Exception("LastResult state状态异常");
        }

        public List<ExpressFollow> ToExpressFollows()
        {
            var ret = new List<ExpressFollow>();
            if (this.lastResult != null)
            {
                foreach (var item in this.lastResult.data)
                {
                    ret.Add(new ExpressFollow()
                    {
                        ExpressNumber = this.lastResult.nu,
                        CompanyCode = this.lastResult.com,
                        ExpressContext = item.context,
                        CreateTime = DateTime.Now,
                        FollowTime = item.ftime,
                        Status = Mallcoo.Lib.Enum.Status.Normal
                    });
                }
            }
            return ret;
        }
    }


    public class LastResult
    {
        /// <summary>
        /// /*消息体，请忽略*/
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// /*快递单当前签收状态，包括0在途中、1已揽收、2疑难、3已签收、4退签、5同城派送中、6退回、7转单等7个状态，其中4-7需要另外开通才有效，详见章3.3 */
        /// </summary>
        public string state { get; set; }

        /// <summary>
        ///  /*通讯状态，请忽略*/
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// /*快递单明细状态标记，暂未实现，请忽略*/
        /// </summary>
        public string condition { get; set; }

        /// <summary>
        /// /*是否签收标记，明细状态请参考state字段*/
        /// </summary>
        public string ischeck { get; set; }

        /// <summary>
        /// /*快递公司编码,一律用小写字母，见章五《快递公司编码》*/
        /// </summary>
        public string com { get; set; }

        /// <summary>
        /// /*单号*/
        /// </summary>
        public string nu { get; set; }

        /// <summary>
        /// 快递明细
        /// </summary>
        public List<ExpressData> data { get; set; }

        public LastResult()
        {
            this.data = new List<ExpressData>();
        }
    }


    public class ExpressData
    {
        /// <summary>
        /// /*内容*/
        /// </summary>
        public string context { get; set; }

        /// <summary>
        ///  /*时间，原始格式*/
        /// </summary>
        public DateTime time { get; set; }

        /// <summary>
        ///  /*格式化后时间*/
        /// </summary>
        public DateTime ftime { get; set; }

        /// <summary>
        /// /*本数据元对应的签收状态。只有在开通签收状态服务（见上面"status"后的说明）且在订阅接口中提交resultv2标记后才会出现*/
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// /*本数据元对应的行政区域的编码，只有在开通签收状态服务（见上面"status"后的说明）且在订阅接口中提交resultv2标记后才会出现*/
        /// </summary>
        public string areaCode { get; set; }

        /// <summary>
        /// /*本数据元对应的行政区域的名称，开通签收状态服务（见上面"status"后的说明）且在订阅接口中提交resultv2标记后才会出现*/
        /// </summary>
        public string areaName { get; set; }
    }

    #region  新回调接口参数

    public class Kuaidi100CallBackParam {
        public string param { get; set; }
    }

    public class Kuaidi100CallBackRequest {

        /// <summary>
        /// /*监控状态:
        /// polling:监控中，
        /// shutdown:结束，
        /// abort:中止，
        /// updateall：重新推送。
        /// 其中当快递单为已签收时status=shutdown，
        /// 当message为“3天查询无记录”或“60天无变化时”status= abort ，
        /// 对于stuatus=abort的状度，需要增加额外的处理逻辑，详见本节最后的说明 */
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// /*包括got、sending、check三个状态，由于意义不大，已弃用，请忽略*/
        /// </summary>
        public string billstatus { get; set; }

        /// <summary>
        ///  /*监控状态相关消息，如:3天查询无记录，60天无变化*/
        /// </summary>
        public string message { get; set; }

        /// <summary>
        ///  订单编号
        /// </summary>
        public long expressId { get; set; }

        /// <summary>
        /// /*最新查询结果，全量，倒序（即时间最新的在最前）*/
        /// </summary>
        public LastResult lastResult { get; set; }

        public ExpressCurrentStatus ToCurrentStatus()
        {
            if (this.lastResult.state == "0")
            {
                return ExpressCurrentStatus.OnWay;
            }
            if (this.lastResult.state == "1")
            {
                return ExpressCurrentStatus.ExpressSign;
            }
            if (this.lastResult.state == "2")
            {
                return ExpressCurrentStatus.Difficult;
            }
            if (this.lastResult.state == "3")
            {
                return ExpressCurrentStatus.CustomerSign;
            }
            if (this.lastResult.state == "4")
            {
                return ExpressCurrentStatus.CustomerRefusal;
            }
            if (this.lastResult.state == "5")
            {
                return ExpressCurrentStatus.SendPieces;
            }
            if (this.lastResult.state == "6")
            {
                return ExpressCurrentStatus.Return;
            }
            if (this.lastResult.state == "7")
            {
                return ExpressCurrentStatus.ChangeDelivery;
            }
            throw new Exception("LastResult state状态异常");
        }

        public List<ExpressFollow> ToExpressFollows()
        {
            var ret = new List<ExpressFollow>();
            if (this.lastResult != null)
            {
                foreach (var item in this.lastResult.data)
                {
                    ret.Add(new ExpressFollow()
                    {
                        ExpressNumber = this.lastResult.nu,
                        CompanyCode = this.lastResult.com,
                        ExpressContext = item.context,
                        CreateTime = DateTime.Now,
                        FollowTime = item.ftime,
                        Status = Mallcoo.Lib.Enum.Status.Normal
                    });
                }
            }
            return ret;
        }

    }

    #endregion

}