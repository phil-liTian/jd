using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Park.MP.Repository;
using MongoDB.Driver;
using Mc.Park.Entity;
using Mc.ClientUser.Service.ContractModel;
using System.Text;
using Mc.Park.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Mc.Park.BaseRepository;
using Mc.Park.Entity.dingzhi;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class TestController : BaseController
    {
        protected JMRightUseInfoRepo jmRightUseInfoRepo = RepositoryContainer.Resolve<JMRightUseInfoRepo>();
        protected DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();
        protected ParkMemberRightsRepo parkMemberRightsRepo = RepositoryContainer.Resolve<ParkMemberRightsRepo>();
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static DiscountSettingDicRepo discountSettingDicRepo = RepositoryContainer.Resolve<DiscountSettingDicRepo>();
        private static DiscountSettingRepo discountSettingRepo = RepositoryContainer.Resolve<DiscountSettingRepo>();
        private static DiscountMallRightsRepo discountMallRightsRepo = RepositoryContainer.Resolve<DiscountMallRightsRepo>();

        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        private static EventUnitRepo eventUnitRepo = RepositoryContainer.Resolve<EventUnitRepo>();
        private static ParkInvoiceCenterRepo parkInvoiceCenterRepo = RepositoryContainer.Resolve<ParkInvoiceCenterRepo>();
        private static ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private static AliPayOrderNodeTaskRepo aliPayOrderNodeTaskRepo = RepositoryContainer.Resolve<AliPayOrderNodeTaskRepo>();
        private static UUIDUpdateTaskRepo uUIDUpdateTaskRepo = RepositoryContainer.Resolve<UUIDUpdateTaskRepo>();
        private static ParkFeeOrderNewRepo parkFeeOrderNewRepo = RepositoryContainer.Resolve<ParkFeeOrderNewRepo>();

        private static MainParkFeeOrderRepo mainParkFeeOrderRepo = RepositoryContainer.Resolve<MainParkFeeOrderRepo>();

        // GET: Test
        public async Task<string> MallNameToPark()
        {
            var parkList = await parkRepo.GetListAsync();
            var mallIDList = parkList.Select(x => x.MallID);
            //var mallList = mallRepo.GetListByIds(mallIDList);

            //foreach (var mall in mallList)
            //{
            //    var parks = parkList.Where(x => x.MallID == mall.ID);
            //    foreach (var park in parks)
            //    {
            //        park.MallName = mall.Name;

            //        await parkRepo.FindOneAndUpdateAsync(x => x.ID == park.ID, park);
            //    }
            //}


            return "ok";
        }
        public async Task<string> Invoke()
        {
            return "ok";
        }
        /// <summary>
        ///  车场
        /// </summary>
        /// <returns></returns>
        public async Task<string> ParkDiscountReset(string OrderRecord = "6")
        {
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0 && x.OrderRecord == OrderRecord);
            foreach(var item in parkdiscountTemp)
            {
                if (item.BackUrl.IndexOf("{mallid}") > -1)
                {
                    var url = item.BackUrl.Replace("{mallid}", item.MallID.ToString());
                    await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.BackUrl, url));
                }
            }

            var parkdiscount = await parkDiscountSettingRepo.GetListAsync(x => x.OrderRecord == OrderRecord);
            foreach (var item in parkdiscount)
            {
                if (item.BackUrl.IndexOf("{mallid}") > -1)
                {
                    var url = item.BackUrl.Replace("{mallid}", item.MallID.ToString());
                    await parkDiscountSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.BackUrl, url));
                }
            }
            return "ok";
        }

        /// <summary>
        ///  车场刷智选
        /// </summary>
        /// <returns></returns>
        public async Task<string> ParkDiscount()
        {
            var parkList = await parkRepo.GetListAsync();
            foreach (var item in parkList)
            {
                await parkRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.MemberRightsIsIntellegent, true)
                .Set(m => m.PaidMemberIsIntellegent, true).Set(m => m.MallAllowanceIsIntellegent, true), writeConcern: WriteConcern.Acknowledged);
            }
            return "ok";
        }

        /// <summary>
        /// 刷立减标准规则到各车场规则表
        /// </summary>
        /// <returns></returns>
        public async Task<string> ParkReduction()
        {
            List<long> MallIDList = new List<long>();
            List<string> ParkList = new List<string>();
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0);
            if (parkdiscountTemp?.Count > 0)
            {
                parkdiscountTemp = parkdiscountTemp.OrderBy(x => x.MallID).ToList();
                //var parkHas = parkdiscountTemp.Distinct(new ParkDiscountSettingComparer());
                for (var i = 0; i < parkdiscountTemp.Count; i++)
                {
                    var item = parkdiscountTemp[i];
                    if (!MallIDList.Contains(item.MallID))
                    {
                        MallIDList.Add(item.MallID);
                    }
                    if (ParkList.Contains(item.BusiID))
                    {
                        continue;
                    }
                    var tmpModel = parkdiscountTemp.FirstOrDefault(x => x.BusiID == item.BusiID && x.BusiType == 0 && x.OrderRecord == "6");
                    if (tmpModel == null)
                    {
                        // 添加一条记录
                        await discountSettingRepo.InsertAsync(new DiscountSetting()
                        {
                            MallID = item.MallID,
                            BusiType = 0,
                            BusiID = item.BusiID,
                            IsStandard = true,
                            DiscountName = "停车随机立减优惠",
                            QueryUrl = "http://park.discount.mallcoo.cn/StandardQuery/Reduction",
                            DeductUrl = "http://park.discount.mallcoo.cn/StandardDeduction/Reduction",
                            RollbackUrl = "http://park.discount.mallcoo.cn/StandardRollback/Reduction",
                            IsOpen = true,
                            CreateTime = DateTime.Now,
                            UpdateTime = DateTime.Now,
                            OrderRecord = "6",
                            SortWeight = 350,
                            BackUrl = "https://park.mp.mallcoo.cn/DiscountManage/ReductionFactory?mallid=" + item.MallID
                        });
                    }
                    ParkList.Add(item.BusiID);
                }
            }
            if (MallIDList?.Count > 0)
            {
                List<DiscountMallRights> addItems = new List<DiscountMallRights>();
                for (var i = 0; i < MallIDList.Count; i++)
                {
                   var model = await discountMallRightsRepo.GetAsync(x => x.MallID == MallIDList[i] && x.BusiType == 0);
                    if (model == null)
                    {
                        addItems.Add(new DiscountMallRights()
                        {
                            MallID = MallIDList[i],
                            BusiType = 0,
                            Standard = new List<DiscountMallRightsItem>()
                            {
                                new DiscountMallRightsItem()
                                {
                                    OrderRecord = "6",
                                    IsOpen = true
                                }
                            },
                            Nosec = new List<DiscountMallRightsItem>()
                            {
                                new DiscountMallRightsItem()
                                {
                                    OrderRecord = "6",
                                    IsOpen = true
                                }
                            },
                            IsRightsUsedOnlyByMember = false
                        });
                    }
                    else
                    {
                        List<DiscountMallRightsItem> list = new List<DiscountMallRightsItem>();
                        List<DiscountMallRightsItem> Nlist = new List<DiscountMallRightsItem>();
                        list.Add(new DiscountMallRightsItem()
                        {
                            IsOpen = true,
                            OrderRecord = "6"
                        });
                        Nlist.Add(new DiscountMallRightsItem()
                        {
                            IsOpen = true,
                            OrderRecord = "6"
                        });
                        if (model.Standard != null)
                        {
                            list = model.Standard.Union(list).Distinct(new ParkReductionComparer()).ToList();
                        }
                        if (model.Nosec != null)
                        {
                            Nlist = model.Nosec.Union(Nlist).Distinct(new ParkReductionComparer()).ToList();
                        }
                        await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.MallID == MallIDList[i] && x.BusiType == 0
                        , x => x.Set(m => m.Standard, list).Set(m => m.Nosec, Nlist));
                    }
                }
                if (addItems.Count > 0)
                {
                    await discountMallRightsRepo.InsertBatchAsync(addItems);
                }
            }
            return "ok";
        }

        public class ParkReductionComparer : IEqualityComparer<DiscountMallRightsItem>
        {
            public bool Equals(DiscountMallRightsItem x, DiscountMallRightsItem y)
            {
                if (x == null)
                    return y == null;
                return x.OrderRecord == y.OrderRecord;
            }


            public int GetHashCode(DiscountMallRightsItem obj)
            {
                if (obj == null || string.IsNullOrWhiteSpace(obj.OrderRecord))
                    return 0;
                return obj.OrderRecord.GetHashCode();
            }
        }


        public async Task<string> ParkReductionSort()
        {
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0 && x.OrderRecord == "6");
            if (parkdiscountTemp?.Count > 0)
            {
                for (var i = 0; i < parkdiscountTemp.Count; i++)
                {
                    var item = parkdiscountTemp[i];
                    await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.SortWeight, 350));
                }
            }
            return "ok";
        }

        /// <summary>
        /// 刷立减标准规则到各车场规则表
        /// </summary>
        /// <returns></returns>
        public async Task<string> ParkReductionRefresh()
        {
            bool open = false;
            List<long> MallIDList = new List<long>();
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0);
            if (parkdiscountTemp?.Count > 0)
            {
                parkdiscountTemp = parkdiscountTemp.OrderBy(x => x.MallID).ToList();
                for (var i = 0; i < parkdiscountTemp.Count; i++)
                {
                    var item = parkdiscountTemp[i];
                    if (!MallIDList.Contains(item.MallID))
                    {
                        MallIDList.Add(item.MallID);
                    }
                }
            }
            if (MallIDList?.Count > 0)
            {
                List<DiscountMallRights> addItems = new List<DiscountMallRights>();
                for (var i = 0; i < MallIDList.Count; i++)
                {
                    var model = await discountMallRightsRepo.GetAsync(x => x.MallID == MallIDList[i] && x.BusiType == 0);
                    if (model == null)
                    {
                        addItems.Add(new DiscountMallRights()
                        {
                            MallID = MallIDList[i],
                            BusiType = 0,
                            Standard = new List<DiscountMallRightsItem>()
                            {
                                new DiscountMallRightsItem()
                                {
                                    OrderRecord = "6",
                                    IsOpen = open
                                }
                            },
                            Nosec = new List<DiscountMallRightsItem>()
                            {
                                new DiscountMallRightsItem()
                                {
                                    OrderRecord = "6",
                                    IsOpen = open
                                }
                            },
                            IsRightsUsedOnlyByMember = false
                        });
                    }
                    else
                    {
                        List<DiscountMallRightsItem> list = new List<DiscountMallRightsItem>();
                        List<DiscountMallRightsItem> Nlist = new List<DiscountMallRightsItem>();
                        list.Add(new DiscountMallRightsItem()
                        {
                            IsOpen = open,
                            OrderRecord = "6"
                        });
                        Nlist.Add(new DiscountMallRightsItem()
                        {
                            IsOpen = open,
                            OrderRecord = "6"
                        });
                        if (model.Standard != null)
                        {
                            model.Standard.ForEach(item =>
                            {
                                if (item.OrderRecord == "6")
                                {
                                    item.IsOpen = open;
                                }
                            });
                            list = model.Standard;
                        }
                        if (model.Nosec != null)
                        {
                            model.Nosec.ForEach(item =>
                            {
                                if (item.OrderRecord == "6")
                                {
                                    item.IsOpen = open;
                                }
                            });
                            Nlist = model.Nosec;
                        }
                        await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.MallID == MallIDList[i] && x.BusiType == 0
                        , x => x.Set(m => m.Standard, list).Set(m => m.Nosec, Nlist));
                    }
                }
                if (addItems.Count > 0)
                {
                    await discountMallRightsRepo.InsertBatchAsync(addItems);
                }
            }
            return "ok";
        }

        /// <summary>
        /// eventUnit
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> EventTest(string ID = "61149776c3b5f55754c80fce")
        {
            await eventUnitRepo.FindOneAndUpdateAsync(x => x.ID == ID, x => x.Set(m => m.Status, Enum.Status.Normal));
            return "ok";
        }

        #region

        [HttpGet]
        public async Task<string> RefreshDiscountWeight(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "test";
            }

            var list = await discountSettingRepo.GetListAsync(x => x.BusiType == 0 & x.SortWeight == 0);
            if (list?.Count > 0)
            {
                var listDic = await discountSettingDicRepo.GetListAsync(x => x.BusiType == 0);
                for (int i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    var itemDic = listDic.FirstOrDefault(x => x.OrderRecord == item.OrderRecord);
                    if (itemDic != null)
                    {
                        await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.SortWeight, itemDic.SortWeight));
                    }
                }
            }

            return "ok";
        }

        #endregion

        private static DZFRXTDBounsRepo dZFRXTDBounsRepo = RepositoryContainer.Resolve<DZFRXTDBounsRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> FRXTDBouunsType()
        {
            var tempList = await dZFRXTDBounsRepo.GetListAsync();
            if (tempList?.Count > 0)
            {
                for (int i = 0; i < tempList.Count; i++)
                {
                    var item = tempList[i];
                    await dZFRXTDBounsRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.Type, 0));
                }
            }
            return "ok";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> FRXTDBouunsTypeEdit(string id, int type = 1)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                var temp = await dZFRXTDBounsRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.Type, type));
                if (temp != null)
                {
                    return "ok123";
                }
            }
            return "ok";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> FRXTDBouunsTypeUpdate(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                var temp = await dZFRXTDBounsRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.Updator, "").Set(m => m.UpdatorID, 0));
                if (temp != null)
                {
                    return "ok123";
                }
            }
            return "ok";
        }


        /// <summary>
        /// 刷停车费减免标准规则到各车场规则表
        /// </summary>
        /// <returns></returns>
        public async Task<string> ParkShopReduction()
        {
            List<long> MallIDList = new List<long>();
            List<string> ParkList = new List<string>();
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0);
            if (parkdiscountTemp?.Count > 0)
            {
                parkdiscountTemp = parkdiscountTemp.OrderBy(x => x.MallID).ToList();
                //var parkHas = parkdiscountTemp.Distinct(new ParkDiscountSettingComparer());
                for (var i = 0; i < parkdiscountTemp.Count; i++)
                {
                    var item = parkdiscountTemp[i];
                    if (!MallIDList.Contains(item.MallID))
                    {
                        MallIDList.Add(item.MallID);
                    }
                    if (ParkList.Contains(item.BusiID))
                    {
                        continue;
                    }
                    var tmpModel = parkdiscountTemp.FirstOrDefault(x => x.BusiID == item.BusiID && x.BusiType == 0 && x.OrderRecord == "7");
                    if (tmpModel == null)
                    {
                        // 添加一条记录
                        await discountSettingRepo.InsertAsync(new DiscountSetting()
                        {
                            MallID = item.MallID,
                            BusiType = 0,
                            BusiID = item.BusiID,
                            IsStandard = true,
                            DiscountName = "停车费减免",
                            QueryUrl = "http://park.discount.mallcoo.cn/StandardQuery/ShopReduction",
                            DeductUrl = "http://park.discount.mallcoo.cn/StandardDeduction/ShopReduction",
                            RollbackUrl = "http://park.discount.mallcoo.cn/StandardRollback/ShopReduction",
                            IsOpen = true,
                            CreateTime = DateTime.Now,
                            UpdateTime = DateTime.Now,
                            OrderRecord = "7",
                            SortWeight = 500,
                            BackUrl = "https://park.mp.mallcoo.cn/DiscountManage/ShopReductionFactory?mallid=" + item.MallID
                        });
                    }
                    ParkList.Add(item.BusiID);
                }
            }
            return "ok";
        }


        /// <summary>
        /// 会员权益回滚
        /// </summary>
        /// <param name="id"></param>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> ParkMemberRightsBack(string id ,string test = "")
        {
            if (string.IsNullOrWhiteSpace(test) || string.IsNullOrWhiteSpace(id))
            {
                return "test";
            }
            var temp = await parkMemberRightsRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.Status, Enum.Status.Normal));
            if (temp != null)
            {
                return "ok123";
            }

            return "testOK";
        }


        /// <summary>
        /// 定制会员权益回滚
        /// </summary>
        /// <param name="id"></param>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> DzParkMemberRightsBack(string id, string test = "")
        {
            if (string.IsNullOrWhiteSpace(test) || string.IsNullOrWhiteSpace(id))
            {
                return "test";
            }
            var temp = await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.Status, Enum.Status.Normal));
            if (temp != null)
            {
                return "ok123";
            }

            return "testOK";
        }

        public async Task<string> ParkShopReductionDelete(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "test";
            }
            Dictionary<string, string> dic = new Dictionary<string, string>();
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0 && x.OrderRecord == "7");
            for (int i = 0; i < parkdiscountTemp.Count; i++)
            {
                var item = parkdiscountTemp[i];
                var tempItem = parkdiscountTemp.Where(x => x.BusiID == item.BusiID && x.MallID == item.MallID).ToList();
                if (tempItem?.Count > 1)
                {
                    if(!dic.ContainsKey(item.MallID + "_" + item.BusiID))
                    {
                        dic.Add(item.MallID + "_" + item.BusiID, item.ID);
                    }
                }
            }

            foreach (var item in dic)
            {
                var ID = item.Value;
                await discountSettingRepo.DeleteOneAsync(x => x.ID == ID);
            }

            return "testOK";
        }

        private static ParkFeeInvoiceSetRepo parkFeeInvoiceSetRepo = RepositoryContainer.Resolve<ParkFeeInvoiceSetRepo>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> InvoiceSplitInfoSet(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            var invoiceSet = await parkFeeInvoiceSetRepo.GetListAsync(x => x.IsParkInvoice == 1 && x.InvoiceType == Enum.InvoiceType.Electronic);
            if (invoiceSet?.Count > 0)
            {
                for (int i = 0; i < invoiceSet.Count; i++)
                {
                    var item = invoiceSet[i];
                    var parkList = await parkRepo.GetListAsync(x => x.MallID == item.MallID && x.Status == Enum.Status.Normal);
                    item.invoiceSetSplitInfo = new List<InvoiceSetSplit>();
                    if (parkList?.Count > 0)
                    {
                        for (int j = 0; j < parkList.Count; j++)
                        {
                            var itemPark = parkList[j];
                            item.invoiceSetSplitInfo.Add(new InvoiceSetSplit()
                            {
                                GoodsCode = item.GoodsCode,
                                ClassificationCode = item.ClassificationCode,
                                TaxRate = item.TaxRate,
                                Name = item.Name,
                                ParkID = itemPark.ID
                            });
                        }
                    }
                    await parkFeeInvoiceSetRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.invoiceSetSplitInfo, item.invoiceSetSplitInfo));
                }
            }

            return "ok";
        }

        private static CalendarRepo calendarRepo = RepositoryContainer.Resolve<CalendarRepo>();

        [HttpGet]
        public async Task<string> UpdateCalendar(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }

            #region 数据

            Dictionary<string, string> dic = new Dictionary<string, string>();
            
            dic.Add("2025-01-01", "元旦");

            dic.Add("2025-01-28", "春节");
            dic.Add("2025-01-29", "春节");
            dic.Add("2025-01-30", "春节");
            dic.Add("2025-02-01", "春节");
            dic.Add("2025-02-02", "春节");
            dic.Add("2025-02-03", "春节");
            dic.Add("2025-02-04", "春节");

            dic.Add("2025-04-04", "清明节");
            dic.Add("2025-04-05", "清明节");
            dic.Add("2025-04-06", "清明节");

         
            dic.Add("2025-05-01", "劳动节");
            dic.Add("2025-05-02", "劳动节");
            dic.Add("2025-05-03", "劳动节");
            dic.Add("2025-05-04", "劳动节");
            dic.Add("2025-05-05", "劳动节");

            dic.Add("2025-05-31", "端午节");
            dic.Add("2025-06-01", "端午节");
            dic.Add("2025-06-02", "端午节");

            dic.Add("2025-10-01", "国庆节");
            dic.Add("2025-10-02", "国庆节");
            dic.Add("2025-10-03", "国庆节");
            dic.Add("2025-10-04", "国庆节");
            dic.Add("2025-10-05", "国庆节");
            dic.Add("2025-10-06", "国庆节");
            dic.Add("2025-10-07", "国庆节");
            dic.Add("2025-10-08", "国庆节");
            #endregion

            var i = 0;
            var list = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);
            foreach (var item in dic)
            {
                if (list.Exists(x => x == item.Key))
                {
                    continue;
                }
                Calendar model = new Calendar();
                model.DateTime = item.Key;
                model.Describe = item.Value;
                model.DateType = Enum.BonusConvertTimeType.Holiday;
                await calendarRepo.InsertAsync(model);
                i++;
            }

            return "ok";
        }


        /// <summary>
        /// 根据id删除指定日期
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> DelelteCalendar(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return "error";
            }

             await calendarRepo.DeleteOneAsync(x => x.ID == id);
            return "ok";
        }

        /// <summary>
        /// 刷标准规则到各车场优惠核心规则表
        /// </summary>
        /// <returns></returns>
        public async Task<string> EveryParkNewRefresh(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            string OrderRecord = "10";

            var dicModel = await discountSettingDicRepo.GetAsync(x => x.BusiType == 0 && x.OrderRecord == OrderRecord);
            if (dicModel == null)
            {
                return OrderRecord;
            }
            List<long> MallIDList = new List<long>();
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 0);
            if (parkdiscountTemp?.Count > 0)
            {
                parkdiscountTemp = parkdiscountTemp.OrderBy(x => x.MallID).ToList();
                for (var i = 0; i < parkdiscountTemp.Count; i++)
                {
                    var item = parkdiscountTemp[i];
                    if (!MallIDList.Contains(item.MallID) && item.MallID > 0)
                    {
                        MallIDList.Add(item.MallID);
                    }
                }
            }
            if (MallIDList?.Count > 0)
            {
                List<DiscountSetting> addItems = new List<DiscountSetting>();
                for (var i = 0; i < MallIDList.Count; i++)
                {
                    var parkList = await parkRepo.GetListAsync(x => x.MallID == MallIDList[i] && x.Status == Enum.Status.Normal);
                    for (int j = 0; j < parkList.Count; j++)
                    {
                        var model = await discountSettingRepo.GetAsync(x => x.MallID == MallIDList[i] && x.BusiID == parkList[j].ID.ToString() && x.OrderRecord == OrderRecord && x.BusiType == 0);
                        if (model == null)
                        {
                            addItems.Add(new DiscountSetting()
                            {
                                MallID = MallIDList[i],
                                BusiID = parkList[j].ID.ToString(),
                                BusiType = 0,
                                IsStandard = true,
                                DiscountName = "会员停车优惠Pro",
                                QueryUrl = dicModel.QueryUrl,
                                DeductUrl = dicModel.DeductUrl,
                                RollbackUrl = dicModel.RollbackUrl,
                                IsOpen = true,
                                OrderRecord = OrderRecord,
                                SortWeight = dicModel.SortWeight,
                                BackUrl = dicModel.BackUrl.Replace("{mallid}", MallIDList[i].ToString())
                            });
                        }
                    }
                }
                if (addItems.Count > 0)
                {
                    await discountSettingRepo.InsertBatchAsync(addItems);
                }
            }
            return "ok";
        }


        PorscheOutNotifyTaskRepo porscheOutNotifyTaskRepo = RepositoryContainer.Resolve<PorscheOutNotifyTaskRepo>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> PorscheOutNotifyTaskDel(string id, string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            try
            {
                var temp = await porscheOutNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == id && x.ProcessState != Enum.Task.ProcessState.Completed, x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Completed));
                if (temp != null)
                {
                    return "ok";
                }
                else
                {
                    return "ok1";
                }
            }
            catch (Exception)
            {
                return "Exception";
            }
        }

        /// <summary>
        /// 刷标买单标准优惠核规则
        /// </summary>
        /// <returns></returns>
        public async Task<string> EveryMallcooPayNewRefresh(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            string OrderRecord = "3";

            var dicModel = await discountSettingDicRepo.GetAsync(x => x.BusiType == 2 && x.OrderRecord == OrderRecord);
            if (dicModel == null)
            {
                return OrderRecord;
            }
            await discountSettingDicRepo.FindOneAndUpdateAsync(x => x.ID == dicModel.ID, x => x.Set(m => m.DiscountName, "券优惠"));
            var parkdiscountTemp = await discountSettingRepo.GetListAsync(x => x.BusiType == 2 && x.OrderRecord == OrderRecord);
            if (parkdiscountTemp?.Count > 0)
            {
                for (var i = 0; i < parkdiscountTemp.Count; i++)
                {
                    var item = parkdiscountTemp[i];
                    await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.DiscountName, "券优惠"));
                }
            }
            
            return "ok";
        }

        /// 获取所以车场的商场ID
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> GetInvoiceMallIDs(string test)
        {
            try
            {
                var parkList = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
                if (parkList?.Count > 0)
                {
                    var mallids = parkList.Select(x => x.MallID).Distinct().ToList();
                    var setList = await parkFeeInvoiceSetRepo.GetListAsync(x => x.InvoiceType == Enum.InvoiceType.Electronic);
                    if (setList?.Count > 0)
                    {
                        var mallidsSet = setList.Select(x => x.MallID).Distinct().ToList();
                        var result = mallids.Intersect(mallidsSet);
                        return string.Join(",", result.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                return "Exception" + ex.Message;
            }
            return "ok";
        }

        /// <summary>
        /// 指定商场MallID发票状态
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> RefreshInvoce(long MallID, string test, bool isSuc = false)
        {
            if (string.IsNullOrWhiteSpace(test) || MallID == 0)
            {
                return "error";
            }
            try
            {
                List<ParkInvoiceCenter> invoiceList = new List<ParkInvoiceCenter>();
                if (isSuc)
                {
                    invoiceList = await parkInvoiceCenterRepo.GetListAsync(x => x.MallID == MallID && x.InvoiceStatus == Enum.InvoiceStatesType.Success);
                    if (invoiceList?.Count > 0)
                    {
                        for (int i = 0; i < invoiceList.Count; i++)
                        {
                            var item = invoiceList[i];
                            if (item.OrderIDs?.Count > 0)
                            {
                                for (int j = 0; j < item.OrderIDs.Count; j++)
                                {
                                    // 对应订单进行更新
                                    try
                                    {
                                        var itemOrder = item.OrderIDs[j];
                                        await mainParkFeeOrderRepo.FindOneAndUpdateAsync(y => y.ID == itemOrder && y.InvoiceStatus != Enum.InvoiceStatesType.Success, y => y.Set(m => m.InvoiceStatus, Enum.InvoiceStatesType.Success).Set(m => m.InvoiceOrderNo, item.InvoiceOrderNo), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                    }
                                    catch { }
                                }
                            }
                        }
                    }
                }
                else
                {
                    invoiceList = await parkInvoiceCenterRepo.GetListAsync(x => x.MallID == MallID && x.InvoiceStatus != Enum.InvoiceStatesType.Success && x.CreateTime > DateTime.Now.AddDays(-7));
                    if (invoiceList?.Count > 0)
                    {
                        for (int i = 0; i < invoiceList.Count; i++)
                        {
                            var itemInvoice = invoiceList[i];
                            if (string.IsNullOrWhiteSpace(itemInvoice.InvoiceOrderNo))
                            {
                                continue;
                            }
                            var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
                            {
                                MallID = itemInvoice.MallID,
                                UID = itemInvoice.ApplicantID,
                                InvoiceOrderNo = itemInvoice.InvoiceOrderNo,
                            };
                            var res = await Mc.InvoiceCenter.Client.APIClient.GetInstance.QueryInvoiceOrderAsync(request);
                            if (res.Code == 1)
                            {
                                var tempStatus = res.Data.InvoiceStatus;
                                int status = (int)tempStatus;
                                if (itemInvoice.InvoiceStatus != (Enum.InvoiceStatesType)status)
                                {
                                    itemInvoice.InvoiceStatus = (Enum.InvoiceStatesType)status;
                                    // 对应订单进行更新
                                    try
                                    {
                                        await parkInvoiceCenterRepo.FindOneAndUpdateAsync(y => y.ID == itemInvoice.ID, y => y.Set(m => m.InvoiceStatus, itemInvoice.InvoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                    }
                                    catch (Exception ex) { ViewBag.ErrorMessage = ex.Message; }
                                    if (itemInvoice.OrderIDs?.Count > 0)
                                    {
                                        for (int j = 0; j < itemInvoice.OrderIDs.Count; j++)
                                        {
                                            // 对应订单进行更新
                                            try
                                            {
                                                var itemOrder = itemInvoice.OrderIDs[j];
                                                await mainParkFeeOrderRepo.FindOneAndUpdateAsync(y => y.ID == itemOrder, y => y.Set(m => m.InvoiceStatus, itemInvoice.InvoiceStatus).Set(m => m.InvoiceOrderNo, itemInvoice.InvoiceOrderNo), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                            }
                                            catch { }
                                        }
                                    }
                                }
                            }
                        }
                    }
                } 
                
            }
            catch (Exception ex)
            {
                return "Exception" + ex.Message;
            }
            return "ok";
        }


        /// <summary>
        /// 标准车场会员权益更新会员对应的ID
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> RefreshMemberIDs(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            try
            {
                List<MemberCardConfigModel> memberList = new List<MemberCardConfigModel>();
                long curMallID = 0;
                var parkList = await parkRepo.GetListAsync(x => x.Status == Enum.Status.Normal);
                if (parkList?.Count > 0)
                {
                    parkList = parkList.OrderBy(x => x.MallID).ToList();
                    for (int i = 0; i < parkList.Count; i++)
                    {
                        var park = parkList[i];
                        if (curMallID != park.MallID)
                        {
                            curMallID = park.MallID;
                            memberList = new List<MemberCardConfigModel>();
                        }
                        if (park.MemberRights?.Count > 0)
                        {
                            if (!(memberList?.Count > 0))
                            {
                                var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = park.MallID });
                                if (memberCardConfigList.Data != null)
                                {
                                    memberList = memberCardConfigList.Data;
                                }
                            }
                            if (memberList?.Count > 0)
                            {
                                // 根据Title匹配更新ID
                                for (int j = 0; j < park.MemberRights.Count; j++)
                                {
                                    var item = park.MemberRights[j];
                                    var model = memberList.FirstOrDefault(x => x.Title == item.MemberLevel);
                                    if (model != null)
                                    {
                                        park.MemberRights[j].CardTypeID = model.ID;
                                    }
                                }
                                // 执行更新
                                await parkRepo.UpdateOneAsync(x => x.ID == park.ID, x => x.Set(m => m.MemberRights, park.MemberRights));
                            }
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "ok";
        }


        /// <summary>
        /// 处理支付宝同步任务
        /// </summary>
        /// <param name="test"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<string> RefreshAliTask(string test, string ID)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            if (string.IsNullOrWhiteSpace(ID))
            {
                return "ID";
            }
            try
            {
               var model =  await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == ID, x => x.Set(m => m.ProcessState, Enum.Task.ProcessState.Completed));
               return model == null ? "不存在" : "已处理";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public async Task<string> AddUUIDUpdateTask(string test, long mallID, string uUID)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            if (string.IsNullOrWhiteSpace(uUID))
            {
                return "UUID";
            }
            try
            {
                // 添加UUID更新任务
                var model = new UUIDUpdateTask()
                {
                    UUID = uUID,
                    MallID = mallID,
                    UID = 190403476,
                    UUIDInfoID = ""
                };
                await uUIDUpdateTaskRepo.InsertAsync(model);
                return string.IsNullOrWhiteSpace(model.ID) ? "不存在" : "已处理";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        #region 用户绑定会员

        // 56914840  10658
        // tde_park0_1348BE910658644606932 tde_park0_1348BE910658644533628  粤BAF3061
        // tde_park0_1348BE610658642474257 苏UG312A
        public async Task<string> AddOrderUserInfo(string test, long mallID, long uid)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            if (uid == 0)
            {
                return "UUID";
            }
            StringBuilder sbStr = new StringBuilder();
            try
            {
                UserGetResponse user = new UserGetResponse();
                try
                {
                    user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { UID = uid, MallID = mallID });
                }
                catch (Exception exx)
                {
                    return "3:" + exx.Message;
                }
                MallCardGetResponse mallCardRes = new MallCardGetResponse();
                MallCardCModel mallCardModel = null;
                try
                {
                    mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = false });
                    mallCardModel = mallCardRes.Data;
                }
                catch (Exception exxx)
                {
                    return "4:" + exxx.Message;
                }
                List<string> OrderTradeList = new List<string>();
                OrderTradeList.Add("tde_park0_1348BE910658644606932");
                OrderTradeList.Add("tde_park0_1348BE910658644533628");
                OrderTradeList.Add("tde_park0_1348BE610658642474257");

                try
                {
                    for (int i = 0; i < OrderTradeList.Count; i++)
                    {
                        parkFeeOrderNewRepo.CollectionName = "ParkFeeOrder";
                        var order = await parkFeeOrderNewRepo.GetAsync(x => x.OrderTradeNo == OrderTradeList[i]);
                        if (order != null)
                        {
                            order.UID = uid;
                            order.MemberInfo = new ParkMemberInfo(
                                mallCardModel != null ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                                mallCardModel != null ? mallCardModel.Mobile : (user.Code == 1 && user.Data != null ? user.Data.Mobile : ""),
                                mallCardModel != null ? mallCardModel.RefID : "",
                                mallCardModel != null ? mallCardModel.CardNo : "",
                                mallCardModel != null ? mallCardModel.CardTitle : "",
                                mallCardModel != null ? mallCardModel.Bonus : 0
                            );
                            await parkFeeOrderNewRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order);
                            sbStr.AppendFormat($"{order.UID}-success");
                        }
                        else
                        {
                            sbStr.AppendFormat($"{order.UID}-fail");
                        }
                    }
                }
                catch (Exception exs)
                {
                    return "1:" + exs.Message;
                }
                
            }
            catch (Exception ex)
            {
                return "2:" + ex.Message;
            }
            return sbStr.ToString();
        }

        #endregion

        #region

        private DiscountType getDiscountType(bool isStandard, string nameOrOrderRecord)
        {
            DiscountType discountType = DiscountType.ThirdPrivilege;
            if (isStandard)
            {
                switch (nameOrOrderRecord)
                {
                    case "1":
                    case "2":
                    case "5":
                    case "6":
                    case "7":
                    case "8":
                    case "10":
                        discountType = DiscountType.Allowance;
                        break;
                    case "3":
                        discountType = DiscountType.Coupon;
                        break;
                    case "4":
                    case "9":
                        discountType = DiscountType.Bonus;
                        break;
                }
            }
            else
            {
                if (nameOrOrderRecord.IndexOf("积分") > -1)
                {
                    discountType = DiscountType.Bonus;
                }
                else if (nameOrOrderRecord.IndexOf("券") > -1)
                {
                    discountType = DiscountType.Coupon;
                }
                else if (nameOrOrderRecord.IndexOf("权益") > -1)
                {
                    discountType = DiscountType.Allowance;
                }
                else if (nameOrOrderRecord.IndexOf("消费") > -1)
                {
                    discountType = DiscountType.Consume;
                }
                else
                {
                    discountType = DiscountType.ThirdPrivilege;
                }
            }
            return discountType;
        }

        public async Task<string> RefreshDiscountType(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "err";
            }
            try
            {
                var list = await discountSettingRepo.GetListAsync(x => x.BusiType == 0);
                for (int i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    var typeGetV = getDiscountType(item.IsStandard, (item.IsStandard ? item.OrderRecord : item.DiscountName));
                    await discountSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.DiscountType, typeGetV));
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "ok";
        }

        #endregion

        #region 更新积分Pro限制条件

        private static BonusProSettingRepo bonusProSettingRepo = RepositoryContainer.Resolve<BonusProSettingRepo>();


        public class BonusProLimitComparer : IEqualityComparer<CardScoreSet>
        {
            public bool Equals(CardScoreSet x, CardScoreSet y)
            {
                if (x == null)
                    return y == null;
                return x.CardGradeID == y.CardGradeID;
            }


            public int GetHashCode(CardScoreSet obj)
            {
                if (obj == null)
                    return 0;
                return obj.CardGradeID.GetHashCode();
            }
        }

        /// <summary>
        /// 更新积分Pro限制条件
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        public async Task<string> RefreshBonusProLimit(string test)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            try
            {
                var list = await bonusProSettingRepo.GetListAsync();
                if (list?.Count > 0)
                {
                    foreach(var item in list)
                    {
                        if (item.BonusProConfigs?.Count > 0)
                        {
                            foreach(var itemPro in item.BonusProConfigs)
                            {
                                // 找到对应的优惠条目，将整体的设置更新到具体的配置中。
                                if (itemPro.CardScoreSetList?.Count > 0)
                                {
                                    if (itemPro.LimitSets == null)
                                    {
                                        var bounsLimitType = itemPro.BonusLimitType;
                                        var maxBonbus = itemPro.MaxBonbus;
                                        var maxNumber = itemPro.MaxNumber;
                                        var leftList = itemPro.CardScoreSetList.Distinct(new BonusProLimitComparer()).ToList();
                                        List<LimitSet> limitSets = new List<LimitSet>();
                                        foreach (var leftItem in leftList)
                                        {
                                            limitSets.Add(new LimitSet()
                                            {
                                                CardGradeID = leftItem.CardGradeID,
                                                CardGradeTitle = leftItem.CardGradeTitle,
                                                BonusLimitType = bounsLimitType,
                                                MaxBonbus = maxBonbus,
                                                MaxNumber = maxNumber
                                            });
                                        }
                                        itemPro.LimitSets = limitSets;
                                    }
                                }
                            }
                        }
                        // 更新数据库
                        await bonusProSettingRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.BonusProConfigs, item.BonusProConfigs));
                    }
                }
                return "ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        #endregion

        #region 根据订单号，更新UUID

        public async Task<string> UpdateUUIDWithOrder(string test, string orderTradeNo, string uuid)
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            if (string.IsNullOrWhiteSpace(uuid) || string.IsNullOrWhiteSpace(orderTradeNo))
            {
                return "UUID";
            }

            await parkFeeOrderRepo.FindOneAndUpdateAsync(y => y.OrderTradeNo == orderTradeNo, y => y.Set(m => m.UUID, uuid), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

            return "OK";
        }

        #endregion

        #region 根据UID 和 车牌号，进行操作

        public async Task<string> HLRightHandel(string test, string plateNo, long uid)
        {
           
            if (string.IsNullOrWhiteSpace(test))
            {
                return "error";
            }
            if (uid == 0 || string.IsNullOrWhiteSpace(plateNo))
            {
                return "UUID";
            }
            if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return "IdentityType";
            }

            await jmRightUseInfoRepo.UpdateManyAsync(x => x.PlateNo == plateNo && x.UID == uid && x.DiscountType == 1, x => x.Set(m => m.Status, Status.Deleted));

            return "OK";
        }

        #endregion


    }
}