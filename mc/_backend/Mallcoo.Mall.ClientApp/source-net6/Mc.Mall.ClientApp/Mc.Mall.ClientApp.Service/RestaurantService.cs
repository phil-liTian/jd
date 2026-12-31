using Mc.Mall.ClientApp.Business;
using Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 餐饮
    /// </summary>
    public class RestaurantService
    {
        /// <summary>
        /// 是否启用签到距离限制(0:不启用，1启用)
        /// </summary>
        public readonly static int ISCheckinDistanceLimit = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ISCheckinDistanceLimit"]);

        private readonly MallQueueConfigRepo mallQueueConfigRepo;
        private readonly UserRepo userRepo;
        private readonly ShopRepo shopRepo;
        private readonly ShopQueueConfigRepo shopQueueConfigRepo;
        private readonly TicketRepo ticketRepo;
        private readonly MeiWeiBuYongDengFoodLib mwbydLib;
        private readonly QueueFactory queueFactory;
        public RestaurantService(MallQueueConfigRepo mallQueueConfigRepo, UserRepo userRepo, ShopRepo shopRepo, ShopQueueConfigRepo shopQueueConfigRepo, TicketRepo ticketRepo, MeiWeiBuYongDengFoodLib mwbydLib, QueueFactory queueFactory)
        {
            this.mallQueueConfigRepo = mallQueueConfigRepo;
            this.userRepo = userRepo;
            this.shopRepo = shopRepo;
            this.shopQueueConfigRepo = shopQueueConfigRepo;
            this.ticketRepo = ticketRepo;
            this.mwbydLib = mwbydLib;
            this.queueFactory = queueFactory;
        }

        #region 菜系列表
        public async Task<CuisineListResponse> GetCuisineList(GetCuisineListRequest request)
        {
            var result = new CuisineListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            List<CuisineModel> list = new List<CuisineModel>();
            var entity = await mallQueueConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (entity != null)
            {
                if (entity.CuisineList != null && entity.CuisineList.Count > 0)
                {

                    foreach (var item in entity.CuisineList)
                    {
                        list.Add(new CuisineModel
                        {
                            Name = item.Name,
                            CommercialTypeID = item.CommercialTypeID,
                            SubCommercialTypeID = item.SubCommercialTypeID,
                            Rank = item.Rank
                        });
                    }
                }
            }
            else
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = "商场未配置菜系";
                return result;
            }
            result.Data = list.OrderByDescending(t => t.Rank).ToList();
            return result;
        }
        #endregion


        /// <summary>
        /// 领号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TicketResponse> LineUp(GetTicketRequest request)
        {
            var result = new ClientApp.Service.ContractModel.TicketResponse();
            result.Data = new GetTicketResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (!Mc.Util.Verifyer.IsMobile(request.Mobile))
            {
                result.Code = CodeEnum.UserPhoneIsError.GetValue();
                result.Message = "手机号码不正确";
                return result;
            }
            var user = await userRepo.GetAsync(x => x.ID == request.UserID);
            if (user == null || (user != null && user.Status != Enum.Status.Normal))
            {
                result.Code = CodeEnum.UserIsNull.GetValue();
                result.Message = "用户不存在或者冻结";
                return result;
            }
            var shop = await shopRepo.GetAsync(x => x.ID == request.ShopID);
            if (shop == null)
            {
                result.Code = CodeEnum.ShopNotNormal.GetValue();
                result.Message = "不存在相应的商家";
                return result;
            }
            var mallqueueconfig = await mallQueueConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (mallqueueconfig == null)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = CodeEnum.MallQueueCommErr.GetDesc();
                return result;
            }
            if (!mallqueueconfig.IsQueueUp)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = "商场不支持排号";
                return result;
            }

            var shopqueueconfig = await shopQueueConfigRepo.GetAsync(x => x.ShopID == request.ShopID && x.Status == Status.Normal);//开通排号的商户
            if (shopqueueconfig == null)
            {
                result.Code = CodeEnum.ShopQueueCommErr.GetValue();
                result.Message = "商家不支持排号";
                return result;
            }

            var ticket = new Ticket();
            ticket.ShopTicketID = GuidToLongID();
            ticket.UserID = request.UserID;
            ticket.ShopID = shopqueueconfig.ShopID;
            ticket.TicketDate = DateTime.Now;
            ticket.MillisecondsTime = Convert.ToInt64(Math.Floor((ticket.TicketDate.Date - new DateTime(1970, 1, 1)).TotalMilliseconds));
            //ticket.PreNotifyNum = pnn;
            ticket.PeopleNum = request.PeopleNum; //sitInfo.PerCapacity;
            ticket.Mobile = request.Mobile;
            ticket.UserName = request.UserName;
            ticket.MallID = shop.MallID;
            ticket.QueuePlatForm = mallqueueconfig.QueuePlatForm;
            ticket.TicketStatus = TicketStatus.Processing;
            ticket.TicketDisplay = "";
            ticket.TicketType = TicketType.MobileTicket;

            var queueTac = queueFactory.CreateShopQueue(mallqueueconfig.QueuePlatForm);
            var ticketstatus = await queueTac.LineUp(ticket.MillisecondsTime, shopqueueconfig.ThirdPartyShopID, ticket.ShopTicketID, request.Mobile, request.PeopleNum);
            ticket.PartyTicketID = ticketstatus.PartyTicketID;
            if (ticketstatus.QueueSuccess)
            {
                result.Data.IsSuccess = true;
                result.Data.ShopTicketID = ticket.ShopTicketID.ToString();
                ticket.UpdateTime = DateTime.Now;
                await ticketRepo.InsertAsync(ticket);
            }
            else
            {
                result.Data.IsSuccess = false;
                result.Code = CodeEnum.ShopQueueCommErr.GetValue();
                result.Message = ticketstatus.QueueMessage;
            }
            return result;
        }

        /// <summary>
        /// 取消领号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> CancelLineUp(CancelTicketRequest request)
        {
            var result = new ClientApp.Service.ContractModel.ResponseModel<bool>();
            var user = await userRepo.GetAsync(x => x.ID == request.UserID);
            if (user == null || (user != null && user.Status != Enum.Status.Normal))
            {
                result.Code = CodeEnum.UserIsNull.GetValue();
                result.Message = "用户不存在或者冻结";
                return result;
            }
            var shop = await shopRepo.GetAsync(x => x.ID == request.ShopID);
            if (shop == null)
            {
                result.Code = CodeEnum.ShopNotNormal.GetValue();
                result.Message = "不存在相应的商家";
                return result;
            }
            var mallqueueconfig = await mallQueueConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (mallqueueconfig == null)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = CodeEnum.MallQueueCommErr.GetDesc();
                return result;
            }
            if (!mallqueueconfig.IsQueueUp)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = "商场不支持排号";
                return result;
            }

            var shopqueueconfig = await shopQueueConfigRepo.GetAsync(x => x.ShopID == request.ShopID && x.Status == Status.Normal);//开通排号的商户
            if (shopqueueconfig == null)
            {
                result.Code = CodeEnum.ShopQueueCommErr.GetValue();
                result.Message = "商家不支持排号";
                return result;
            }
            Ticket ticModel = await ticketRepo.GetAsync(x => x.ShopTicketID == request.ShopTicketID);
            if (ticModel == null)
            {
                result.Code = CodeEnum.ShopQueueLogicErr.GetValue();
                result.Message = "所取消的票不存在";
                return result;
            }
            else if (ticModel.TicketStatus == TicketStatus.Canceled)
            {
                result.Code = CodeEnum.ShopQueueLogicErr.GetValue();
                result.Message = "这个排号单已经取消了";
                return result;
            }
            else if (ticModel.TicketStatus != TicketStatus.Normal && ticModel.TicketStatus != TicketStatus.Processing && ticModel.TicketStatus != TicketStatus.Yelling)
            {
                result.Code = CodeEnum.ShopQueueLogicErr.GetValue();
                result.Message = "当前状态不能取消排号";
                return result;
            }

            var queueTac = queueFactory.CreateShopQueue(mallqueueconfig.QueuePlatForm);
            var ticketstatus = await queueTac.CancelLineUp(shopqueueconfig.ThirdPartyShopID, ticModel.PartyTicketID);

            if (ticketstatus.QueueSuccess)
            {
                result.Data = true;
                ticModel.TicketStatus = TicketStatus.Canceled;
                ticModel.UpdateTime = DateTime.Now;
                await ticketRepo.FindOneAndUpdateAsync(x => x.ID == ticModel.ID, ticModel);
            }
            else
            {
                result.Data = false;
                result.Code = CodeEnum.ShopQueueCommErr.GetValue();
                result.Message = ticketstatus.QueueMessage;
            }
            return result;
        }

        /// <summary>
        /// 排号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TicketListResponse> GetLineUpList(GetTicketListRequest request)
        {
            var result = new TicketListResponse();
            List<TicketModel> ticketmodellist = new List<TicketModel>();
            var mallqueueconfig = await mallQueueConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (mallqueueconfig == null)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = CodeEnum.MallQueueCommErr.GetDesc();
                return result;
            }
            if (!mallqueueconfig.IsQueueUp)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = "商场不支持排号";
                return result;
            }
            DateTime minValue = new DateTime(1970, 1, 1);
            long lMillisecondsTime = Convert.ToInt64(Math.Floor((DateTime.Now.Date - minValue).TotalMilliseconds));
            var ticketList = await ticketRepo.GetList(request.MallID, request.UserID, lMillisecondsTime, TicketStatus.Canceled, request.PageIndex, request.PageSize);

            if (ticketList != null)
            {
                var queueTac = queueFactory.CreateShopQueue(mallqueueconfig.QueuePlatForm);
                var ticketDModelList = await queueTac.GetUserQueue(ticketList);
                if (ticketDModelList != null && ticketDModelList.Count > 0)
                {
                    foreach (var ticketDModel in ticketDModelList)
                    {
                        var shop = await shopRepo.GetAsync(ticketDModel.ShopID);
                        ticketmodellist.Add(new TicketModel
                        {
                            ShopName = shop != null && shop.Name != null ? shop.Name : "",

                            MallID = ticketDModel.MallID,//商场id
                            ShopID = ticketDModel.ShopID,//商户id
                            TicketDisplay = ticketDModel.TicketDisplay,//票号
                            TicketStatus = ticketDModel.TicketStatus,//票据状态(用户已取消|-1，过号未到达|0，已领号|1，用户已到达|2)
                            ShopTicketID = ticketDModel.ShopTicketID.ToString(),//商户端票据id
                            SitType = ticketDModel.SitType,
                            UserName = ticketDModel.UserName,//排号人姓名
                            Mobile = ticketDModel.Mobile,//手机号
                            CurrentTicketDisplayNum = ticketDModel.CurrentTicketDisplayNum,//当前叫号
                            WaitCount = ticketDModel.WaitCount,
                            YesTicketMinute = ticketDModel.YesTicketMinute,
                            TicketDate = ticketDModel.TicketDate,
                            NoTicketMinute = ticketDModel.NoTicketMinute,
                            PeopleNum = ticketDModel.PeopleNum,//人数
                            UpdateTime = ticketDModel.UpdateTime
                        });
                    }
                }
            }

            result.Data = ticketmodellist;
            return result;
        }

        /// <summary>
        /// 排号详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TicketDetailResponse> GetLineUpDetail(GetTicketDetailRequest request)
        {
            var result = new TicketDetailResponse();
            TicketModel model = new TicketModel();
            var shop = await shopRepo.GetAsync(x => x.ID == request.ShopID);
            if (shop == null)
            {
                result.Code = CodeEnum.ShopNotNormal.GetValue();
                result.Message = "不存在相应的商家";
                return result;
            }
            var mallqueueconfig = await mallQueueConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (mallqueueconfig == null)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = CodeEnum.MallQueueCommErr.GetDesc();
                return result;
            }
            if (!mallqueueconfig.IsQueueUp)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = "商场不支持排号";
                return result;
            }

            var shopqueueconfig = await shopQueueConfigRepo.GetAsync(x => x.ShopID == request.ShopID && x.Status == Status.Normal);//开通排号的商户
            if (shopqueueconfig == null)
            {
                result.Code = CodeEnum.ShopQueueCommErr.GetValue();
                result.Message = "商家不支持排号";
                return result;
            }
            long ShopTicketID = 0;
            if (string.IsNullOrEmpty(request.ShopTicketID) || !long.TryParse(request.ShopTicketID, out ShopTicketID))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var ticket = await ticketRepo.Get(ShopTicketID, request.ShopID);
            if (ticket == null)
            {
                result.Code = CodeEnum.TicketNotExist.GetValue();
                result.Message = CodeEnum.TicketNotExist.GetDesc();
                return result;
            }
            List<Ticket> ticketlist = new List<Ticket> { ticket };
            var queueTac = queueFactory.CreateShopQueue(mallqueueconfig.QueuePlatForm);
            var ticketDModelList = await queueTac.GetUserQueue(ticketlist);

            if (ticketDModelList != null && ticketDModelList.Count > 0)
            {
                var ticketDModel = ticketDModelList[0];
                var _shop = await shopRepo.GetAsync(ticketDModel.ShopID);

                model.ShopName = _shop != null && _shop.Name != null ? _shop.Name : "";

                model.MallID = ticketDModel.MallID;//商场id
                model.ShopID = ticketDModel.ShopID;//商户id
                model.TicketDisplay = ticketDModel.TicketDisplay;//票号
                model.TicketStatus = ticketDModel.TicketStatus;//票据状态(用户已取消|-1，过号未到达|0，已领号|1，用户已到达|2)
                model.ShopTicketID = ticketDModel.ShopTicketID.ToString();//商户端票据id
                model.SitType = ticketDModel.SitType;
                model.UserName = ticketDModel.UserName;//排号人姓名
                model.Mobile = ticketDModel.Mobile;//手机号
                model.CurrentTicketDisplayNum = ticketDModel.CurrentTicketDisplayNum;//当前叫号
                model.WaitCount = ticketDModel.WaitCount;
                model.YesTicketMinute = ticketDModel.YesTicketMinute;
                model.TicketDate = ticketDModel.TicketDate;
                model.NoTicketMinute = ticketDModel.NoTicketMinute;
                model.PeopleNum = ticketDModel.PeopleNum;//人数
                model.UpdateTime = ticketDModel.UpdateTime;
            }
            result.Data = model;
            return result;
        }

        /// <summary>
        /// 商户排号情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallQueueStatusModelResponse> GetLineStatusBatch(long mallID, List<long> lids)
        {
            var result = new MallQueueStatusModelResponse();
            result.Data = new MallQueueStatusModel();

            result.Data.MallID = mallID;
            var mallqueueconfig = await mallQueueConfigRepo.GetAsync(x => x.MallID == mallID);
            if (mallqueueconfig == null)
            {
                result.Code = CodeEnum.MallQueueCommErr.GetValue();
                result.Message = CodeEnum.MallQueueCommErr.GetDesc();
                return result;
            }

            if (!mallqueueconfig.IsQueueUp)
            {
                result.Data.IsQueue = false;
                return result;
            }

            var shopQueueStatusList = new List<ShopQueueStatusModel>();

            var queueTac = queueFactory.CreateShopQueue(mallqueueconfig.QueuePlatForm);

            Dictionary<string, long> shopdic = new Dictionary<string, long>();
            var shopqueueconfiglist = await shopQueueConfigRepo.GetListAsync(x => lids.Contains(x.ShopID) && x.Status == Status.Normal);//开通排号的商户
            if (shopqueueconfiglist != null && shopqueueconfiglist.Count > 0)
            {
                foreach (var item in shopqueueconfiglist)
                {
                    shopdic.Add(item.ThirdPartyShopID, item.ShopID);
                }
            }
            else
            {
                result.Data.IsQueue = true;
                return result;
            }
            var shopstatusList = await queueTac.GetShopQueue(shopdic);
            if (shopstatusList != null && shopstatusList.Count > 0)
            {
                foreach (var item in shopstatusList)
                {
                    var sqsm = new ShopQueueStatusModel();
                    sqsm.ShopID = item.ShopID;
                    sqsm.ShopQueueStatus = item.ShopQueueStatus;
                    sqsm.SeatModelList = new List<SeatModel>();
                    if (item.SeatDModelList != null && item.SeatDModelList.Count > 0)
                    {
                        foreach (var entity in item.SeatDModelList)
                        {
                            sqsm.SeatModelList.Add(new SeatModel
                            {
                                SeatName = entity.SeatName,
                                PersonNum = entity.PersonNum,
                                WaitNum = entity.WaitNum,
                                CurrentNum = entity.CurrentNum
                            });
                        }
                    }
                    shopQueueStatusList.Add(sqsm);
                }
            }
            else
            {
                foreach (var item in shopqueueconfiglist)
                {
                    var sqsm = new ShopQueueStatusModel();
                    sqsm.ShopID = item.ShopID;
                    sqsm.ShopQueueStatus = ShopQueueStatus.OffLineQueue;
                    shopQueueStatusList.Add(sqsm);
                }
            }
            result.Data.IsQueue = true;
            result.Data.ShopQueueStatusList = shopQueueStatusList;
            return result;
        }

        /// <summary>  
        /// 根据GUID获取19位的唯一数字序列(并发 )
        /// </summary>  
        /// <returns></returns>  
        private static long GuidToLongID()
        {
            byte[] buffer = Guid.NewGuid().ToByteArray();
            return BitConverter.ToInt64(buffer, 0);
        }

    }
}
