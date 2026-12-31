using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Service.Code;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CouponCenter.Enum;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository.CDGHTD;
using Mc.Custom.ClientApp.Repository.FYZHLS;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.CDGHTD;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using Mc.Custom.Entity.CDGHTD;
using Mc.Custom.Enum.CDGHTD;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using ThoughtWorks.QRCode.Codec;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 成都港汇天地
    /// </summary>
    public class CDGHTDController : BaseApiController
    {
        private static CDGHTDVisitorRepo _CDGHTDVisitorRepo => RepositoryContainer.Resolve<CDGHTDVisitorRepo>();
        private static string EMPLOYEE_CacheKey = "Custom:CDGHTD:EMPLOYEEList";
        private static CDGHTDManageSongOrderRepo _ManageSongOrderRepo => RepositoryContainer.Resolve<CDGHTDManageSongOrderRepo>();
        private static CDGHTDSongConfigRepo _songConfigRepo => RepositoryContainer.Resolve<CDGHTDSongConfigRepo>();
        private static CDGHTDPlaySongRecordRepo _playSongRecordRepo => RepositoryContainer.Resolve<CDGHTDPlaySongRecordRepo>();




        #region 访客系统
        #endregion
        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tuple<int, string>> Regist(CDGHTDVisitorRequest request)
        {
            //TODO
            //1.访客，保存数据，调用接口返回二维码,再次进来重新注册
            //2.租客，通过UID查询我的表，1.表中没有，增加人员到访客系统 2.表中有，再去查访客系统的人员进行匹配
            var json_obj = new
            {
                employeeName = request.UserName,
                departId = request.DepartId,
                employeeType = "A",
                employeeId = "",
                phone = request.Phone,
                employeeSex = "",
                empAddress = ""
            };
            var args = new List<string> { JsonConvert.SerializeObject(json_obj) };
            var apiResult = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "AddEmply", MallID = request.Mallid, Args = args });
            if (apiResult.Code == 1)
            {
                if (!string.IsNullOrEmpty(apiResult.Data))
                {
                    return new Tuple<int, string>((int)CodeEnum.Success, apiResult.Data);
                }
                else
                    return new Tuple<int, string>((int)CodeEnum.Fail, apiResult.Message);
            }
            return new Tuple<int, string>((int)CodeEnum.Fail, apiResult.Message);
        }
        private async Task<CDGHTDVisitor> SaveVisitor(CDGHTDVisitorRequest request, string sysNo)
        {
            var entity = new CDGHTDVisitor();
            entity.UserName = request.UserName;
            entity.Phone = request.Phone;
            entity.StartTime = request.StartTime;
            entity.VisitorReason = request.VisitorReason;
            entity.PersonType = request.PersonType;
            entity.UID = request.UID;
            entity.SysNo = Convert.ToInt32(sysNo);
            entity.VisitQrCode = request.VisitQrCode;
            entity.Avatar = request.Avatar;
            entity.MallID = request.Mallid;
            entity.CreateTime = DateTime.Now;
            entity.DepartId = request.DepartId;
            entity.DepartName = request.DepartName;
            await _CDGHTDVisitorRepo.InsertAsync(entity);
            return entity;
        }
        /// <summary>
        /// 注册访客
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> RegistVisitor(CDGHTDVisitorRequest request)
        {
            request.UID = UID;
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.Mallid, UID = request.UID });
            if (resUser.Code != 1)
                return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = resUser.Message };
            //var res = await Regist(request);
            //if (res.Item1 != 1)
            //    return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = res.Item2 };

            var employeeList = await GetEmployeeList(request.DepartId, request.Mallid);
            if (employeeList.Item1 != 1)
                return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Data = "查询人员失败" };
            var mall = employeeList.Item2.Where(e => e.EmployeeName == "猫酷").FirstOrDefault();
            if (mall == null)
                return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Data = "查询不到猫酷人员" };
            var tupelResult = await GetVisitorQrCode(request, mall.SysNo);
            string base64Str = "";
            if (tupelResult.Item1 != 1)
                return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = tupelResult.Item2 };
            var stream = EncoderQRCode(tupelResult.Item2);
            base64Str = Convert.ToBase64String(stream.ToArray());
            request.VisitQrCode = tupelResult.Item2;
            var entity = await SaveVisitor(request, mall.SysNo.ToString());
            await GetEmployeeList(entity.DepartId, request.Mallid, true);
            return new ResponseModel<string> { Code = (int)CodeEnum.Success, Data = base64Str };
        }
        private byte[] strToToHexByte(string hexString)
        {
            //return result;

            hexString = hexString.ToLower();
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
            {
                var tempBytes = byte.Parse(hexString.Substring(2 * i, 2), System.Globalization.NumberStyles.HexNumber);
                returnBytes[i] = tempBytes;
            }
            return returnBytes;
        }
        private MemoryStream EncoderQRCode(string content)
        {
            QRCodeEncoder qrCodeEncoder = new QRCodeEncoder();
            qrCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
            qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
            qrCodeEncoder.QRCodeVersion = 7;
            qrCodeEncoder.QRCodeScale = 3;
            qrCodeEncoder.QRCodeBackgroundColor = Color.White;
            qrCodeEncoder.QRCodeForegroundColor = Color.Black;
            var str = content;
            bool[][] array = qrCodeEncoder.calQrcode(strToToHexByte(str));
            SolidBrush solidBrush = new SolidBrush(qrCodeEncoder.QRCodeBackgroundColor);
            Bitmap image = new Bitmap(array.Length * qrCodeEncoder.QRCodeScale + 1, array.Length * qrCodeEncoder.QRCodeScale + 1);
            Graphics graphics = Graphics.FromImage(image);
            graphics.FillRectangle(solidBrush, new Rectangle(0, 0, image.Width, image.Height));
            solidBrush.Color = qrCodeEncoder.QRCodeForegroundColor;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array.Length; j++)
                {
                    if (array[j][i])
                    {
                        graphics.FillRectangle(solidBrush, j * qrCodeEncoder.QRCodeScale, i * qrCodeEncoder.QRCodeScale, qrCodeEncoder.QRCodeScale, qrCodeEncoder.QRCodeScale);
                    }
                }
            }
            MemoryStream stream = new MemoryStream();
            image.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream;
        }

        public async Task<Tuple<int, string>> GetVisitorQrCode(CDGHTDVisitorRequest request, int sysNo)
        {
            var obj = new
            {
                visitorName = request.UserName,
                sex = 1,
                visitorCertPath = "",
                visitorPhotoPath = "",
                certType = 1,
                certNum = "",
                address = "",
                phone = request.Phone,
                carNum = "",
                company = request.DepartName,
                visitReason = 1,
                visitReasonName = request.VisitorReason.GetDesc(),
                visitPopulation = 1,
                mark = "",
                sysNo = sysNo,////被访人编号
                visitorType = 1,
                visitorTypeName = request.VisitorReason.GetDesc()
            };
            var args = new List<string> { JsonConvert.SerializeObject(obj) };
            var apiResult = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "GetVisitorQrCode", MallID = request.Mallid, Args = args });
            return new Tuple<int, string>(apiResult.Code, apiResult.Data);
        }
        //private MemoryStream CreateQr(string content)
        //{

        //}

        /// <summary>
        /// 租户登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> RegistTenant(CDGHTDVisitorRequest request)
        {
            var registResult = await Regist(request);
            if (registResult.Item1 != 1)
                return new ResponseModel<string> { Code = registResult.Item1, Message = registResult.Item2 };
            else
            {

                var res = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.Mallid, UID = request.UID });
                if (res.Code == 1)
                {
                    request.Avatar = res.Data.Avatar;
                    var entity = await SaveVisitor(request, registResult.Item2);
                    await GetEmployeeList(entity.DepartId, request.Mallid, true);
                    return new ResponseModel<string> { Data = JsonConvert.SerializeObject(entity) };
                }
                else
                    return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = res.Message };
            }
        }
        /// <summary>
        /// 检查租户是否注册过
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> CheckTenantExist(CDGHTDVisitorRequest request)
        {
            request.UID = UID;
            var sort = CDGHTDVisitorRepo.Sort.Descending(d => d.CreateTime);
            var filter = CDGHTDVisitorRepo.Filter.Where(d => d.UID == request.UID && d.PersonType == PersonType.Tenant);
            var user = await _CDGHTDVisitorRepo.GetAsync(filter, sort: sort);
            if (user == null)
                return new ResponseModel<string> { Code = (int)CodeEnum.Success };
            else
            {
                var pageTupleList = await GetEmployeeList(user.DepartId, user.MallID);
                if (pageTupleList.Item1 == 1 && pageTupleList.Item2.Count > 0)
                {
                    var resultTupleStaus = CheckEmployeeStatus(pageTupleList.Item2, user.SysNo);
                    return new ResponseModel<string> { Code = resultTupleStaus.Item1, Data = JsonConvert.SerializeObject(user), Message = resultTupleStaus.Item2 };
                }
                else
                {
                    return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = pageTupleList.Item3 };
                }
            }

        }
        /// <summary>
        /// 历史记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<CDGHTDVisitorModel>>> GetRecordHistory(CDGHTDVisitorPageRequest request)
        {
            var sort = CDGHTDVisitorRepo.Sort.Descending(d => d.CreateTime);
            var filter = CDGHTDVisitorRepo.Filter.Where(d => d.MallID == request.Mallid && d.UID == UID);
            var list = await _CDGHTDVisitorRepo.GetListAsync(filter, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var models = Mc.Util.ModelConverter.ConvertObject<List<CDGHTDVisitor>, List<CDGHTDVisitorModel>>(list);
            return new ResponseModel<List<CDGHTDVisitorModel>> { Code = (int)CodeEnum.Success, Data = models };

        }
        /// <summary>
        /// 通过ID 去查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetRecordDetail(CDGHTDVisitorRequest request)
        {
            var sort = CDGHTDVisitorRepo.Sort.Descending(d => d.CreateTime);
            var filter = CDGHTDVisitorRepo.Filter.Where(d => d.ID == request.ID);
            var visitor = await _CDGHTDVisitorRepo.GetAsync(filter, sort: sort);
            if (visitor == null)
                return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = "visitor was not found" };
            if (visitor.PersonType == PersonType.Visitor)
            {
                var stream = EncoderQRCode(visitor.VisitQrCode);
                string base64Str = Convert.ToBase64String(stream.ToArray());
                return new ResponseModel<string> { Code = 5, Data = base64Str };
            }
            else
            {
                //表中有，再去查访客系统的人员进行匹配
                var pageTupleList = await GetEmployeeList(visitor.DepartId, visitor.MallID);
                if (pageTupleList.Item1 == 1 && pageTupleList.Item2.Count > 0)
                {
                    var resultTupleStaus = CheckEmployeeStatus(pageTupleList.Item2, visitor.SysNo);
                    return new ResponseModel<string> { Code = resultTupleStaus.Item1, Data = JsonConvert.SerializeObject(visitor), Message = resultTupleStaus.Item2 };
                }
                else
                {
                    return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = "GetEmployeeList fail" };
                }
            }

        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<CDGHTDVisitorModel>> GetVisitorInfo(CDGHTDVisitorRequest request)
        {
            var sort = CDGHTDVisitorRepo.Sort.Descending(d => d.CreateTime);
            var filter = CDGHTDVisitorRepo.Filter.Where(d => d.UID == UID && d.MallID == request.Mallid);
            var data = await _CDGHTDVisitorRepo.GetAsync(filter, sort: sort);
            var map = Mc.Util.ModelConverter.ConvertObject<CDGHTDVisitor, CDGHTDVisitorModel>(data);
            return new ResponseModel<CDGHTDVisitorModel> { Data = map };
        }

        private Tuple<int, string> CheckEmployeeStatus(List<EmployeeJsonModel> employees, int sysNo)
        {
            if (employees == null || employees.Count == 0)
                return new Tuple<int, string>((int)CodeEnum.Fail, "EmployeeList is null");
            else
            {
                var employee = employees.Where(e => e.SysNo == sysNo).FirstOrDefault();
                if (employee == null)
                    return new Tuple<int, string>((int)CodeEnum.Fail, "employee was not found");
                else if (employee.IsDelete)
                    return new Tuple<int, string>(2, "employee deleted");
                else if (employee.Invalidate <= DateTime.Now)
                    return new Tuple<int, string>(3, "employee Invalidate");
                else
                    return new Tuple<int, string>((int)CodeEnum.Success, string.Empty);
            }

        }

        private string GetEmployeeCacheKey(int departId)
        {
            return EMPLOYEE_CacheKey + ":" + departId;
        }

        private async Task<Tuple<int, List<EmployeeJsonModel>, string>> GetEmployeeList(int departId, long mallId, bool isUpdateCache = false)
        {
            var curPage = 1;
            List<EmployeeJsonModel> employeeList = null;
            if (isUpdateCache)
                await RedisServiceClient.CacheInstance.RemoveAsync(GetEmployeeCacheKey(departId));
            else
            {
                employeeList = await RedisServiceClient.CacheInstance.GetAsync<List<EmployeeJsonModel>>(GetEmployeeCacheKey(departId));
                if (employeeList != null)
                    return new Tuple<int, List<EmployeeJsonModel>, string>(1, employeeList, string.Empty);
            }
            employeeList = new List<EmployeeJsonModel>();
            //只循环1次取第一页数据
            do
            {
                var obj = new
                {
                    curPage = curPage,
                    pageSize = 10000,
                    departId = departId
                };
                var args = new List<string> { JsonConvert.SerializeObject(obj) };
                var apiResult = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "GetEmployeeList", MallID = mallId, Args = args });
                if (apiResult.Code == 1)
                {
                    if (!string.IsNullOrEmpty(apiResult.Data))
                    {
                        var pageList = JsonConvert.DeserializeObject<List<EmployeeJsonModel>>(apiResult.Data);
                        if (pageList != null && pageList.Count > 0)
                        {
                            employeeList.AddRange(pageList);
                            //curPage++;
                            await RedisServiceClient.CacheInstance.SetAsync(GetEmployeeCacheKey(departId), employeeList, TimeSpan.FromMinutes(30));
                            return new Tuple<int, List<EmployeeJsonModel>, string>(apiResult.Code, employeeList, string.Empty);
                        }
                        //else
                        //{
                        //}

                    }
                    else
                        return new Tuple<int, List<EmployeeJsonModel>, string>(apiResult.Code, employeeList, apiResult.Message);
                }
                else
                    return new Tuple<int, List<EmployeeJsonModel>, string>((int)CodeEnum.Fail, employeeList, apiResult.Message);
                //Thread.Sleep(1000);
            } while (false);
            return new Tuple<int, List<EmployeeJsonModel>, string>((int)CodeEnum.Success, employeeList, string.Empty);

        }

        //TODO:获取拜访公司数据
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<DepartModel>>> GetCompanyPageList(CDGHTDVisitorPageRequest request)
        {
            request.PageSize = 1000;
            var obj = new
            {
                curPage = request.PageIndex,
                pageSize = request.PageSize
            };
            var args = new List<string> { JsonConvert.SerializeObject(obj) };
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "QueryDepart", MallID = request.Mallid, Args = args });
            if (res.Code == 1)
            {
                if (!string.IsNullOrEmpty(res.Data))
                {
                    var listPart = JsonConvert.DeserializeObject<List<DepartJsonModel>>(res.Data);
                    if (listPart != null)
                    {
                        var departModels = listPart.Select(d => new DepartModel { DepartId = d.DepartId, DepartName = d.Name }).ToList();
                        return new ResponseModel<List<DepartModel>> { Code = (int)CodeEnum.Success, Data = departModels };
                    }
                }
            }
            return new ResponseModel<List<DepartModel>>();
        }
        //TODO：访客注册，调用接口返回二维码
        //TODO：访客再次访问，跳转我是访客页面
        //TODO: 租客注册？？
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> SendValidCode(CDGHTDVisitorRequest request)
        {

            if (string.IsNullOrEmpty(request.Phone))
                return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = "phone required" };
            var sendSMSCodeReq = new ClientUser.Service.ContractModel.SendSMSCodeRequest() { MallID = request.Mallid, Mobile = request.Phone, SMSType = SMSType.Register, Scene = MobileType.Register };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != 1)
            {
                return new ResponseModel<string> { Code = sendSMSCodeRes.Code, Message = sendSMSCodeRes.Message };
            }
            return new ResponseModel<string> { Code = (int)CodeEnum.Fail, Message = sendSMSCodeRes.Message };
        }

        #region 音乐喷泉系统
        /// <summary>
        /// 用户的点播歌曲列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<CDGHTDManageSongModel>> GetMySongs(CDGHTDManageSongOrderRequest request)
        {
            var manageSong = new CDGHTDManageSongModel();
            var config = await _songConfigRepo.GetAsync(s => s.MallID == request.Mallid);
            if (config == null)
                return new ResponseModel<CDGHTDManageSongModel> { Code = (int)ClientCode.Fail, Message = "请进行全局配置" };
            manageSong.Config = new CDGHTDSongConfigModel { ConfigStartTime = config.StartTime, ConfigEndTime = config.EndTime };
            //GetMyCouponListAsync  获取券列表
            var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam
            {
                MallID = request.Mallid,
                UserID = UID,
                PageSize = 200,
            });
            if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                return new ResponseModel<CDGHTDManageSongModel> { Code = (int)ClientCode.Fail, Message = "获取券列表失败" };
            if (couponRes.Data == null)
                return new ResponseModel<CDGHTDManageSongModel> { Data = manageSong };
            var couponIDList = couponRes.Data.Select(c => c.RuleNo).ToList();
            if (couponIDList == null)
                return new ResponseModel<CDGHTDManageSongModel> { Data = manageSong };
            var songOrders = await _ManageSongOrderRepo.GetListAsync(d => couponIDList.Contains(d.CouponRuleNo) && d.IsDel == false && d.SongStatus == 1);
            if (songOrders == null)
                return new ResponseModel<CDGHTDManageSongModel> { Data = manageSong };
            var songOrderCouponIDs = songOrders.Select(d => d.CouponRuleNo).ToList();
            var couponResData = couponRes.Data.Where(d => songOrderCouponIDs.Contains(d.RuleNo)).ToList();
            var listModel = new List<CDGHTDManageSongOrderModel>();
            foreach (var item in couponResData)
            {
                var songOrder = songOrders.Where(s => s.CouponRuleNo == item.RuleNo).FirstOrDefault();
                var model = new CDGHTDManageSongOrderModel();
                model.VCode = item.VCode;
                model.CouponID = item.CouponID;
                model.CouponName = item.Name;
                model.CouponRuleNo = item.RuleNo;
                model.SongID = songOrder.SongID;
                model.SongStatus = songOrder.SongStatus;
                model.SongTitle = songOrder.SongTitle;
                model.ID = songOrder.ID;
                model.UseCouponState = (int)item.UseState;
                listModel.Add(model);
            }
            var songList = new List<CDGHTDManageSongOrderModel>();
            songList.AddRange(listModel.Where(d => d.UseCouponState == 3));
            songList.AddRange(listModel.Where(d => d.UseCouponState == 1));
            songList.AddRange(listModel.Where(d => d.UseCouponState == 2));
            songList.AddRange(listModel.Where(d => d.UseCouponState != 3 && d.UseCouponState != 2 && d.UseCouponState != 1));
            manageSong.SongOrders = songList;
            return new ResponseModel<CDGHTDManageSongModel> { Code = (int)ClientCode.Success, Data = manageSong };
        }


        /// <summary>
        /// 点播下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> Order(CDGHTDManageSongOrderRequest request)
        {
            var config = await _songConfigRepo.GetAsync(d => d.MallID == request.Mallid);
            if (config != null)
            {
                var zoreTime = DateTime.Now.Date;
                var todayFinishTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                var totalCount = await _playSongRecordRepo.CountAsync(d => d.CreateTime >= zoreTime && d.PlayStatus == 1 && d.CreateTime <= todayFinishTime);
                if (totalCount >= config.PerDayLimit && config.PerDayLimit != 0)
                    return new ResponseModel<string> { Code = (int)ClientCode.Fail, Message = "单日点歌已达上限" };
                var personOrder = await _playSongRecordRepo.CountAsync(d => d.CreateTime >= zoreTime && d.PlayStatus == 1 && d.CreateTime <= todayFinishTime && d.UserID == UID);
                if (personOrder >= config.PerPersonPerDayLimit && config.PerPersonPerDayLimit != 0)
                    return new ResponseModel<string> { Code = (int)ClientCode.Fail, Message = "您今日点歌已达上限" };
            }
            //UseSync 券核销
            string orderNo = $"g{DateTime.Now.ToString("yyyyMMddHHmmssfff")}{new Random().Next(100000, 1000000).ToString()}";
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.Mallid, UID = UID });
            var mall = await ClientUser.Service.Client.APIClient.GetInstance.GetMallAsync(new MallGetRequest { ID = request.Mallid });
            var useCouponParam = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam();
            useCouponParam.MallID = request.Mallid;
            useCouponParam.MallName = mall.Data.Name;
            useCouponParam.ChangeChannel = CouponChangeChannelV2.MusicalFountain;
            useCouponParam.ChangePlatform = CouponChangePlatformV2.Web;
            useCouponParam.UseInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
            useCouponParam.UseInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input { VCode = request.VCode });
            useCouponParam.OrderNo = orderNo;
            useCouponParam.OperatorID = UID;
            useCouponParam.OperatorName = userRes.Data.NickName;
            var resUse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(useCouponParam);
            var isUseSuccess = false;
            if (resUse.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var firstE = resUse.Data.UseInfoList.FirstOrDefault();
                if (firstE.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    return new ResponseModel<string> { Code = (int)ClientCode.Fail, Message = firstE.CodeMsg };
                isUseSuccess = true;
            }
            else
                return new ResponseModel<string> { Code = (int)ClientCode.Fail, Message = resUse.Message };
            var isCancel = false;
            List<string> args = new List<string>();
            args.Add(request.SongID.ToString());
            args.Add(orderNo);
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "CreateOrder", MallID = request.Mallid, Args = args });
            string msg = string.Empty;
            int code = 1;
            if (res.Code == 1)
            {
                //isCancel = true;
                //code = res.Code;
                //msg = "call 3rd interface failed";
                var songCode = Convert.ToInt32(res.Data);
                if (songCode == 1)
                {
                    code = songCode;
                    msg = "下单成功";
                }
                //await SaveCDGHTDPlaySongRecord(UID, request, 1, "下单成功");
                else if (songCode == 2)
                {
                    code = 222;
                    msg = "非点播时段—不进行歌曲播送";
                    isCancel = true;
                }
                //await SaveCDGHTDPlaySongRecord(UID, request, 222, "不在点播时间段");
                else if (songCode == 3)
                {
                    code = 333;
                    msg = "系统维护中—请稍候重试/点播";
                    isCancel = true;
                }
                //await SaveCDGHTDPlaySongRecord(UID, request, 333, "系统维护");
            }
            else
            {
                isCancel = true;
                msg = "call 3rd interface failed";
                code = res.Code;
            }
            string couponMsg = string.Empty;
            if (isCancel && isUseSuccess)
            {
                var param = new CancelVerifiParam();
                param.IsAllowCouponConfig = false;
                param.CouponInfoList = new List<CouponInfo_CancelVerifiParam>
                {
                    new CouponInfo_CancelVerifiParam { MallID=request.Mallid,VCode=request.VCode},
                };
                param.ChangeChannel = CouponChangeChannelV2.MusicalFountain;
                param.ChangePlatform = CouponChangePlatformV2.Web;
                param.ChangePeople = userRes.Data.NickName;
                param.ChangePeopleID = userRes.Data.ID;
                var cancelUse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(param);
                couponMsg = cancelUse.Message;
                //if (cancelUse.Code != Coupon.API.ClientCode.APIClientCode.Success)
                //    msg += "-" + cancelUse.Message;
                //else
                //{
                //    var cancelE = cancelUse.Data.CouponInfoList.FirstOrDefault();
                //    msg += "-" + cancelE.Msg;
                //}
            }
            //TODO：保存记录
            await SaveCDGHTDPlaySongRecord(UID, request, code, msg + couponMsg, orderNo);
            return new ResponseModel<string> { Code = code, Message = msg };
        }
        private async Task SaveCDGHTDPlaySongRecord(long uid, CDGHTDManageSongOrderRequest request, int playStatus, string resMesssage, string orderNo = "")
        {
            var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.Mallid, UID = UID });
            var cardNumRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { UserID = uid, MallID = request.Mallid });
            var entity = new CDGHTDPlaySongRecord
            {
                SongID = request.SongID,
                SongTitle = request.SongTitle,
                CouponID = request.CouponID,
                CouponName = request.CouponName,
                CouponRuleNo = request.CouponRuleNo,
                VCode = request.VCode,
                UserID = uid,
                PlayStatus = playStatus,
                PlayErrorMessage = resMesssage,
                MallID = request.Mallid,
                CreateTime = DateTime.Now,
                OrderNo = orderNo

            };
            if (userRes.Code == 1)
            {
                entity.UserName = userRes.Data.UserName;
                entity.Phone = userRes.Data.Mobile;
                entity.Creator = userRes.Data.UserName;
            }
            if (cardNumRes.Code == 1)
                entity.MallCardNum = cardNumRes.Data.CardNo;
            await _playSongRecordRepo.InsertAsync(entity);
        }
        /// <summary>
        /// 查询几首歌曲
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<int>> QueryOrder(CDGHTDManageSongOrderRequest request)
        {
            var res = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam { Method = "QueryOrder", MallID = request.Mallid });
            if (res.Code != 1)
                return new ResponseModel<int> { Code = res.Code, Message = "call 3rd interface failed" };
            return new ResponseModel<int> { Code = (int)ClientCode.Success, Data = Convert.ToInt32(res.Data) };
        }
        #endregion
    }
}
