using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.Park.Service.Repository;
using Mc.Park.Service.ContractModel;
using Mc.Park.Entity;

namespace Mc.Park.Service
{
    public class YDBonusService : BasicParkService
    {
        
        private YDBonusCofingRepo ydBonusCofingRepo = RepositoryContainer.Resolve<YDBonusCofingRepo>();
        private YDBounsDiscountUseInfoRepo ydBounsDiscountUseInfoRepo = RepositoryContainer.Resolve<YDBounsDiscountUseInfoRepo>();

        /// <summary>
        /// 获取优惠规则配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<YDBonusGetRightSetResponse> GetConfigInfo(long mallID)
        {
            Park.Service.ContractModel.YDBonusGetRightSetResponse result = new Park.Service.ContractModel.YDBonusGetRightSetResponse();
            result.Data = new ContractModel.YDBonusSetModel();

            try
            {
                var entity = await ydBonusCofingRepo.GetAsync(x => x.MallID == mallID);
                if (entity == null)
                {
                    result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                    result.Message = Mall.Code.CodeEnum.Fail.GetDesc() + "：优惠规则配置不存在";
                    return result;
                }
                string mallName = string.Empty;
                string mallLogo = string.Empty;
                string mallTel = string.Empty;
                var mall = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetMallInfoAsync(new Common.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = mallID
                });
                if (mall.Code == 1 && mall.Data != null)
                {
                    mallName = mall.Data.Name;
                    mallLogo = mall.Data.Logo;
                }
                var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
                if (parkList?.Count > 0)
                {
                    var firstPark = parkList.FirstOrDefault(x => x.Tel.Length > 0);
                    if (firstPark != null)
                    {
                        mallTel = firstPark.Tel;
                    }
                }
                result.Data.ChannelSource = entity.ChannelSource;
                result.Data.PartnerId = entity.PartnerId;
                result.Data.MallID = entity.MallID;
                result.Data.MallLogo = mallLogo;
                result.Data.MallName = mallName;
                result.Data.MallTel = mallTel;
                result.Data.Title = entity.Title;
                result.Data.RuleContent = entity.RuleContent;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }


