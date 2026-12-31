using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Newtonsoft.Json.Linq;
using Mc.Mall.Entity;

namespace Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus
{
    public class MeiWeiQueTac : IQueue
    {
        private static Repository.TicketRepo ticketRepo = MongoDB.Repository.RepositoryContainer.Resolve<Repository.TicketRepo>();
        public async Task<TicketDetailDModel> CancelLineUp(string tshopID, string partyTicketID)
        {
            TicketDetailDModel model = new TicketDetailDModel();
            MeiWeiBuYongDengFoodLib mwbydLib = new MeiWeiBuYongDengFoodLib();
            string mwbyCancelNum = await mwbydLib.CancelNumber(tshopID, partyTicketID);

            string stat = mwbydLib.GetJsonValue(mwbyCancelNum, "errno");
            if (!string.IsNullOrEmpty(stat) && stat.Equals("0")) //成功！
            {
                model.QueueSuccess = true;
            }
            else
            {
                string mess = mwbydLib.GetJsonValue(mwbyCancelNum, "errmsg");
                model.QueueSuccess = false;
                model.QueueMessage = mess;
            }
            return model;
        }

        public async Task<List<ShopQueueDModel>> GetShopQueue(Dictionary<string, long> shopdic)
        {
            if (shopdic != null && shopdic.Count > 0)
            {
                List<ShopQueueDModel> modellist = new List<ShopQueueDModel>();
                var tshoplist = shopdic.Keys;
                var tshopids = String.Join(",", tshoplist);

                MeiWeiBuYongDengFoodLib mwbydLib = new MeiWeiBuYongDengFoodLib();
                var returnStr = await mwbydLib.SelAllLineUp(tshopids);
                if (!string.IsNullOrEmpty(returnStr))
                {
                    var r = mwbydLib.GetJsonValue(returnStr, "errno");
                    if (!string.IsNullOrEmpty(r)&& r.Equals("0"))
                    {
                        try
                        {
                            JObject jo = JObject.Parse(returnStr);
                            if (!string.IsNullOrEmpty(jo["result"]["shops"].ToString()))
                            {
                                JArray jarr = JArray.Parse(jo["result"]["shops"].ToString());
                                #region
                                foreach (var item in jarr)
                                {
                                    ShopQueueDModel sqd = new ShopQueueDModel();

                                    int waitNum = 0;
                                    var seatlist = new List<SeatDModel>();
                                    var _sid = item["sid"] != null ? item["sid"].ToString() : "";
                                    if (!string.IsNullOrEmpty(_sid))
                                    {
                                        sqd.ShopID = shopdic[_sid];
                                    }
                                    var state = item["state"] != null ? item["state"].ToString() : "";
                                    if (state == "0")
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.Normal;
                                    }
                                    else if (state == "1")
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.ShopRest;
                                        sqd.StatusDesc1 = "餐厅休息中";
                                        sqd.StatusDesc2 = "本餐厅休息中";
                                    }
                                    else if (state == "2")
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.NoQueue;
                                        sqd.StatusDesc1 = "不用排队";
                                        sqd.StatusDesc2 = "本餐厅不用排队";
                                    }
                                    else if (state == "3" || state == "4" || state == "6" || state == "8")
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.OffLineQueue;
                                        sqd.StatusDesc1 = "需现场取号";
                                        sqd.StatusDesc2 = "本餐厅需现场取号";
                                    }
                                    else if (state == "5")
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.NoQueue;
                                        sqd.StatusDesc1 = "不用排队";
                                        sqd.StatusDesc2 = "本餐厅不用排队";
                                    }
                                    else if (state == "7")
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.StopQueue;
                                        sqd.StatusDesc1 = "暂停取号";
                                        sqd.StatusDesc2 = "本餐厅暂停取号";
                                    }
                                    else
                                    {
                                        sqd.ShopQueueStatus = ShopQueueStatus.OffLineQueue;
                                        sqd.StatusDesc1 = "需现场取号";
                                        sqd.StatusDesc2 = "本餐厅需现场取号";
                                    }
                                    JArray jarr1 = JArray.Parse(item["queues"].ToString());
                                    foreach (var item1 in jarr1)
                                    {
                                        string _sitN = item1["qname"] != null ? item1["qname"].ToString() : "";
                                        string _wc = item1["wait"] != null ? item1["wait"].ToString() : "";
                                        string _pc = item1["qattr"] != null ? item1["qattr"].ToString() : "";
                                        int wc = 0;
                                        if (int.TryParse(_wc, out wc))
                                        {
                                            waitNum += wc;
                                        }
                                        seatlist.Add(new SeatDModel
                                        {
                                            // mwbydLib.GetJsonValues(returnStr, "result", "queues", "qname"), //sitType,//座位类型名称
                                            SeatName = _sitN,//座位类型名称
                                            PersonNum = _pc,//每座几人
                                            CurrentNum = "--",//当前叫号
                                            WaitNum = wc,//等待数
                                                         //mc = "",//最低消费
                                                         //ht = wc * 10 + "分",//等待时间
                                        });
                                    }

                                    if (state == "0")
                                    {
                                        sqd.StatusDesc1 = waitNum + "桌在等待";
                                        sqd.StatusDesc2 = "本餐厅可手机领号";
                                    }
                                    sqd.SeatDModelList = seatlist;
                                    modellist.Add(sqd);
                                }
                                #endregion
                                return modellist;
                            }
                        }
                        catch (Exception)
                        {
                            return null;
                        }
                    }
                }
            }
            return null;
        }

        public ShopQueueDModel GetShopQueue(string tshopID)
        {
            throw new NotImplementedException();
        }

        public TicketDetailDModel GetTicketDetail(string tshopID, long userID, long ticketID)
        {
            throw new NotImplementedException();
        }

        public async Task<List<TicketDModel>> GetUserQueue(List<Ticket> ticketlist)
        {
            MeiWeiBuYongDengFoodLib mwbydLib = new MeiWeiBuYongDengFoodLib();
            List<TicketDModel> rlist = new List<TicketDModel>();
            foreach (var ticket in ticketlist)
            {
                //根据查询
                string returnStr = await mwbydLib.SelTheFirstInfo(ticket.ShopTicketID.ToString(), ticket.PartyTicketID, ticket.Mobile);
                if (!string.IsNullOrEmpty(returnStr))
                {
                    var r = mwbydLib.GetJsonValue(returnStr, "errno");
                    try
                    {

                        if (!string.IsNullOrEmpty(r) && r.Equals("0"))
                        {
                            //{ "errno":0,"result":{ "credit":10,"queues":[{"name":"美味体验店(上海八佰伴)","qname":"大桌","qattr":"5-7人","state":2,"type":0,"num":"C002","wait":0,"waittime":"","nowwait":"27分钟","notice":"过号请重新取号，谢谢配合!","people":7,"orderid":"5245428049006002140","serialid":160554467,"statename":"已取号","exid":"","openid":null,"sid":8728}]}}

                            ticket.TicketDisplay = mwbydLib.GetJsonValues(returnStr, "result", "queues", "num"); //票号
                            ticket.PartySitName = mwbydLib.GetJsonValues(returnStr, "result", "queues", "qname"); //sitType,//座位类型
                            ticket.WaitCount= Convert.ToInt32(mwbydLib.GetJsonValues(returnStr, "result", "queues", "wait")); //waitCount,//还需排号人数
                            var state= Convert.ToInt32(mwbydLib.GetJsonValues(returnStr, "result", "queues", "state")); //小票状态
                            switch (state)
                            {
                                case 1:
                                    ticket.TicketStatus = TicketStatus.Processing;
                                    break;
                                case 2:
                                    ticket.TicketStatus = TicketStatus.Normal;
                                    break;
                                case 3:
                                    ticket.TicketStatus = TicketStatus.Normal;
                                    break;
                                case 4:
                                    ticket.TicketStatus = TicketStatus.Yelling;
                                    ticket.CallingTime = DateTime.Now;
                                    break;
                                case 5:
                                    ticket.TicketStatus = TicketStatus.Arrived;
                                    break;
                                case 6:
                                    ticket.TicketStatus = TicketStatus.Passed;
                                    break;
                                case 7:
                                    ticket.TicketStatus = TicketStatus.Canceled;
                                    break;
                                case 11:
                                    ticket.TicketStatus = TicketStatus.Error;
                                    break;
                            }
                            await ticketRepo.FindOneAndUpdateAsync(x => x.ID == ticket.ID, ticket);
                        }
                        rlist.Add(new TicketDModel
                        {
                            MallID = ticket.MallID,//商场id
                            ShopID = ticket.ShopID,//商户id
                            TicketDisplay = ticket.TicketDisplay,//票号
                            TicketStatus = ticket.TicketStatus,//票据状态(用户已取消|-1，过号未到达|0，已领号|1，用户已到达|2)
                            ShopTicketID = ticket.ShopTicketID,//商户端票据id
                            SitType = ticket.PartySitName, //sitType,//座位类型
                            UserName = ticket.UserName,//排号人姓名
                            Mobile = ticket.Mobile,//手机号
                            CurrentTicketDisplayNum = "",//当前叫号
                            WaitCount = ticket.TicketStatus == TicketStatus.Normal ? ticket.WaitCount : 0, //waitCount,//还需排号人数
                            YesTicketMinute = (int)(DateTime.Now - ticket.TicketDate.ToLocalTime()).TotalMinutes,//已等待时间(分钟)//mwbydLib.GetJsonValues(returnStr, "result", "queues", "nowwait"), //(int)(DateTime.Now - ticket.TicketDate.ToLocalTime()).TotalMinutes,//已等待时间(分钟)
                            TicketDate = ticket.TicketDate.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),    //领号时间
                                                                                                             //NoTicketMinute = Convert.ToInt32(mwbydLib.GetJsonValues(returnStr, "result", "queues", "waittime")), //"",//还需等待（分钟）
                            PeopleNum = ticket.PeopleNum,//人数
                            UpdateTime = ticket.UpdateTime.ToLocalTime()
                        });
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }
            return rlist;
        }

        public async Task<TicketDetailDModel> LineUp(long millisecondsTime, string tshopID,long shopticketID, string mobile, int peopleNum)
        {
            TicketDetailDModel model = new TicketDetailDModel();
            MeiWeiBuYongDengFoodLib mwbydLib = new MeiWeiBuYongDengFoodLib();

            var retRes = await mwbydLib.GetQueue(millisecondsTime, tshopID, shopticketID.ToString(), mobile, peopleNum);

            if (retRes == "-5")
            {
                model.QueueSuccess = false;
                model.QueueMessage = "此手机号已经领过号了";
                return model;
            }
            string errno = mwbydLib.GetJsonValue(retRes, "errno");
            if (!string.IsNullOrEmpty(errno)&& errno.Equals("0")) //成功
            {
                string serialid = mwbydLib.GetJsonValue(retRes, "serialid", "result");
                model.PartyTicketID = serialid;
                model.QueueSuccess = true;
                return model;
            }
            else
            {
                model.QueueSuccess = false;
                string mess = mwbydLib.GetJsonValue(retRes, "errmsg");
                model.QueueMessage = mess;
                return model;
            }
            
        }
    }
}
