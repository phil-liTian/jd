using Mc.ClientUser.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using RabbitMQ.Client.Framing.Impl;
using System.Collections.Generic;
using System.Text;
using Mc.Mall.Code;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class PlateNoManageExtendController : BaseController
    {

        private static BindCarInfoRepo bindCarInfoRepo = RepositoryContainer.Resolve<BindCarInfoRepo>();
        private static BindCarSettingRepo bindCarSettingRepo = RepositoryContainer.Resolve<BindCarSettingRepo>();
        private static EventUnitRepo eventUnitRepo = RepositoryContainer.Resolve<EventUnitRepo>();

        [CheckPermission(ParkPermission.PlateNoManage)]
        [MallPermission]
        public async Task<ActionResult> PlateNoView()
        {
            ViewBag.placeholder = GetPlaceHolder();
            return View();
        }

        [CheckPermission(ParkPermission.PlateNoManage)]
        public async Task<ActionResult> PlateNoListView(string plateNo, string mobile, string cardNo, bool isDel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var count = await bindCarInfoRepo.GetCount(Identity.MallID, plateNo?.ToUpper(), mobile, cardNo, isDel: isDel);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            ViewBag.plateNoList = await bindCarInfoRepo.GetBindCarInfo(Identity.MallID, plateNo?.ToUpper(), mobile, cardNo, pageIndex, pageSize, isDel);
            return View();
        }

        /// <summary>
        /// 车牌绑定配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.PlateNoManageConfig)]
        [MallPermission]
        public async Task<ActionResult> PlateNoConfig(long mallID)
        {
            var BindCarSettingModel = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
            if (BindCarSettingModel == null)
            {
                //绑车默认为每月添加无限制，车辆绑定数量为2
                ViewBag.BindCarSetting = new Entity.BindCarSetting()
                {
                    MallID = mallID,
                    BindCarNumber = 2,
                    NumberLimited = 0,
                };
            }
            else
            {
                ViewBag.BindCarSetting = BindCarSettingModel;
            }
            return View();
        }

        /// <summary>
        /// 解绑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.PlateNoManage)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> UnBindPlateNo(long mallID, string id, string reason)
        {
            var flag = false;

            try
            {
                //await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.IsDel, true).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.Reason, reason).Set(m => m.UnBindType, 2).Set(m => m.Updator, Identity.CMSUser.Name).Set(m => m.UpdatorID, Identity.CMSUser.ID));
                var entity = await bindCarInfoRepo.GetAsync(id);
                if (entity != null && entity.MallID != mallID) 
                {
                    return Json(new { success = false, err = CommonBLL.GetErrorMallIDRoleText() });
                }
                entity.IsDel = true;
                entity.UpdateTime = DateTime.Now;
                entity.Reason = reason;
                entity.UnBindType = 2;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                await bindCarInfoRepo.UpdateAsync(entity.ID, entity, entity.ToBsonDocument());

                flag = true;

                try
                {
                    await eventUnitRepo.InsertAsync(new EventUnit()
                    {
                        MallID = entity.MallID,
                        UID = entity.UID,
                        PlateNo = entity.PlateNo,
                        Type = EventUnitType.UnbindCar,
                        HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            CardNo = entity.CardNo,
                            Mobile = entity.Mobile,
                            Name = entity.UserName,
                            UnbindTime = DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"),
                            Type = "2",
                            Reason = reason,
                            AuthApplyId = entity.AuthApplyId
                        })
                    });
                }
                catch { }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        [CheckPermission(ParkPermission.PlateNoManageConfig)]
        [HttpPost]
        public async Task<ActionResult> PlateNoConfigEdit(long mallID, int bindCarNumber = 1, int numberLimited = 1)
        {
            var flag = false;

            try
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }

                if (CheckLoginUtil.IsHasPermission(Mc.Park.Enum.ParkPermission.PlateNoManage.ToString()))
                {
                    if (!await bindCarSettingRepo.ExistsAsync(x => x.MallID == mallID))
                    {
                        await bindCarSettingRepo.InsertAsync(new Entity.BindCarSetting()
                        {
                            MallID = mallID,
                            BindCarNumber = bindCarNumber,
                            NumberLimited = numberLimited,
                            CreateTime = DateTime.Now,
                            CreatorID = Identity.CMSUser.ID,
                            Creator = Identity.CMSUser.Name
                        });
                    }
                    else
                    {
                        //await bindCarSettingRepo.FindOneAndUpdateAsync(x => x.MallID == mallID, x => x.Set(m => m.BindCarNumber, bindCarNumber).Set(m => m.NumberLimited, numberLimited), writeConcern: WriteConcern.Acknowledged);
                        var entity = await bindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                        entity.BindCarNumber = bindCarNumber;
                        entity.NumberLimited = numberLimited;
                        entity.UpdateTime = DateTime.Now;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        await bindCarSettingRepo.UpdateAsync(entity.ID, entity, entity.ToBsonDocument());
                    }
                    flag = true;
                }
                else
                {
                    return Json(new { success = flag, err = "权限不足！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        [HttpGet]
        public async Task<string> UnBindPlateNoByID(string id)
        {
            await bindCarInfoRepo.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(m => m.UpdateTime, DateTime.Now));
            return "ok";
        }


        [CheckPermission(ParkPermission.PlateNoBindManage)]
        [MallPermission]
        public async Task<ActionResult> PlateNoBindView()
        {
            ViewBag.placeholder = GetPlaceHolder();
            return View();
        }

        [CheckPermission(ParkPermission.PlateNoBindManage)]
        public async Task<ActionResult> PlateNoBindListView(string plateNo, string mobile, string cardNo, bool isDel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var count = await bindCarInfoRepo.GetMPCount(Identity.MallID, plateNo?.ToUpper(), mobile, cardNo, isDel: isDel);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            ViewBag.plateNoList = await bindCarInfoRepo.GetMPBindCarInfo(Identity.MallID, plateNo?.ToUpper(), mobile, cardNo, pageIndex, pageSize, isDel);
            return View();
        }

        [CheckPermission(ParkPermission.PlateNoBindManage)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> BindCarMp(long mallID, string plateNo, string mobile, int carInputType)
        {
            var flag = false;

            try
            {
                var entity = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.Mobile == mobile && !x.IsDel);
                if (entity != null)
                {
                    return Json(new { success = false, err = "车牌号与手机已经在商场存在绑定关系" });
                }
                entity = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && !x.IsDel);
                if (entity != null)
                {
                    return Json(new { success = false, err = "车牌号在商场已存在绑定关系(" + entity.Mobile + ")" });
                }
                // 查询手机号是否存在用户会员
                var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = mallID,
                    Mobile = mobile
                });
                if (null == user || user.Code != 1 || user.Data == null)
                {
                    return Json(new { success = false, err = "手机号未注册用户", typeNum = 1 });
                }
                MallCardCModel mallCardRes = null;
                //获取会员卡
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = mallID, UserID = user.Data.ID, ISRealBonus = false });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;

                BindCarInfo bindCarInfo = new BindCarInfo();
                bindCarInfo.MallID = mallID;
                bindCarInfo.UID = user.Data.ID;
                bindCarInfo.UserName = user.Data.UserName;
                bindCarInfo.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                bindCarInfo.CardID = mallCardRes != null ? mallCardRes.RefID : "";
                bindCarInfo.PlateNo = plateNo?.ToUpper();
                bindCarInfo.Mobile = mobile;
                bindCarInfo.UpdateTime = DateTime.Now;
                bindCarInfo.CreateTime = DateTime.Now;
                bindCarInfo.CarInputType = carInputType;
                bindCarInfo.BindType = 1;
                bindCarInfo.BindUserId = Identity.CMSUser.ID;
                bindCarInfo.BindUserName = Identity.CMSUser.Name;
                bindCarInfo.Updator = Identity.CMSUser.Name;
                bindCarInfo.UpdatorID = Identity.CMSUser.ID;
                await bindCarInfoRepo.InsertAsync(bindCarInfo);

                flag = true;

                //绑车相关处理
                await BindCarInfoHandle(mallID, plateNo, bindCarInfo.UID, new List<AuthChannel>(), bindCarInfo.CardNo, bindCarInfo.Mobile, bindCarInfo.UserName, bindCarInfo.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), bindCarInfo.AuthApplyId, bindCarInfo.CreateTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        protected async Task BindCarInfoHandle(long mallID, string plateNo, long uid, List<AuthChannel> list
            , string cardNo, string mobile, string name, string bindTime, string authApplyId, string bindTime1, bool useNow = true, int carInputType = 0)
        {
            //订阅入队
            try
            {
                BindCarPubMsgModel bindCarPubMsgModel = new BindCarPubMsgModel
                {
                    MallID = mallID,
                    PlateNo = plateNo,
                    Time = useNow ? DateTime.Now : DateTime.Parse(bindTime),
                    UID = uid,
                    Action = 1,
                    CarType = GetCarType(plateNo).GetValue(),
                    CarInputType = carInputType
                };
                var publishResult = RabbitMqHelper.RabbitClient.Publish(bindCarPubMsgModel, WebConfig.RabbitMq_BindCar_RouteKey, WebConfig.RabbitMq_BindCar);
            }
            catch { }

            try
            {
                StringBuilder rights = new StringBuilder();
                list.ForEach((item) =>
                {
                    if (item != AuthChannel.RightsPay)
                    {
                        rights.AppendFormat($"{item.GetDesc()},");
                    }
                });
                await eventUnitRepo.InsertAsync(new EventUnit()
                {
                    MallID = mallID,
                    UID = uid,
                    PlateNo = plateNo,
                    Type = EventUnitType.BindCar,
                    HandleInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        CardNo = cardNo,
                        Mobile = mobile,
                        Name = name,
                        BindTime = bindTime1,
                        Rights = rights.ToString().TrimEnd(','),
                        AuthApplyId = authApplyId
                    })
                }); ;
            }
            catch { }
        }


        // 纯电
        private static List<string> BEVList = new List<string>()
        {
            "D","A","B","C","E"
        };

        // 混电
        private static List<string> HEVList = new List<string>()
        {
            "F","G","H","J","K"
        };

        internal static CarType GetCarType(string plateNo)
        {
            CarType carType = CarType.None;
            if (!string.IsNullOrWhiteSpace(plateNo) && plateNo.Length == 8)
            {
                var plateNoThree = plateNo.Substring(2, 1);
                if (BEVList.Contains(plateNoThree))
                {
                    carType = CarType.BEV;
                }
                else if (HEVList.Contains(plateNoThree))
                {
                    carType = CarType.HEV;
                }
            }

            return carType;
        }


        #region 交投 - 绑定车牌


        private static CustomBindCarInfoRepo customBindCarInfoRepo = RepositoryContainer.Resolve<CustomBindCarInfoRepo>();
        private static CustomBindCarSettingRepo customBindCarSettingRepo = RepositoryContainer.Resolve<CustomBindCarSettingRepo>();

        [CheckPermission(132, ParkPermission.JiTouPlateNoManage)]
        [MallPermission]
        public async Task<ActionResult> CustomPlateNoView()
        {
            ViewBag.placeholder = GetPlaceHolder();
            return View();
        }

        [CheckPermission(132, ParkPermission.JiTouPlateNoManage)]
        public async Task<ActionResult> CustomPlateNoListView(string plateNo, string mobile, string cardNo, bool? isDel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var count = await customBindCarInfoRepo.GetCount(Identity.MallID, plateNo?.ToUpper(), mobile, cardNo, isDel: isDel);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            ViewBag.plateNoList = await customBindCarInfoRepo.GetBindCarInfo(Identity.MallID, plateNo?.ToUpper(), mobile, cardNo, pageIndex, pageSize, isDel);
            return View();
        }

        /// <summary>
        /// 解绑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        [CheckPermission(132, ParkPermission.JiTouPlateNoManage)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> CustomUnBindPlateNo(long mallID, string id, string reason)
        {
            var flag = false;

            try
            {
                var entity = await customBindCarInfoRepo.GetAsync(id);
                if (entity != null && entity.MallID != mallID)
                {
                    return Json(new { success = false, err = CommonBLL.GetErrorMallIDRoleText() });
                }
                entity.IsDel = true;
                entity.UpdateTime = DateTime.Now;
                entity.Reason = reason;
                entity.UnBindType = 2;
                entity.Updator = Identity.CMSUser.Name;
                entity.UpdatorID = Identity.CMSUser.ID;
                await customBindCarInfoRepo.UpdateAsync(entity.ID, entity, entity.ToBsonDocument());

                flag = true;
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        [CheckPermission(132, ParkPermission.JiTouPlateNoManageConfig)]
        [HttpPost]
        public async Task<ActionResult> CustomGetSetting(long mallID)
        {
            var flag = false;

            try
            {
                var settings = await customBindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                if (null != settings)
                {
                   flag = true;
                   return Json(new { success = flag, bindCarNumber = settings.BindCarNumber });
                }
                else
                {
                    flag = true;
                    return Json(new { success = flag, bindCarNumber = 2 });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        [CheckPermission(132, ParkPermission.JiTouPlateNoManageConfig)]
        [HttpPost]
        public async Task<ActionResult> CustomPlateNoConfigEdit(long mallID, int bindCarNumber = 1)
        {
            var flag = false;

            try
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID, Identity.CMSUser))
                {
                    return Json(new
                    {
                        success = false,
                        err = CommonBLL.GetErrorMallIDRoleText()
                    });
                }

                if (CheckLoginUtil.IsHasPermission(Mc.Park.Enum.ParkPermission.PlateNoManage.ToString()))
                {
                    if (!await customBindCarSettingRepo.ExistsAsync(x => x.MallID == mallID))
                    {
                        await customBindCarSettingRepo.InsertAsync(new Entity.CustomBindCarSetting()
                        {
                            MallID = mallID,
                            BindCarNumber = bindCarNumber,
                            CreateTime = DateTime.Now,
                            CreatorID = Identity.CMSUser.ID,
                            Creator = Identity.CMSUser.Name
                        });
                    }
                    else
                    {
                        var entity = await customBindCarSettingRepo.GetAsync(x => x.MallID == mallID);
                        entity.BindCarNumber = bindCarNumber;
                        entity.UpdateTime = DateTime.Now;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        await customBindCarSettingRepo.UpdateAsync(entity.ID, entity, entity.ToBsonDocument());
                    }
                    flag = true;
                }
                else
                {
                    return Json(new { success = flag, err = "权限不足！" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }



        #endregion



    }
}