        /// <summary>
        /// 获取积分记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<YDBonusGetUseListResponse> GetUseList(long mallID, long uid)
        {
            YDBonusGetUseListResponse result = new YDBonusGetUseListResponse();
            var entity = await ydBonusCofingRepo.GetAsync(x => x.MallID == mallID);
            if (entity == null)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = Mall.Code.CodeEnum.Fail.GetDesc() + "：优惠规则配置不存在";
                return result;
            }
            var list = await ydBounsDiscountUseInfoRepo.GetMemerRightList(mallID, uid);
            if (list?.Count > 0)
            {
                result.Data = new List<YDBonusUseInfoModel>();
                list.ForEach(item =>
                {
                    result.Data.Add(new YDBonusUseInfoModel()
                    {
                        Amount = item.Amount,
                        Bonus = item.CYBonus,
                        Status = item.Status,
                        ExchageTime = item.ExchangeTime.HasValue ? item.ExchangeTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                });
            }

            return result;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<YDBonusGetResultResponse> GetResult(long mallID, long uid, string reqUnix)
        {
            YDBonusGetResultResponse result = new YDBonusGetResultResponse();
            var item = await ydBounsDiscountUseInfoRepo.GetMemerRight(mallID, uid, reqUnix);
            if (item != null)
            {
                result.Data = new YDBonusUseInfoModel()
                {
                    Amount = item.Amount,
                    Bonus = item.CYBonus,
                    Status = item.Status,
                    ExchangeResult = item.ExchangeResult
                };
            }
            return result;
        }

        /// <summary>
        /// 120移动积分1元
        /// </summary>
        /// <param name="resquest"></param>
        /// <returns></returns>
        public async Task<YiDongResponseModel> SendCoupon(YDBonusNotifyResquest request)
        {
            YiDongResponseModel result = new YiDongResponseModel();


            try
            {
                #region 检查是否为重复已处理订单
                if (string.IsNullOrWhiteSpace(request.orderId))
                {
                    result.ResultCode = "404";
                    result.Message = "orderId必须";
                    return result;
                }
                else
                {
                    var hasLog = await ydBounsDiscountUseInfoRepo.ExistsAsync(x => x.OrderId == request.orderId);
                    if (hasLog)
                    {
                        result.ResultCode = "9999";
                        result.Message = "重复通知";
                        return result;
                    }
                }
                #endregion

                int point = 0;
                if (string.IsNullOrWhiteSpace(request.productList))
                {
                    result.ResultCode = "404";
                    result.Message = "productList为空";
                    return result;
                }
                else
                {
                    var productList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<YDBounsProduct>>(request.productList);
                    if (productList?.Count > 0)
                    {
                       var tempPoint = productList.Select(x => x.points).ToList();
                        tempPoint.ForEach(item =>
                        {
                            int.TryParse(item, out int curTempPoint);
                            point += curTempPoint;
                        });
                    }
                    else
                    {
                        result.ResultCode = "404";
                        result.Message = "productList为空!";
                        return result;
                    }
                }
                if (string.IsNullOrWhiteSpace(request.filedMsg))
                {
                    result.ResultCode = "404";
                    result.Message = "filedMsg为空!";
                    return result;
                }
                var filedMsg = System.Web.HttpUtility.UrlDecode(request.filedMsg);
                var paramGet = filedMsg.Split('|');
                long mallID = 0;
                long uid = 0;
                string reqUnix = string.Empty;
                if (paramGet.Length > 1)
                {
                    long.TryParse(paramGet[0], out mallID);
                    long.TryParse(paramGet[1], out uid);
                    if (paramGet.Length > 2)
                    {
                        reqUnix = paramGet[2];
                    }
                }
                if (mallID == 0 || uid == 0)
                {
                    result.ResultCode = "404";
                    result.Message = "mallid,uid有误";
                    return result;
                }
                #region 查询会员
                string Mobile = string.Empty;
                try
                {
                    var user = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = mallID, UID = uid });
                    if (user.Code == 1 && user.Data != null)
                    {
                        Mobile = user.Data.Mobile;
                    }
                }
                catch (Exception ex)
                {
                }
                #endregion
                YDBounsDiscountUseInfo model = new YDBounsDiscountUseInfo();
                model.MallID = mallID;
                model.UID = uid;
                model.Mobile = Mobile;
                model.CYMobile = request.mobile;
                model.CYNo = request.requestId;
                model.OrderId = request.orderId;
                model.CYBonus = point;
                model.Amount = getAmount(point);
                model.ReqUnix = reqUnix;
                model.CreateTime = DateTime.Now;
                model.ExchangeTime = getExchangeTime(request.orderTime);
                model.ExchangeResult = getExchangeResult(request.orderStatus);
                model.Status = getStatus(request.orderStatus);
                model.MCTradeNo = await IncrementedService.GetInstance.GetOutOrderTradeNo(mallID);
                await ydBounsDiscountUseInfoRepo.InsertAsync(model);
            }
            catch(Exception ex)
            {
                result.ResultCode = "500";
                result.Message = ex.Message;
            }

            return result;
        }

        private int getAmount(int point)
        {
            var amount = Math.Ceiling(((decimal)point / 216) * 100);
            return int.Parse(amount.ToString());
        }

        private DateTime getExchangeTime(string time)
        {
            DateTime.TryParseExact(time, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dateTime);
            return dateTime;
        }

        private string getExchangeResult(string status)
        {
            return status;
        }

        private int getStatus(string status)
        {
            int statusRes = 0;
            switch (status)
            {
                case "01":
                    statusRes = 1;
                    break;
            }
            return statusRes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task<string> GetSecret(long mallID)
        {
            var entity = await (new YDBonusCofingRepo()).GetAsync(x => x.MallID == mallID);
            if (entity != null && !string.IsNullOrWhiteSpace(entity.PartnerSecret))
            {
                return entity.PartnerSecret;
            }
            return "";
        }
    }
}
