using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.Util;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using SharpCompress.Common;
using System.Data;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    public class ServiceController : Controller
    {
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private OffLineMallCardRepo offLineMallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OffLineMallCardRepo>();
            }
        }

        private OffLineUserAndMallCardRepo offLineUserAndMallCard
        {
            get
            {
                return RepositoryContainer.Resolve<OffLineUserAndMallCardRepo>();
            }
        }

        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }

        private RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }

        public static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        public static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        public static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        public static SwapLogRepo swapLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SwapLogRepo>();
            }
        }
        public static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        public static QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
            }
        }

        public static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }
        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static ReceiptDiscernResultRepo receiptDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptDiscernResultRepo>();
            }
        }

        /// <summary>
        /// 获取商家列表数据（Suggest Metronic）
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopList(long? mallId, string name)
        {
            List<object> dataList = new List<object>();
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            var shopList = await shopRepo.GetShopListForDropDown(mallId, name);
            if (shopList != null)
            {
                foreach (var shop in shopList)
                {
                    var isBonusShop = true;
                    if (mallConfig != null && mallConfig.NotPosTicketBonusShopList?.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(shop.ID))
                    {
                        isBonusShop = false;
                    }
                    //强单号商户判断
                    var isStrongSerialNumberShop = false;
                    if (mallConfig != null && mallConfig.StrongSerialNumberShopList?.Count > 0 && mallConfig.StrongSerialNumberShopList.Contains(shop.ID))
                    {
                        isStrongSerialNumberShop = true;
                    }
                    dataList.Add(new
                    {
                        ID = shop.ID,
                        Name = shop.Name,
                        //Floor = shop.FloorName,
                        Logo = shop.Logo ?? "",
                        IsBonusShop = isBonusShop,
                        IsStrongSerialNumberShop = isStrongSerialNumberShop
                    });
                }
            }
            return Json(new { total = shopList.Count(), shops = dataList });
        }

        /// <summary>
        /// 根据商场ID获得对应的商家集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopListByMall(long mallId)
        {
            List<Mall.Entity.Shop> dataList = new List<Mall.Entity.Shop>();

            dataList = await shopRepo.GetShopList(mallId, null);

            return Json(new { total = dataList != null && dataList.Count > 0 ? dataList.Count() : 0, shopList = dataList });
        }

        /// <summary>
        /// 获取商家列表数据(根据不同条件不同权重查询)
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIDStr"></param>
        /// <param name="shopCode"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopListByCondition(long mallId, string shopIDStr, string shopCode, string name)
        {
            List<object> dataList = new List<object>();
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            var shopList = await shopRepo.GetShopListByCondition(mallId, shopIDStr, shopCode, name);
            //var shopList = await shopRepo.GetShopList(mallId, name);
            if (shopList != null && shopList.Count > 0)
            {
                foreach (var shop in shopList)
                {
                    var isBonusShop = true;
                    if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(shop.ID))
                    {
                        isBonusShop = false;
                    }
                    dataList.Add(new
                    {
                        ID = shop.ID,
                        Name = shop.Name,
                        //Floor = shop.FloorName,
                        Logo = shop.Logo ?? "",
                        IsBonusShop = isBonusShop
                    });
                }
            }
            return Json(new { total = (shopList?.Count > 0 ? shopList.Count() : 0), shops = dataList });
        }

        /// <summary>
        /// 商场会员卡配置编辑页初始化
        /// </summary>
        /// <param name="id">索引id(_id)</param>
        /// <param name="mallID">商场ID</param>
        /// <returns>编辑页对象</returns>
        public async Task<ActionResult> MallCardSettingEditor(long? mallID)
        {
            List<long> mallIDList = null;
            if (!mallID.HasValue || mallID.Value == 0)
            {
                // 新增会员配置场合
                ViewBag.IsAdd = true;
            }
            else
            {
                // 加载字段类型下拉框
                var j = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID.Value) ?? new MallCardSetting();
                mallIDList = new List<long>(1) { j.MallID };
                ViewBag.IsAdd = false;
                ViewBag.mallCardObj = j;
                ViewBag.mallList = await mallRepo.GetMallListByIds(mallIDList);
            }
            // 商场会员卡配置对象
            return this.View("../MallCard/MallCardSettingEditor");
        }
        [ValidateInput(false)]
        public async Task<JsonResult> SaveCardConfig(string settingInfo)
        {
            var flag = false;
            var err = string.Empty;
            if (!string.IsNullOrEmpty(settingInfo))
            {
                try
                {
                    var model = JsonConvert.DeserializeObject<MallCardSetting>(settingInfo);

                    if (string.IsNullOrEmpty(model.ID))//新增
                    {
                        var set = await mallCardSettingRepo.GetAsync(x => x.MallID == model.MallID);
                        if (set != null)
                        {
                            return Json(new { success = flag, err = "已添加该商场配置！" });
                        }
                        model.ID = null;
                        //model.HaveAppPassword = true;

                        await mallCardSettingRepo.InsertAsync(model);
                        flag = true;
                    }
                    else
                    {
                        var mcs = await mallCardSettingRepo.GetAsync(x => x.ID == model.ID);
                        mcs.CardUseDesc = model.CardUseDesc;
                        mcs.UseRegDesc = model.UseRegDesc;
                        mcs.IsDefaultUserAgreementContent = model.IsDefaultUserAgreementContent;
                        mcs.UserAgreementContent = model.UserAgreementContent;

                        await mallCardSettingRepo.UpdateOneAsync(x => x.ID == model.ID, mcs);
                        flag = true;
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = flag, err = ex.Message });
                }

            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 商场申请  会员卡配置编辑页面
        /// </summary>
        /// <param name="_id"></param>
        /// <returns></returns>
        public async Task<ActionResult> MallCardSettingAudit(long? mallID)
        {
            List<long> mallIDList = null;
            if (!mallID.HasValue || mallID.Value == 0)
            {
                // 新增会员配置场合
                ViewBag.IsAdd = true;
            }
            else
            {
                // 加载字段类型下拉框
                var j = await mallCardSettingRepo.GetAsync(x => x.MallID == mallID.Value) ?? new MallCardSetting();
                mallIDList = new List<long>(1) { j.MallID };
                ViewBag.IsAdd = false;
                ViewBag.mallCardObj = j;
                ViewBag.mallList = await mallRepo.GetMallListByIds(mallIDList);
            }
            // 商场会员卡配置对象
            return this.View("../MallCard/MallCardSettingAudit");
        }


        #region 获取图片上传配置路径
        /// <summary>
        /// 获取图片上传配置路径
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPicUploadConfig()
        {
            //2015-04图片上传地址整合
            string UploadBasePath = Mc.ClientUser.MP.WebSite.Util.CommonBLL.UploadBasePath;
            string DynamicImagePath = Mc.ClientUser.MP.WebSite.Util.CommonBLL.DynamicImagePath;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion

        /// <summary>
        /// 导入线下会员
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> UploadExcel(long mallID)
        {
            var upLoadFile = Request.Form.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string file = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            upLoadFile.SaveAs(file);

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "商户", true);

            if (dt.Rows.Count < 1 || dt.Columns.Count != 8)
            {
                return Json(new { IsSuccess = false, err = "数据格式不正确，请参考模板" });
            }

            var _list = await offLineMallCardRepo.GetListAsync(x => x.MallID == mallID, includeFieldExp: x => new { x.Mobile });
            HashSet<string> _hs = new HashSet<string>();
            _list.ForEach(x =>
            {
                _hs.Add(x.Mobile);
            });

            List<OffLineMallCard> insertList = new List<OffLineMallCard>();

            var pcr = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));
            long projectType = 0;
            if (pcr != null)
            {
                projectType = pcr.ID;
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var row = dt.Rows[i];

                //1.手机号重复跳过该条数据
                //2.手机号格式不正确跳过该条数据
                //3.生日格式不正确的不填
                //4.身份证格式不正确的不填
                //5.性别格式必须为0，1，2

                var mobile = row["Mobile"].ToString();
                //if (string.IsNullOrEmpty(mobile) || !Mc.Web.Util.Verifyer.IsMobile(mobile)) fix:国际手机号不能这么校验
                if (string.IsNullOrEmpty(mobile))
                {
                    continue;
                }

                if (_hs.Contains(mobile))
                {
                    continue;
                }
                _hs.Add(mobile);

                OffLineMallCard offlinemc = new OffLineMallCard();
                offlinemc.Mobile = mobile;

                int birthday;
                if (!string.IsNullOrEmpty(row["Birthday"].ToString()))
                {

                    if (int.TryParse(row["Birthday"].ToString(), out birthday))
                    {
                        var birthdayDate = DateTime.FromOADate(Convert.ToInt32(birthday));
                        offlinemc.Birthday = birthdayDate;
                    }
                    else
                    {
                        DateTime birthd;
                        if (DateTime.TryParse(row["Birthday"].ToString(), out birthd))
                        {
                            offlinemc.Birthday = birthd;
                        }
                    }
                }

                var idnum = row["IDNum"].ToString();
                if (Mc.Web.Util.Verifyer.IsIDCard(idnum))
                {
                    offlinemc.IDNum = idnum;
                }

                var gender = row["Gender"].ToString();
                int g = 2;
                if (!string.IsNullOrEmpty(gender) && int.TryParse(gender, out g) && (g == 0 || g == 1 || g == 2))
                {
                    offlinemc.Gender = (Mall.Enum.GenderType)g;
                }
                else
                {
                    offlinemc.Gender = Mall.Enum.GenderType.Unknown;
                }

                //var entity = await offLineMallCardRepo.GetAsync(x => x.MallID == mallID && x.Mobile == mobile);
                //if (entity != null)
                //{
                //    continue;
                //}

                offlinemc.CardNO = row["CardNO"].ToString();
                offlinemc.CardLevel = row["CardLevel"].ToString();
                offlinemc.UserName = row["UserName"].ToString();
                offlinemc.Address = row["Address"].ToString();
                offlinemc.MallID = mallID;
                offlinemc.ProjectType = projectType;

                insertList.Add(offlinemc);
                if (insertList.Count == 1000)
                {
                    await offLineMallCardRepo.InsertBatchAsync(insertList);
                    insertList.Clear();
                }

                //await offLineMallCardRepo.InsertAsync(offlinemc);

            }

            if (insertList.Count > 0)
            {
                await offLineMallCardRepo.InsertBatchAsync(insertList);
            }


            return Json(new { IsSuccess = true, err = "" });

        }

        /// <summary>
        /// 导入线下用户及会员
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ExcelUserAndMallcard(long mallID)
        {
            var upLoadFile = Request.Form.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string file = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            upLoadFile.SaveAs(file);

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "用户", true);

            if (dt == null || dt.Rows.Count < 1)
            {
                return Json(new { IsSuccess = false, err = "数据格式不正确，请参考模板" });
            }

            var _list = await offLineUserAndMallCard.GetListAsync(x => x.MallID == mallID, includeFieldExp: x => new { x.Mobile });
            HashSet<string> _hs = new HashSet<string>();
            _list.ForEach(x =>
            {
                _hs.Add(x.Mobile);
            });

            List<OffLineUserAndMallCard> insertList = new List<OffLineUserAndMallCard>();

            var pcr = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));
            long projectType = 0;
            if (pcr != null)
            {
                projectType = pcr.ID;
            }

            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            bool isThirdCRM = false;
            if (mallCardSetting != null)
            {
                isThirdCRM = mallCardSetting.IsThirdCRM;
            }
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var row = dt.Rows[i];

                //1.手机号重复跳过该条数据
                //2.手机号格式不正确跳过该条数据
                //3.生日格式不正确的不填
                //4.身份证格式不正确的不填
                //5.性别格式必须为0，1，2

                var mobile = row["Mobile"] != null ? row["Mobile"].ToString().Trim() : "";

                //if (string.IsNullOrEmpty(mobile) || !Mc.Web.Util.Verifyer.IsMobile(mobile)) fix: 国际手机号不能这么校验 
                if (string.IsNullOrEmpty(mobile))
                {
                    continue;
                }

                if (_hs.Contains(mobile))
                {
                    continue;
                }
                _hs.Add(mobile);

                OffLineUserAndMallCard offlinemc = new OffLineUserAndMallCard();
                offlinemc.Mobile = mobile;

                int birthday;
                if (dt.Columns.Contains("Birthday") && row["Birthday"] != null && row["Birthday"].ToString() != "")
                {
                    if (int.TryParse(row["Birthday"].ToString().Trim(), out birthday))
                    {
                        var birthdayDate = DateTime.FromOADate(Convert.ToInt32(birthday));
                        offlinemc.Birthday = birthdayDate;
                    }
                    else
                    {
                        DateTime birthd;
                        if (DateTime.TryParse(row["Birthday"].ToString().Trim(), out birthd))
                        {
                            offlinemc.Birthday = birthd;
                        }
                    }
                }

                var idnum = dt.Columns.Contains("IDNum") && row["IDNum"] != null ? row["IDNum"].ToString().Trim() : "";
                if (Mc.Web.Util.Verifyer.IsIDCard(idnum))
                {
                    offlinemc.IDNum = idnum;
                }

                var age = dt.Columns.Contains("Age") && row["Age"] != null ? row["Age"].ToString().Trim() : "";
                int ageValue = 0;
                if (int.TryParse(age, out ageValue))
                {
                    offlinemc.Age = ageValue;
                }

                var gender = dt.Columns.Contains("Gender") && row["Gender"] != null ? row["Gender"].ToString().Trim() : "";
                int g = 2;
                if (!string.IsNullOrEmpty(gender) && int.TryParse(gender, out g) && (g == 0 || g == 1 || g == 2))
                {
                    offlinemc.Gender = (Mall.Enum.GenderType)g;
                }
                else
                {
                    offlinemc.Gender = null;//Mall.Enum.GenderType.Unknown;
                }
                if (dt.Columns.Contains("Bonus") && row["Bonus"] != null)
                {
                    var bonusStr = dt.Columns.Contains("Bonus") && row["Bonus"] != null ? row["Bonus"].ToString().Trim() : "";
                    double bonus = 0;
                    //double.TryParse(bonusStr, out bonus);
                    if (double.TryParse(bonusStr, out bonus))
                    {
                        offlinemc.Bonus = bonus;
                        if (!isThirdCRM)
                        {
                            return Json(new { IsSuccess = false, err = "云CRM不支持修改积分值" });
                        }
                    }
                }
                Status status = Status.Normal;
                if (dt.Columns.Contains("Status") && row["Status"] != null)
                {
                    int statusValue = 0;
                    if (int.TryParse(row["Status"].ToString().Trim(), out statusValue))
                    {

                    }
                    if (statusValue == 1)
                    {
                        status = Status.Normal;
                    }
                    else if (statusValue == 0)
                    {
                        status = Status.Freezed;
                    }
                    else if (statusValue == -1)
                    {
                        status = Status.Deleted;
                    }
                }
                offlinemc.Status = status;
                //var entity = await offLineMallCardRepo.GetAsync(x => x.MallID == mallID && x.Mobile == mobile);
                //if (entity != null)
                //{
                //    continue;
                //}

                offlinemc.UserName = dt.Columns.Contains("UserName") && row["UserName"] != null ? row["UserName"].ToString().Trim() : "";
                offlinemc.Address = dt.Columns.Contains("Address") && row["Address"] != null ? row["Address"].ToString() : "";
                offlinemc.Email = dt.Columns.Contains("Email") && row["Email"] != null ? row["Email"].ToString().Trim() : "";
                offlinemc.Wechat = dt.Columns.Contains("Wechat") && row["Wechat"] != null ? row["Wechat"].ToString().Trim() : "";
                offlinemc.CarNO = dt.Columns.Contains("CarNo") && row["CarNo"] != null ? row["CarNo"].ToString().Trim() : "";
                offlinemc.OpenID = dt.Columns.Contains("OpenID") && row["OpenID"] != null ? row["OpenID"].ToString().Trim() : "";
                offlinemc.PWD = dt.Columns.Contains("Password") && row["Password"] != null ? row["Password"].ToString().Trim() : "";

                offlinemc.CardLevel = dt.Columns.Contains("CardLevel") && row["CardLevel"] != null ? row["CardLevel"].ToString().Trim() : "";
                offlinemc.CardId = dt.Columns.Contains("CardId") && row["CardId"] != null ? row["CardId"].ToString().Trim() : "";
                offlinemc.CardNo = dt.Columns.Contains("CardNo") && row["CardNo"] != null ? row["CardNo"].ToString().Trim() : "";

                offlinemc.Remark1 = dt.Columns.Contains("Remark1") && row["Remark1"] != null ? row["Remark1"].ToString().Trim() : "";
                offlinemc.Remark2 = dt.Columns.Contains("Remark2") && row["Remark2"] != null ? row["Remark2"].ToString().Trim() : "";
                offlinemc.Remark3 = dt.Columns.Contains("Remark3") && row["Remark3"] != null ? row["Remark3"].ToString().Trim() : "";
                offlinemc.Remark4 = dt.Columns.Contains("Remark4") && row["Remark4"] != null ? row["Remark4"].ToString().Trim() : "";
                offlinemc.Remark5 = dt.Columns.Contains("Remark5") && row["Remark5"] != null ? row["Remark5"].ToString().Trim() : "";
                offlinemc.Remark6 = dt.Columns.Contains("Remark6") && row["Remark6"] != null ? row["Remark6"].ToString().Trim() : "";
                offlinemc.Remark7 = dt.Columns.Contains("Remark7") && row["Remark7"] != null ? row["Remark7"].ToString().Trim() : "";
                offlinemc.Remark8 = dt.Columns.Contains("Remark8") && row["Remark8"] != null ? row["Remark8"].ToString().Trim() : "";
                offlinemc.Remark9 = dt.Columns.Contains("Remark9") && row["Remark9"] != null ? row["Remark9"].ToString().Trim() : "";
                offlinemc.Remark10 = dt.Columns.Contains("Remark10") && row["Remark10"] != null ? row["Remark10"].ToString().Trim() : "";
                offlinemc.Remark11 = dt.Columns.Contains("Remark11") && row["Remark11"] != null ? row["Remark11"].ToString().Trim() : "";
                offlinemc.Remark12 = dt.Columns.Contains("Remark12") && row["Remark12"] != null ? row["Remark12"].ToString().Trim() : "";
                offlinemc.Remark13 = dt.Columns.Contains("Remark13") && row["Remark13"] != null ? row["Remark13"].ToString().Trim() : "";
                offlinemc.Remark14 = dt.Columns.Contains("Remark14") && row["Remark14"] != null ? row["Remark14"].ToString().Trim() : "";
                offlinemc.Remark15 = dt.Columns.Contains("Remark15") && row["Remark15"] != null ? row["Remark15"].ToString().Trim() : "";
                offlinemc.Remark16 = dt.Columns.Contains("Remark16") && row["Remark16"] != null ? row["Remark16"].ToString().Trim() : "";
                offlinemc.Remark17 = dt.Columns.Contains("Remark17") && row["Remark17"] != null ? row["Remark17"].ToString().Trim() : "";
                offlinemc.Remark18 = dt.Columns.Contains("Remark18") && row["Remark18"] != null ? row["Remark18"].ToString().Trim() : "";
                offlinemc.Remark19 = dt.Columns.Contains("Remark19") && row["Remark19"] != null ? row["Remark19"].ToString().Trim() : "";
                offlinemc.Remark20 = dt.Columns.Contains("Remark20") && row["Remark20"] != null ? row["Remark20"].ToString().Trim() : "";
                offlinemc.NickName = dt.Columns.Contains("NickName") && row["NickName"] != null ? row["NickName"].ToString().Trim() : "";
                int createtime;
                if (dt.Columns.Contains("CreateTime") && row["CreateTime"] != null)
                {

                    if (int.TryParse(row["CreateTime"].ToString().Trim(), out createtime))
                    {
                        var createtimeDate = DateTime.FromOADate(Convert.ToInt32(createtime));
                        offlinemc.CreateTime = createtimeDate;
                    }
                    else
                    {
                        DateTime createtimed;
                        if (DateTime.TryParse(row["CreateTime"].ToString().Trim(), out createtimed))
                        {
                            offlinemc.CreateTime = createtimed;
                        }
                    }
                }

                int applytime;
                if (dt.Columns.Contains("ApplyTime") && row["ApplyTime"] != null)
                {

                    if (int.TryParse(row["ApplyTime"].ToString().Trim(), out applytime))
                    {
                        var applytimeDate = DateTime.FromOADate(Convert.ToInt32(applytime));
                        offlinemc.ApplyTime = applytimeDate;
                    }
                    else
                    {
                        DateTime applytimed;
                        if (DateTime.TryParse(row["ApplyTime"].ToString().Trim(), out applytimed))
                        {
                            offlinemc.ApplyTime = applytimed;
                        }
                    }
                }
                offlinemc.MallID = mallID;

                insertList.Add(offlinemc);

            }
            await CreateUser(mallID, insertList);

            return Json(new { IsSuccess = true, err = "" });

        }
        private async Task CreateUser(long mallid, List<OffLineUserAndMallCard> offlineuserandmallcardList)
        {
            if (offlineuserandmallcardList != null && offlineuserandmallcardList.Count > 0)
            {
                string l = "";
                List<User> userlist = new List<Mall.Entity.User>();
                List<UserSNSInfo> usersnsinfolist = new List<UserSNSInfo>();
                LinkedList<SwapLog> swaplogList = new LinkedList<SwapLog>();
                LinkedList<Mall.Entity.User> newuserlist = new LinkedList<Mall.Entity.User>();
                LinkedList<UserSNSInfo> newusersnsinfolist = new LinkedList<UserSNSInfo>();
                LinkedList<UserInfo> userInfolist = new LinkedList<UserInfo>();
                LinkedList<Entity.MallCard> mallcardlist = new LinkedList<Entity.MallCard>();
                LinkedList<Entity.GradeRecord> gradeRecordList = new LinkedList<GradeRecord>();
                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallid));
                //user处理
                //手机号过滤
                Dictionary<string, long> newusermobilelist = new Dictionary<string, long>();
                Dictionary<string, long> usermobilelist = new Dictionary<string, long>();
                var mobilelist = (await userRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile, x.ID })).ToList();

                foreach (var t in mobilelist)
                {
                    if (!usermobilelist.ContainsKey(t.Mobile))
                    {
                        usermobilelist.Add(t.Mobile, t.ID);
                    }
                }

                //Dictionary<string, long> mallcardmobiledic = new Dictionary<string, long>();

                //var mallcardmobilelist = (await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true && t.Mobile != null && t.Mobile != "", includeFieldExp: x => new { x.Mobile })).ToList();
                //foreach (var t in mallcardmobilelist)
                //{
                //    if (!mallcardmobiledic.ContainsKey(t.Mobile))
                //    {
                //        mallcardmobiledic.Add(t.Mobile, t.ID);
                //    }
                //}

                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal);

                foreach (var um in offlineuserandmallcardList)
                {
                    //user，usersnsinfo 处理
                    if (!string.IsNullOrWhiteSpace(um.Mobile) && !usermobilelist.ContainsKey(um.Mobile))
                    {
                        //用户处理   
                        Mall.Entity.User user = new Mall.Entity.User()
                        {
                            ID = await userRepo.CreateIncIDAsync(),
                            //MallcooNo = "Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5),
                            MallID = mallid,
                            MobileVerStatus = string.IsNullOrEmpty(um.Mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                            NickName = !string.IsNullOrWhiteSpace(um.NickName) ? um.NickName : ("Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5)),
                            ProjectType = projectconfig.ID,
                            Mobile = um.Mobile,
                            Pwd = !string.IsNullOrWhiteSpace(um.PWD) ? Common.StrToMd5(um.PWD) : "",
                            //PPUID = um.ID,
                            //DataSource = DataSource.Weixin,

                        };
                        newuserlist.AddLast(user);
                        //微信
                        //if (!string.IsNullOrEmpty(um.OpenID))
                        //{
                        //    UserSNSInfo usersnsinfo = new UserSNSInfo()
                        //    {
                        //        //APPID = userinfopp.WeixinID,
                        //        //AccessToken = userinfopp.AccessToken,
                        //        MallID = mallid,
                        //        OauthID = um.OpenID,
                        //        ProjectType = projectconfig.ID,
                        //        //RefreshToken = userinfopp.RefreshToken,
                        //        SNSEnum = SNSType.WeiXin,
                        //        UserID = user.ID,
                        //        UserID_Bac = user.ID,
                        //        //Code = userinfopp.Code,
                        //    };
                        //    newusersnsinfolist.AddLast(usersnsinfo);
                        //}

                        usermobilelist.Add(um.Mobile, user.ID);
                        newusermobilelist.Add(um.Mobile, user.ID);
                    }
                    //mallcard处理
                    long newuid = 0;
                    //User user = null;
                    if (usermobilelist.ContainsKey(um.Mobile))
                    {
                        newuid = usermobilelist[um.Mobile];
                    }
                    else
                    {
                        continue;
                    }

                    //用户信息
                    UserInfo userinfo = new UserInfo();
                    userinfo = new UserInfo()
                    {
                        UID = newuid,
                        UserName = um.UserName,
                        Gender = um.Gender,
                        Age = um.Age,
                        Birthday = um.Birthday,
                        IDNum = um.IDNum,
                        Email = um.Email,
                        Address = um.Address,
                        Wechat = um.Wechat,
                        CarNO = um.CarNO,
                        Remark1 = um.Remark1,
                        Remark2 = um.Remark2,
                        Remark3 = um.Remark3,
                        Remark4 = um.Remark4,
                        Remark5 = um.Remark5,
                        Remark6 = um.Remark6,
                        Remark7 = um.Remark7,
                        Remark8 = um.Remark8,
                        Remark9 = um.Remark9,
                        Remark10 = um.Remark10,
                        Remark11 = um.Remark11,
                        Remark12 = um.Remark12,
                        Remark13 = um.Remark13,
                        Remark14 = um.Remark14,
                        Remark15 = um.Remark15,
                        Remark16 = um.Remark16,
                        Remark17 = um.Remark17,
                        Remark18 = um.Remark18,
                        Remark19 = um.Remark19,
                        Remark20 = um.Remark20
                    };
                    if (!newusermobilelist.Values.Contains(newuid))
                    {
                        var upd = UserInfoRepo.Update.Set("UID", userinfo.UID);
                        if (!string.IsNullOrEmpty(um.UserName))
                        {
                            upd = upd.Set("UserName", um.UserName);
                        }
                        if (um.Birthday.HasValue)
                        {
                            upd = upd.Set("Birthday", um.Birthday.Value);
                        }
                        if (!string.IsNullOrEmpty(um.IDNum))
                        {
                            upd = upd.Set("IDNum", um.IDNum);
                        }
                        if (!string.IsNullOrEmpty(um.Email))
                        {
                            upd = upd.Set("Email", um.Email);
                        }
                        if (!string.IsNullOrEmpty(um.Address))
                        {
                            upd = upd.Set("Address", um.Address);
                        }
                        if (!string.IsNullOrEmpty(um.Wechat))
                        {
                            upd = upd.Set("Wechat", um.Wechat);
                        }
                        if (!string.IsNullOrEmpty(um.CarNO))
                        {
                            upd = upd.Set("CarNO", um.CarNO);
                        }
                        if (um.Age.HasValue)
                        {
                            upd = upd.Set("Age", um.Age.Value);
                        }
                        //var upd = MallCardRepo.Update..Set("RefID", um.CardId);//.Set("Bonus", um.Bonus);

                        if (um.Gender.HasValue)
                        {
                            upd = upd.Set("Gender", um.Gender.Value);
                        }

                        if (!string.IsNullOrEmpty(um.Remark1))
                        {
                            upd = upd.Set("Remark1", um.Remark1);
                        }
                        if (!string.IsNullOrEmpty(um.Remark2))
                        {
                            upd = upd.Set("Remark2", um.Remark2);
                        }
                        if (!string.IsNullOrEmpty(um.Remark3))
                        {
                            upd = upd.Set("Remark3", um.Remark3);
                        }
                        if (!string.IsNullOrEmpty(um.Remark4))
                        {
                            upd = upd.Set("Remark4", um.Remark4);
                        }
                        if (!string.IsNullOrEmpty(um.Remark5))
                        {
                            upd = upd.Set("Remark5", um.Remark5);
                        }
                        if (!string.IsNullOrEmpty(um.Remark6))
                        {
                            upd = upd.Set("Remark6", um.Remark6);
                        }
                        if (!string.IsNullOrEmpty(um.Remark7))
                        {
                            upd = upd.Set("Remark7", um.Remark7);
                        }
                        if (!string.IsNullOrEmpty(um.Remark8))
                        {
                            upd = upd.Set("Remark8", um.Remark8);
                        }
                        if (!string.IsNullOrEmpty(um.Remark9))
                        {
                            upd = upd.Set("Remark9", um.Remark9);
                        }
                        if (!string.IsNullOrEmpty(um.Remark10))
                        {
                            upd = upd.Set("Remark10", um.Remark10);
                        }
                        if (!string.IsNullOrEmpty(um.Remark11))
                        {
                            upd = upd.Set("Remark11", um.Remark11);
                        }
                        if (!string.IsNullOrEmpty(um.Remark12))
                        {
                            upd = upd.Set("Remark12", um.Remark12);
                        }
                        if (!string.IsNullOrEmpty(um.Remark13))
                        {
                            upd = upd.Set("Remark13", um.Remark13);
                        }
                        if (!string.IsNullOrEmpty(um.Remark14))
                        {
                            upd = upd.Set("Remark14", um.Remark14);
                        }
                        if (!string.IsNullOrEmpty(um.Remark15))
                        {
                            upd = upd.Set("Remark15", um.Remark15);
                        }
                        if (!string.IsNullOrEmpty(um.Remark16))
                        {
                            upd = upd.Set("Remark16", um.Remark16);
                        }
                        if (!string.IsNullOrEmpty(um.Remark17))
                        {
                            upd = upd.Set("Remark17", um.Remark17);
                        }
                        if (!string.IsNullOrEmpty(um.Remark18))
                        {
                            upd = upd.Set("Remark18", um.Remark18);
                        }
                        if (!string.IsNullOrEmpty(um.Remark19))
                        {
                            upd = upd.Set("Remark19", um.Remark19);
                        }
                        if (!string.IsNullOrEmpty(um.Remark20))
                        {
                            upd = upd.Set("Remark20", um.Remark20);
                        }
                        upd = upd.Set("UpdateTime", DateTime.Now);
                        await userInfoRepo.UpdateManyAsync(t => t.UID == newuid, update: upd);

                        if (!string.IsNullOrWhiteSpace(um.NickName))
                        {
                            await userRepo.FindOneAndUpdateAsync(t => t.ID == newuid, UserRepo.Update.Set(t => t.NickName, um.NickName).Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                    else
                    {
                        userInfolist.AddLast(userinfo);
                    }

                    //更新usersnsinfo
                    //微信
                    if (!string.IsNullOrEmpty(um.OpenID))
                    {
                        var usersnsinfohas = await userSNSInfoRepo.GetAsync(t => t.UserID == newuid && t.MallID == mallid);
                        if (usersnsinfohas == null)
                        {
                            UserSNSInfo usersnsinfo = new UserSNSInfo()
                            {
                                //APPID = userinfopp.WeixinID,
                                //AccessToken = userinfopp.AccessToken,
                                MallID = mallid,
                                OauthID = um.OpenID,
                                ProjectType = projectconfig.ID,
                                //RefreshToken = userinfopp.RefreshToken,
                                SNSEnum = SNSType.WeiXin,
                                UserID = newuid,
                                UserID_Bac = newuid,
                                //Code = userinfopp.Code,
                            };
                            newusersnsinfolist.AddLast(usersnsinfo);
                            await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallid && t.OauthID == um.OpenID, UserSNSInfoRepo.Update.Set("Status", Status.Deleted));
                        }
                        else
                        {
                            usersnsinfohas.OauthID = um.OpenID;
                            await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallid && t.OauthID == um.OpenID, UserSNSInfoRepo.Update.Set("Status", Status.Deleted));
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == usersnsinfohas.ID, UserSNSInfoRepo.Update.Set("OauthID", um.OpenID).Set("Status", Status.Normal));
                        }
                    }
                    if (!string.IsNullOrEmpty(um.CardLevel))
                    {
                        var membercardconfig = membercardconfiglist.FirstOrDefault(t => t.Code == um.CardLevel);
                        if (membercardconfig == null)
                        {
                            continue;
                        }
                    }
                    var oldmallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == newuid && t.Status == Status.Normal && t.IsBindUser == true);
                    if (oldmallcard != null)
                    {
                        var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(g => g.ID == oldmallcard.CardTypeID);
                        var oldmallcardCardLevel = (mallcardMemberConfig?.CardLevel ?? CardLevel.Level0);
                        var upd = MallCardRepo.Update.Set("MallID", oldmallcard.MallID);
                        if (!string.IsNullOrEmpty(um.CardLevel))
                        {
                            var membercardconfig = membercardconfiglist.FirstOrDefault(t => t.Code == um.CardLevel);
                            if (membercardconfig != null)
                            {
                                upd = upd.Set("CardLevel", membercardconfig.CardLevel).Set("CardTitle", membercardconfig.Title).Set("CardTypeID", membercardconfig.ID);

                                if ((int)membercardconfig.CardLevel != (int)oldmallcardCardLevel)
                                {
                                    //生成卡等级记录
                                    GradeRecord gradeRecord = new GradeRecord()
                                    {
                                        CardNo = oldmallcard.CardNo,
                                        MallCardID = oldmallcard.ID,
                                        MallID = oldmallcard.MallID,
                                        Mobile = oldmallcard.Mobile,
                                        TitleBefore = oldmallcard.CardTitle,
                                        CardTypeBeforeID = oldmallcard.CardTypeID.HasValue ? oldmallcard.CardTypeID.Value : 0,
                                        TitleAfter = membercardconfig.Title,
                                        CardTypeAfterID = membercardconfig.ID,
                                        UserID = oldmallcard.UID,
                                        CreateTime = DateTime.Now,
                                        GradeChangeType = GradeChangeType.ManualAdjust
                                    };

                                    if ((int)membercardconfig.CardLevel > (int)oldmallcardCardLevel)
                                    {
                                        gradeRecord.GradeType = GradeType.Upgrade;
                                    }
                                    else
                                    {
                                        gradeRecord.GradeType = GradeType.Degrade;
                                    }
                                    await gradeRecordRepo.InsertAsync(gradeRecord, writeConcern: WriteConcern.Acknowledged);
                                }

                            }
                        }
                        if (!string.IsNullOrEmpty(um.CardNo))
                        {
                            upd = upd.Set("CardNo", um.CardNo);
                        }
                        if (!string.IsNullOrEmpty(um.CardId))
                        {
                            upd = upd.Set("RefID", um.CardId);
                        }
                        //var upd = MallCardRepo.Update..Set("RefID", um.CardId);//.Set("Bonus", um.Bonus);
                        if (um.CreateTime.HasValue)
                        {
                            upd = upd.Set("CreateTime", um.CreateTime.Value);
                        }
                        if (um.ApplyTime.HasValue)
                        {
                            upd = upd.Set("ApplyTime", um.ApplyTime.Value);
                        }
                        if (um.Bonus.HasValue)
                        {
                            upd = upd.Set("Bonus", um.Bonus.Value);
                        }
                        if (um.Gender.HasValue)
                        {
                            upd = upd.Set("Gender", um.Gender.Value);
                        }
                        upd = upd.Set("Status", um.Status);
                        long? logicID = null;
                        if (um.Status != Status.Normal)
                        {
                            logicID = oldmallcard.ID;
                        }
                        upd = upd.Set(t=>t.LogicID, logicID);
                        upd = upd.Set("UpdateTime", DateTime.Now);
                        await mallCardRepo.UpdateOneAsync(t => t.ID == oldmallcard.ID, update: upd);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(um.CardLevel))
                        {
                            var membercardconfig = membercardconfiglist.FirstOrDefault(t => t.Code == um.CardLevel);
                            if (membercardconfig != null)
                            {
                                Entity.MallCard mallcard = new Entity.MallCard()
                                {
                                    Address = um.Address,
                                    Birthday = um.Birthday,
                                    Bonus = um.Bonus.HasValue ? um.Bonus.Value : 0,
                                    //TotalBonus = um.TotalBonus,
                                    Gender = um.Gender,
                                    IDNum = um.IDNum,
                                    ProjectType = projectconfig.ID,
                                    Mobile = um.Mobile,
                                    RefID = um.CardId,
                                    MallID = mallid,
                                    UserName = um.UserName,
                                    UID = newuid,
                                    CardNo = um.CardNo,
                                    //CardLevel = membercardconfig.CardLevel,
                                    CardTitle = membercardconfig.Title,
                                    CardTypeID = membercardconfig.ID,
                                    IsBindUser = true,
                                    IsBindCard = true,
                                    CreateTime = um.CreateTime.HasValue ? um.CreateTime.Value : DateTime.Now,
                                    ApplyTime = um.ApplyTime.HasValue ? um.ApplyTime.Value : DateTime.Now,
                                    //DataSource = smc.DataSource
                                };

                                //首次开卡生成卡等级记录
                                GradeRecord gradeRecord = new GradeRecord()
                                {
                                    CardNo = mallcard.CardNo,
                                    GradeType = GradeType.Upgrade,
                                    MallCardID = mallcard.ID,
                                    MallID = mallcard.MallID,
                                    Mobile = mallcard.Mobile,
                                    TitleAfter = mallcard.CardTitle,
                                    CardTypeAfterID = mallcard.CardTypeID.Value,
                                    UserID = mallcard.UID,
                                    IsCreatCard = true,
                                    CreateTime = mallcard.CreateTime,
                                    //GradeChangeType = GradeChangeType.ManualAdjust
                                };
                                //await gradeRecordRepo.InsertAsync(gradeRecord, writeConcern: WriteConcern.Acknowledged);
                                gradeRecordList.AddLast(gradeRecord);
                                mallcardlist.AddLast(mallcard);
                            }
                        }
                    }
                    // mallcardmobiledic.Add(um.Mobile, 0);
                }

                l = "用户导入数据条数" + newuserlist.Count;
                //Console.WriteLine(l);
                swaplogList.AddLast(new SwapLog() { ToMallID = mallid, Message = l });

                l = "会员导入数据条数" + mallcardlist.Count;
                //Console.WriteLine(l);
                swaplogList.AddLast(new SwapLog() { ToMallID = mallid, Message = l });

                if (newuserlist.Count > 0)
                {
                    LinkedList<User> pplist = new LinkedList<User>();
                    foreach (var d in newuserlist)
                    {
                        pplist.AddLast(d);
                        if (pplist.Count > 10000)
                        {
                            await userRepo.InsertBatchAsync(pplist);
                            pplist.Clear();
                        }
                    }
                    if (pplist.Count > 0)
                    {
                        await userRepo.InsertBatchAsync(pplist);
                        pplist.Clear();
                    }
                    //await userRepo.InsertBatchAsync(newuserlist);
                }
                if (newusersnsinfolist.Count > 0)
                {
                    LinkedList<UserSNSInfo> pplist = new LinkedList<UserSNSInfo>();
                    foreach (var d in newusersnsinfolist)
                    {
                        pplist.AddLast(d);
                        if (pplist.Count > 10000)
                        {
                            await userSNSInfoRepo.InsertBatchAsync(pplist);
                            pplist.Clear();
                        }
                    }
                    if (pplist.Count > 0)
                    {
                        await userSNSInfoRepo.InsertBatchAsync(pplist);
                        pplist.Clear();
                    }
                    //await userSNSInfoRepo.InsertBatchAsync(newusersnsinfolist);
                }

                if (userInfolist.Count > 0)
                {
                    LinkedList<UserInfo> pplist = new LinkedList<UserInfo>();
                    foreach (var d in userInfolist)
                    {
                        pplist.AddLast(d);
                        if (pplist.Count > 10000)
                        {
                            await userInfoRepo.InsertBatchAsync(pplist);
                            pplist.Clear();
                        }
                    }
                    if (pplist.Count > 0)
                    {
                        await userInfoRepo.InsertBatchAsync(pplist);
                        pplist.Clear();
                    }
                    //await userSNSInfoRepo.InsertBatchAsync(newusersnsinfolist);
                }

                if (swaplogList.Count > 0)
                {
                    LinkedList<SwapLog> ll = new LinkedList<SwapLog>();
                    foreach (var sl in swaplogList)
                    {
                        ll.AddLast(sl);
                        if (ll.Count > 10000)
                        {
                            await swapLogRepo.InsertBatchAsync(ll);
                            ll.Clear();
                        }
                    }
                    if (ll.Count > 0)
                    {
                        await swapLogRepo.InsertBatchAsync(ll);
                        ll.Clear();
                    }
                }
                if (mallcardlist.Count > 0)
                {
                    LinkedList<MallCard> ll = new LinkedList<MallCard>();
                    foreach (var sl in mallcardlist)
                    {
                        ll.AddLast(sl);
                        if (ll.Count > 10000)
                        {
                            await mallCardRepo.InsertBatchAsync(ll);
                            ll.Clear();
                        }
                    }
                    if (ll.Count > 0)
                    {
                        await mallCardRepo.InsertBatchAsync(ll);
                        ll.Clear();
                    }
                }
                if (gradeRecordList.Count > 0)
                {
                    LinkedList<GradeRecord> ll = new LinkedList<GradeRecord>();
                    foreach (var sl in gradeRecordList)
                    {
                        ll.AddLast(sl);
                        if (ll.Count > 10000)
                        {
                            await gradeRecordRepo.InsertBatchAsync(ll);
                            ll.Clear();
                        }
                    }
                    if (ll.Count > 0)
                    {
                        await gradeRecordRepo.InsertBatchAsync(ll);
                        ll.Clear();
                    }
                }
            }
        }

        /// <summary>
        /// 根据上一级获取指定的区域列表
        /// </summary>     
        /// <param name="parentId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRegionListByParentId(int? parentId)
        {
            List<Region> list = new List<Region>();
            if (parentId.HasValue && parentId > 0)
            {
                var slist = await regionRepo.GetListAsync(x => x.ParentID == parentId.Value && x.Status==1, null, t => t.ID);
                list = slist.ToList();
            }
            return Json(new { total = list.Count(), List = list });
        }

        /// <summary>
        /// 根据上一级获取指定的区域列表
        /// </summary>     
        /// <param name="parentId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetOptionsListByCode(long mid, string code, string name, string subcode, int level)
        {
            List<LastMultiLevelLinkageViewModel> list = new List<LastMultiLevelLinkageViewModel>();
            if (!string.IsNullOrEmpty(code))
            {
                var mallcardsetting = await mallCardSettingRepo.GetAsync(x => x.MallID == mid);
                if (mallcardsetting != null)
                {
                    List<MallCardFieldsSetting> mallcardfieldssettinglist = new List<MallCardFieldsSetting>();
                    if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                    {
                        mallcardfieldssettinglist.AddRange(mallcardsetting.RequiredFieldsList);
                    }
                    if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                    {
                        mallcardfieldssettinglist.AddRange(mallcardsetting.ProfileFieldsList);
                    }

                    if (mallcardfieldssettinglist != null && mallcardfieldssettinglist.Count > 0)
                    {
                        var field = mallcardfieldssettinglist.FirstOrDefault(t => t.Type == MallCardFieldsType.MultiLevelLinkage && t.Name == name);
                        if (field != null)
                        {
                            var mllist = JsonConvert.DeserializeObject<List<MultiLevelLinkageViewModel>>(field.Options);

                            if (mllist != null && mllist.Count > 0)
                            {
                                var mlObj = new MultiLevelLinkageViewModel();
                                switch (level)
                                {
                                    case 1:
                                        mlObj = mllist.FirstOrDefault(t => t.Code == code);
                                        if (mlObj != null && mlObj.Sub != null && mlObj.Sub.Count > 0)
                                        {
                                            mlObj.Sub.ForEach(t => list.Add(new LastMultiLevelLinkageViewModel()
                                            {
                                                Code = t.Code,
                                                Name = t.Name
                                            }));
                                        }
                                        break;
                                    case 2:
                                        mlObj = mllist.FirstOrDefault(t => t.Code == code);
                                        if (mlObj != null && mlObj.Sub != null && mlObj.Sub.Count > 0)
                                        {
                                            var subMlObj = mlObj.Sub.FirstOrDefault(t => t.Code == subcode);
                                            if (subMlObj != null && subMlObj.Sub != null && subMlObj.Sub.Count > 0)
                                            {
                                                list = subMlObj.Sub;
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                    }
                }
                //var slist = await regionRepo.GetListAsync(x => x.ParentID == parentId.Value, null, t => t.ID);
                //list = slist.ToList();
            }
            return Json(new { total = list.Count(), List = list });
        }

        /// <summary>
        /// 根据上一级获取指定的区域列表
        /// </summary>
        /// <param name="code"></param>
        /// <param name="subcode"></param>
        /// <param name="level"></param>
        /// <param name="objStr"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetDiyListByCode(string code, string subcode, int level, string objStr)
        {
            List<LastMultiLevelLinkageViewModel> list = new List<LastMultiLevelLinkageViewModel>();
            if (!string.IsNullOrEmpty(code))
            {
                var mllist = JsonConvert.DeserializeObject<List<MultiLevelLinkageViewModel>>(objStr);

                if (mllist != null && mllist.Count > 0)
                {
                    var mlObj = new MultiLevelLinkageViewModel();
                    switch (level)
                    {
                        case 1:
                            mllist.ForEach(t => list.Add(new LastMultiLevelLinkageViewModel()
                            {
                                Code = t.Code,
                                Name = t.Name
                            }));
                            break;
                        case 2:
                            mlObj = mllist.FirstOrDefault(t => t.Code == code);
                            if (mlObj != null && mlObj.Sub != null && mlObj.Sub.Count > 0)
                            {
                                mlObj.Sub.ForEach(t => list.Add(new LastMultiLevelLinkageViewModel()
                                {
                                    Code = t.Code,
                                    Name = t.Name
                                }));
                            }
                            break;
                        case 3:
                            mlObj = mllist.FirstOrDefault(t => t.Code == code);
                            if (mlObj != null && mlObj.Sub != null && mlObj.Sub.Count > 0)
                            {
                                var subMlObj = mlObj.Sub.FirstOrDefault(t => t.Code == subcode);
                                if (subMlObj != null && subMlObj.Sub != null && subMlObj.Sub.Count > 0)
                                {
                                    list = subMlObj.Sub;
                                }
                            }
                            break;
                    }
                }
            }
            return Json(new { total = list.Count(), List = list });
        }


        public ActionResult UploadPosImage()
        {
            string imagePath = "";
            try
            {
                string filePath = Request.GetServerMapPath(string.Format("/Temp/{0}{1}.jpg", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(100)));
                var formFile = Request.Form.Files["__source"];
                formFile.SaveAs(filePath);
                //foreach (string fieldName in Request.Form.Files.AllKeys)
                //{
                //    if (fieldName == "__source")
                //    {
                //        var file = Request.Form.Files[fieldName];
                //        file.SaveAs(filePath);
                //    }
                //}
                imagePath = Util.UploadClient.Upload(new string[] { filePath });
                var fileObj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(imagePath);
                if ((bool)fileObj.success)
                {
                    imagePath = fileObj.filePath;
                }
                else
                {
                    return Json(new { success = false, err = "图片上传失败" });
                }
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = "图片上传异常" });
            }
            return Json(new { success = true, path = imagePath });
        }

        #region 拍照积分设置导入商户
        /// <summary>
        /// 拍照积分设置导入商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> ImportPosTicketShop(long mallID)
        {
            var upLoadFile = Request.Form.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            #region 上传Excel文件类型校验
            if (upLoadFile == null || upLoadFile.Length <= 0)
            {
                return Json(new { Code = 2, Message = "未找到或上传的文件为空，请重试！" });
            }
            string fileType = upLoadFile.FileName.Substring(upLoadFile.FileName.LastIndexOf(".") + 1) + ";";
            if ("xlsx;xls;csv;".IndexOf(fileType) < 0)
            {
                return Json(new { Code = 676, Message = "上传的文件格式有误，需第一列为“ID”的excel文件" });
            }

            #endregion

            string filePath = Request.GetServerMapPath(string.Format("/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            await upLoadFile.SaveAsAsync(filePath);


            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "拍照积分商户", true);

            if (dt == null || dt.Rows.Count < 1)
            {
                return Json(new { Code = 0, Message = "数据格式不正确，请参考模板" });
            }

            //在excel中的当前行数
            int index = 2;
            //注：商户列表中导出有双头（故意做的），此处兼容掉
            if (dt != null && dt.Rows.Count >= 1 && dt.Rows[0][0].ToString().ToUpper() == "ID") { dt.Rows.RemoveAt(0); index += 1; }
            if (dt == null || dt.Rows.Count <= 1) { return Json(new { Code = 1, Message = "成功", Data = new Models.ImportPosTicketShopModel() }); }

            #region 将DataTable转换成指定的集合对象
            List<Models.ImportVerifyShop_In> posTicketShopIDList = new List<Models.ImportVerifyShop_In>();
            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    var columnName = dt.Columns[0].ColumnName;
                    object value = row[nameof(Models.ImportVerifyShop_In.ID)];
                    //不能为空（-1 表示 空值）
                    if (value == null || string.IsNullOrWhiteSpace(value.ToString())) { posTicketShopIDList.Add(new Models.ImportVerifyShop_In() { ID = -1 }); continue; }
                    long id = 0;
                    if (!long.TryParse(value.ToString(), out id)) { return Json(new { Code = 3, Message = string.Format("第 {0} 行的“{1}”：{2} 格式错误", index, columnName, value) }); }

                    posTicketShopIDList.Add(new Models.ImportVerifyShop_In() { ID = id });

                    index++;
                }
            }
            catch { return Json(new { Code = 3, Message = "上传的文件格式有误，需第一列为“ID”的excel文件" }); }
            #endregion

            //导入结果集合
            Models.ImportPosTicketShopModel posTicketShopModel = new Models.ImportPosTicketShopModel()
            {
                Succ_PosTicketShopList = new List<Models.ImportPosTicketShop_Out>(posTicketShopIDList.Count),
                Fail_PosTicketShopList = new List<Models.ImportPosTicketShop_Out>(posTicketShopIDList.Count)
            };

            //获取上传商户ID集合对应的商户信息
            var shopList = await shopRepo.GetListByIds(mallID, posTicketShopIDList.Select(x => x.ID).ToList());
            var shopDic = shopList.ToDictionary(x => x.ID);
            foreach (var posTicketShopID in posTicketShopIDList)
            {
                Shop shop = null;
                shopDic.TryGetValue(posTicketShopID.ID, out shop);

                #region 商户状态判断
                if (shop == null || shop.Status == Mall.Enum.Status.Deleted)
                {
                    posTicketShopModel.Fail_PosTicketShopList.Add(new Models.ImportPosTicketShop_Out() { ShopID = posTicketShopID.ID, Message = "商户不存在或已删除" });
                    continue;
                }
                if (shop.Status == Mall.Enum.Status.Freezed)
                {
                    posTicketShopModel.Fail_PosTicketShopList.Add(new Models.ImportPosTicketShop_Out() { ShopID = posTicketShopID.ID, Message = "商户已冻结" });
                    continue;
                }
                #endregion

                #region 重复判断
                var verifyShop = posTicketShopModel.Succ_PosTicketShopList.FirstOrDefault(x => x.ShopID == posTicketShopID.ID);
                if (verifyShop != null)
                {
                    posTicketShopModel.Fail_PosTicketShopList.Add(new Models.ImportPosTicketShop_Out() { ShopID = posTicketShopID.ID, Message = "商户重复，已合并" });
                    continue;
                }
                #endregion

                posTicketShopModel.Succ_PosTicketShopList.Add(new Models.ImportPosTicketShop_Out() { ShopID = posTicketShopID.ID, ShopName = shop.Name, Message = "成功" });
            }

            //总数量
            posTicketShopModel.SumCount = posTicketShopIDList.Count;
            //失败的数量
            posTicketShopModel.FailCount = posTicketShopModel.Fail_PosTicketShopList.Count;
            //导入成功的数量
            posTicketShopModel.SuccessCount = posTicketShopModel.Succ_PosTicketShopList.Count;

            return Json(new { Code = 1, Data = posTicketShopModel });
        }
        #endregion

        #region {拍照积分小票识别结果查询}
        /// <summary>
        /// 根据RefID查询小票识别结果
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetReceiptDiscernResultByRefID(long mallID, long refID)
        {
            var rdr = await receiptDiscernResultRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status == Status.Normal);
            return Json(new { success = true, data = rdr });
        }
        #endregion

        /// <summary>
        /// 获取商家列表数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="shopIDList">需要排除的商户集合</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopListBySampleVerify(long? mallId, string name, List<long> shopIDList)
        {
            List<object> dataList = new List<object>();
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == mallId);
            var shopList = await shopRepo.GetShopListBySampleVerify(mallId, name, shopIDList);
            if (shopList != null)
            {
                foreach (var shop in shopList)
                {
                    var isBonusShop = true;
                    if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(shop.ID))
                    {
                        isBonusShop = false;
                    }
                    dataList.Add(new
                    {
                        ID = shop.ID,
                        Name = shop.Name,
                        //Floor = shop.FloorName,
                        Logo = shop.Logo ?? "",
                        IsBonusShop = isBonusShop
                    });
                }
            }
            return Json(new { total = shopList.Count(), shops = dataList });
        }
    }
}