using System.Data;
using System.Web;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.Import;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Mall.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 数据导入控制器
    /// </summary>
    public class ImportController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 第三方券管理服务
        /// </summary>
        private static ThirdPartyVCodeService tpvcService = new ThirdPartyVCodeService();

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 卡券系统配置服务
        /// </summary>
        private static CouponConfigService ccService = new CouponConfigService();

        /// <summary>
        /// 后台发券服务
        /// </summary>
        private static MPPutInCouponService mppicService = new MPPutInCouponService();

        /// <summary>
        /// CMS服务
        /// </summary>
        private static readonly CMSService cmsService = new CMSService();

        /// <summary>
        /// 文件存储根目录
        /// </summary>
        private string path = "upload";

        #endregion

        #region 导入第三方VCode

        /// <summary>
        /// 导入第三方VCode
        /// </summary>
        /// <param name="cvrid">券模板ID</param>
        /// <param name="ruleNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> ImportThirdVCode(long cvrid, string ruleNo)
        {
            //判断是否登录
            if (currentUser == null)
            {
                return Json(new Result() { Code = Code.NotLogin, Message = Code.NotLogin.Description() });
            }

            var file = Request.Form.Files["FileData"];

            #region 上传Excel文件类型校验
            var excelTypeCheckResult = ExcelUtil.ExcelTypeCheck(file);
            if (excelTypeCheckResult.Code != Code.Success) { return Json(excelTypeCheckResult); }
            #endregion

            path += "/ThirdVCode";
            System.Data.DataTable dt = ExcelUtil.ConvertDataTable(file, System.Web.HttpContext.Current.Server, path);

            if (dt == null)
            {
                return Json(new Result() { Code = Code.FileNotEmpty, Message = Code.FileNotEmpty.Description() });
            }

            var VCodeList = ModelConvertHelper<VCode>.ConvertToModel(dt);

            //总数量
            int sumCount = 0;
            //失败的数量
            int failCount = 0;
            //失败的券码集合
            List<Coupon.API.ContractModel.DTO.V1.Rule.FailVCode> failList = new List<Coupon.API.ContractModel.DTO.V1.Rule.FailVCode>();
            //导入成功的数量
            int successCount = 0;


            #region 调用卡券内部service新增第三方券码
            //分批次调用，每次最多可新增的券码条数
            int maxCount = 200;
            var thirdVCodeAddRequest = new Coupon.API.ContractModel.DTO.V1.Rule.ThirdVCodeBatchAddParam()
            {
                CardVoucherRuleID = cvrid,
                MallID = MallID,
                OperateID = currentUser.ID,
                OperateName = currentUser.Name,
                VCodeList = new List<Coupon.API.ContractModel.DTO.V1.Rule.VCode>()
            };
            int index = 0;
            try
            {
                foreach (var vCodeItem in VCodeList)
                {
                    thirdVCodeAddRequest.VCodeList.Add(new Coupon.API.ContractModel.DTO.V1.Rule.VCode() { Code = vCodeItem.Code });
                    index++;
                    if ((index > 0 && index % maxCount == 0) || index == VCodeList.Count)
                    {
                        var thirdVCodeAddResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.ThirdVCodeBatchAddAsync(thirdVCodeAddRequest);
                        thirdVCodeAddRequest.VCodeList = new List<Coupon.API.ContractModel.DTO.V1.Rule.VCode>();
                        if (thirdVCodeAddResponse.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            sumCount += thirdVCodeAddResponse.Data.SumCount;
                            failCount += thirdVCodeAddResponse.Data.FailureCount;
                            if (thirdVCodeAddResponse.Data.FailureList != null)
                            {
                                failList.AddRange(thirdVCodeAddResponse.Data.FailureList);
                            }
                            successCount += thirdVCodeAddResponse.Data.SuccessCount;
                        }
                        else
                        {
                            //表示第一次就报错了，后面无需再执行
                            if (sumCount == 0)
                            {
                                return Json(new Result() { Code = (Enum.Code)thirdVCodeAddResponse.Code, Message = thirdVCodeAddResponse.Message });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new Result() { Code = Code.Unknown, Message = "导入数据异常，请确认Excel内容符合规范后重新导入" });
            }
            #endregion

            #region 结果集XSS校验
            foreach (var fail in failList)
            {
                if (fail.VCode == null || CouponBusiness.VCodeFormatCheck(fail.VCode.Code))
                {
                    continue;
                }
                fail.VCode.Code = Microsoft.Security.Application.Sanitizer.GetSafeHtmlFragment(fail.VCode.Code);
            }
            #endregion

            return Json(new { Code = Code.Success, Message = Code.Success.Description(), data = failList, ocount = sumCount, rpeatCount = 0, errCount = failCount, suCount = successCount });
        }

        #endregion

        #region 导入后台发券用户信息

        /// <summary>
        /// 导入后台发券用户信息
        /// </summary>
        /// <param name="title">后台发券标题</param>
        /// <param name="desc">备注</param>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_MPPutInCouponEdit)]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<JsonResult> ImportMPPutInCouponUserInfo(string title, string desc, long mppicrID = 0)
        {

            var result = new MPResponse<List<MPPutInCouponInfo>>();

            if (string.IsNullOrEmpty(title))
            {
                result.Code = Code.TitleNotEmpty;
                result.Message = result.Code.Description();
                return Json(result);
            }

            #region 数据获取
            MPResponse<List<MPPutInCouponInfo>> getDataResult = await MPPICUIGetData(Request, mppicrID);
            if (getDataResult.Code != Code.Success)
            {
                return Json(getDataResult);
            }
            List<MPPutInCouponInfo> infoEntityList = getDataResult.Data;
            #endregion

            #region 数据去重
            var infoEntityList_Transfer = new List<MPPutInCouponInfo>();
            var entityList = new List<MPPutInCouponInfo>();
            foreach (var item in infoEntityList)
            {
                var item1 = new MPPutInCouponInfo();
                if (item.UserID == 0 && string.IsNullOrWhiteSpace(item.PhoneNumber) && string.IsNullOrWhiteSpace(item.CardNumber))
                {
                    continue;
                }
                item1.UserID = item.UserID;
                item.MallID = MallID;
                item1.MallID = MallID;
                item.CardNumber = string.IsNullOrWhiteSpace(item.CardNumber) ? null : item.CardNumber.Trim();
                item1.CardNumber = item.CardNumber;
                item.PhoneNumber = string.IsNullOrWhiteSpace(item.PhoneNumber) ? null : item.PhoneNumber.Trim();
                item1.PhoneNumber = item.PhoneNumber;
                infoEntityList_Transfer.Add(item);

                entityList.Add(item1);
            }

            if (infoEntityList_Transfer.Count == 0)
            {
                return Json(new MPResponse() { Code = Code.FileNotEmpty, Message = Code.FileNotEmpty.Description() });
            }
            infoEntityList_Transfer = infoEntityList_Transfer.Where((x, f) => infoEntityList_Transfer.FindIndex(z => z.PhoneNumber == x.PhoneNumber && z.UserID == x.UserID && z.CardNumber == x.CardNumber) == f).ToList();
            entityList = entityList.Where((x, f) => entityList.FindIndex(z => z.PhoneNumber == x.PhoneNumber && z.UserID == x.UserID && z.CardNumber == x.CardNumber) == f).ToList();

            infoEntityList = infoEntityList_Transfer;
            #endregion

            //查找所有已经上传投放对象
            if (mppicrID != 0)
            {
                var infoList = await mppicService.GetPutInfoList(mallid: MallID, mppicrid: mppicrID);
                if (infoList != null && infoList.Count > 0)
                {
                    var infoEntityList_Noraml = new List<MPPutInCouponInfo>();//未重复的数据
                                                                              //筛选不重复的数据
                    foreach (var item in infoEntityList)
                    {
                        var findEn = infoList.Find(x => x.UserID == item.UserID && x.PhoneNumber == item.PhoneNumber && x.CardNumber == item.CardNumber);
                        if (findEn == null)
                        {
                            infoEntityList_Noraml.Add(item);
                        }
                    }
                    infoEntityList = infoEntityList_Noraml;
                }
            }

            if (mppicrID == 0)
            {
                if (infoEntityList != null && infoEntityList.Count > 0)
                {
                    #region 生成后台券发放模板数据

                    var mppicr = new MPPutInCouponRule();
                    mppicr.CreateID = Identity.CMSUser.ID;
                    mppicr.CreateName = Identity.CMSUser.RealName;
                    mppicr.IsRightAway = true;
                    mppicr.MallID = MallID;
                    mppicr.PutInObject = MPSendCouponObject.Custom;
                    mppicr.PutInState = MPPutInState.Ready;
                    mppicr.Title = title;
                    mppicr.Desc = desc;

                    #endregion

                    //新增[后台发券模板]
                    var data = await mppicService.AddMPPutInCouponRule(mppicr, infoEntityList);
                    mppicrID = data.Data;
                }
            }
            else
            {
                if (infoEntityList != null && infoEntityList.Count > 0)
                {
                    //再次补全后台发券详情
                    infoEntityList.ForEach(x => x.MPPutInCouponRuleID = mppicrID);
                    bool isSaveInfo = true;//是否存储详细信息；
                    bool isPutCouponSuccess = true;//投放库存是否成功
                    var putCouponLess = "";//库存不足的券
                    //查找后台发券主表信息
                    var ruleEntity = await mppicService.GetMPPutInRuleById(id: mppicrID, MallID);
                    if (ruleEntity == null)
                    {
                        result.Code = Code.DataError;
                        result.Message = result.Code.Description();
                        return Json(result);
                    }
                    //备份的投放数据
                    var backUpsList = new List<PutCouponBackups>();

                    //查找已经投放用户数量
                    var tfCount = await cvrService.CountUser(mallID: ruleEntity.MallID, id: mppicrID);

                    if (ruleEntity.PICMList != null && ruleEntity.PICMList.Count > 0)
                    {
                        var normalList = ruleEntity.PICMList.FindAll(x => x.State == State.Normal);
                        if (normalList != null && normalList.Count > 0)
                        {

                            //本次投放的量 infoEntityList.Count
                            int totalCount = Convert.ToInt32(tfCount + infoEntityList.Count);

                            int index = 1;

                            #region 获取券投放信息

                            var opeParamList = new List<PutInCouponEntity>();

                            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
                            {
                                MallID = MallID,
                                PICMIDList = normalList.Select(x => x.PutInCouponManageID).ToList()
                            };

                            var PutInCouponManageList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

                            #endregion

                            foreach (var item in normalList)
                            {
                                var putManageEn = PutInCouponManageList.Data.Where(x => x.ID == item.PutInCouponManageID).FirstOrDefault();//  await mppicService.GetCouponManageByID(id: item.PutInCouponManageID);
                                if (putManageEn.State == Mc.CouponCenter.Enum.State.Normal)
                                {
                                    //修改券投放
                                    Dictionary<long, int> picmEpMaxGet = new Dictionary<long, int>();
                                    picmEpMaxGet.Add(item.PutInCouponManageID, -1);

                                    //var updateResult = await mppicService.UpdateCouponPutIn(mppicrID, ruleEntity.Title, item.PutInCouponManageID, ruleEntity.MallID, putManageEn.EPMaxGet * totalCount, Identity.CMSUser.ID, Identity.CMSUser.RealName, putManageEn.EPMaxGet);
                                    var updateResult = await mppicService.UpdateCouponPutInNew(ruleEntity, ruleEntity.Title, ruleEntity.Desc, picmEpMaxGet, totalCount, Identity.CMSUser.ID, Identity.CMSUser.RealName);
                                    if (updateResult.Code == Code.Success) //投放成功
                                    {
                                        var backUpsEn = new PutCouponBackups();
                                        backUpsEn.EPMaxGet = putManageEn.EPMaxGet;
                                        backUpsEn.MallID = ruleEntity.MallID;
                                        backUpsEn.MPPICRID = mppicrID;
                                        backUpsEn.PICMID = putManageEn.ID;
                                        backUpsEn.StoreCount = Convert.ToInt32(tfCount);
                                        backUpsEn.Title = ruleEntity.Title;
                                        backUpsEn.UpdateId = ruleEntity.UpdateID;
                                        backUpsEn.UpdateName = ruleEntity.UpdateName;
                                        backUpsList.Add(backUpsEn);
                                    }
                                    else
                                    {
                                        putCouponLess = "【" + updateResult.Data + "】," + updateResult.Message;
                                        isSaveInfo = false;
                                        isPutCouponSuccess = false;
                                        break;
                                    }
                                    if (index == 1)
                                    {
                                        infoEntityList.ForEach(x => x.Rank = index);
                                        if (putManageEn != null)
                                        {
                                            infoEntityList.ForEach(x => x.CardVoucherRuleID = putManageEn.CardVoucherRuleID);
                                        }
                                    }
                                    else
                                    {
                                        entityList.ForEach(x => x.CardVoucherRuleID = 0);
                                        var thirdEn = entityList;
                                        thirdEn.ForEach(x => x.Rank = index);
                                        thirdEn.ForEach(x => x.MPPutInCouponRuleID = mppicrID);
                                        if (putManageEn != null)
                                        {
                                            thirdEn.ForEach(x => x.CardVoucherRuleID = putManageEn.CardVoucherRuleID);
                                        }
                                        infoEntityList.AddRange(thirdEn);
                                    }
                                    index++;
                                }
                            }
                        }
                    }
                    if (!isPutCouponSuccess)
                    {
                        var failResult = await MPPICUIFailHandle(backUpsList, ruleEntity, tfCount, putCouponLess);
                        return Json(failResult);
                    }
                    if (isSaveInfo)
                    {
                        //新增数据
                        await mppicService.AddMPPutInCouponInfoList(infoEntityList, MallID, Identity.CMSUser.ID, Identity.CMSUser.RealName);
                        //更新投放状态
                        await mppicService.UpdatePutInStateToSave(MallID, mppicrID, Identity.CMSUser.ID, Identity.CMSUser.RealName);
                    }
                }
            }
            result = await mppicService.GetByMPPutInCouponInfoPageList(new MPPutInCouponInfo() { MallID = MallID, MPPutInCouponRuleID = mppicrID });
            result.Page = new Pager().GetJumperForAjax(1, 10, result.Count, "Edit.UserInfo_PageSelect({0})");

            //返回数据
            return Json(result);
        }

        #region 获取后台发券批量上传用户的数据
        /// <summary>
        /// 获取后台发券批量上传用户的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<MPResponse<List<MPPutInCouponInfo>>> MPPICUIGetData(Microsoft.AspNetCore.Http.HttpRequest request, long mppicrID)
        {
            MPResponse<List<MPPutInCouponInfo>> result = new MPResponse<List<MPPutInCouponInfo>>();

            //获取文件流
            var file = request.Form.Files["FileData"];
            path += "/MPPutInCoupon";
            System.Data.DataTable dt = ExcelUtil.ConvertDataTable(file, System.Web.HttpContext.Current.Server, path);
            if (dt == null || dt.Rows.Count == 0)
            {
                result.Code = Code.FileNotEmpty;
                result.Message = result.Code.Description();
                return result;
            }

            #region 模板验证
            MPResponse columnCheck = MPPICUIColumnCheck(dt);
            if (columnCheck.Code != Code.Success)
            {
                result.Code = columnCheck.Code;
                result.Message = columnCheck.Message;
                return result;
            }
            #endregion

            //把DataTable转换为实体
            var infoEntityList = ModelConvertHelper<MPPutInCouponInfo>.ConvertToModel(dt);

            #region 数据简单校验
            if (infoEntityList.Count > 10000)
            {
                result.Code = Code.DataOverflow;
                result.Message = "上传失败，最多只可上传10000条数据！";
                return result;
            }

            //后台发券用户导入的xss校验
            MPPICUIXss(infoEntityList);

            var findLenth = infoEntityList.Find(x => string.IsNullOrEmpty(x.CardNumber) == false && x.CardNumber.Length > 20);
            if (findLenth != null)
            {
                var mess = "";
                if (!string.IsNullOrEmpty(findLenth.PhoneNumber))
                {
                    mess += ",手机号:" + findLenth.PhoneNumber;
                }
                if (!string.IsNullOrEmpty(findLenth.CardNumber))
                {
                    mess += ",会员卡号:" + findLenth.CardNumber;
                }
                if (findLenth.UserID > 0)
                {
                    mess += ",用户ID:" + findLenth.UserID;
                }
                if (mess.IndexOf(',') == 0)
                {
                    mess = mess.Substring(1);
                }

                result.Code = Code.DataOverflow;
                result.Message = "上传失败，存在会员卡号过长的数据！最长长度20," + mess;
                return result;
            }

            if (mppicrID > 0)
            {
                var infoCount = await mppicService.GetPutInfoListCount(mallId: MallID, mpPicRid: mppicrID);
                if ((infoEntityList.Count + infoCount) > 10000)
                {
                    result.Code = Code.DataOverflow;
                    result.Message = "上传失败，最多只可上传10000条数据！";
                    return result;
                }
            }

            if (mppicrID > 0)
            {
                var ruleEn1 = await mppicService.GetMPPutInRuleById(mppicrID, MallID);
                if (ruleEn1 == null)
                {
                    result.Code = Code.DataError;
                    result.Message = result.Code.Description();
                    return result;
                }
                if (ruleEn1.PutInState != MPPutInState.Ready && ruleEn1.PutInState != MPPutInState.Lock)
                {
                    result.Code = Code.Failure;
                    result.Message = "上传失败，已经在投放中,不能上传数据";
                    return result;
                }
            }
            #endregion

            result.Code = Code.Success;
            result.Data = infoEntityList;
            return result;
        }
        #endregion

        #region 后台发券用户批量导入的列模板校验
        /// <summary>
        /// 后台发券用户批量导入的列模板校验
        /// </summary>
        /// <param name="dt">批量导入数据</param>
        /// <returns></returns>
        private MPResponse MPPICUIColumnCheck(DataTable dt)
        {
            bool isUserID = false;
            bool isPhoneNumber = false;
            bool isCardNumber = false;
            foreach (DataColumn item in dt.Columns)
            {
                switch (item.ColumnName)
                {
                    case "UserID":
                        isUserID = true;
                        break;
                    case "PhoneNumber":
                        isPhoneNumber = true;
                        break;
                    case "CardNumber":
                        isCardNumber = true;
                        break;
                }
            }

            if (!isUserID || !isPhoneNumber || !isCardNumber)
            {
                return new MPResponse() { Code = Code.FileTemplateError, Message = Code.FileTemplateError.Description() };
            }

            return new MPResponse() { Code = Code.Success };
        }
        #endregion

        #region 后台发券用户导入的xss校验
        /// <summary>
        /// 后台发券用户导入的xss校验
        /// </summary>
        /// <param name="infoEntityList"></param>
        private void MPPICUIXss(List<MPPutInCouponInfo> infoEntityList)
        {
            foreach (var info in infoEntityList)
            {
                if (!string.IsNullOrWhiteSpace(info.PhoneNumber))
                {
                    info.PhoneNumber = Microsoft.Security.Application.Sanitizer.GetSafeHtmlFragment(info.PhoneNumber);
                }
                if (!string.IsNullOrWhiteSpace(info.CardNumber))
                {
                    info.CardNumber = Microsoft.Security.Application.Sanitizer.GetSafeHtmlFragment(info.CardNumber);
                }
            }
        }
        #endregion

        #region 上传失败的数据操作
        /// <summary>
        /// 上传失败的数据操作
        /// </summary>
        /// <param name="backUpsList"></param>
        /// <param name="ruleEntity"></param>
        /// <param name="tfCount"></param>
        /// <param name="putCouponLess"></param>
        /// <returns></returns>
        private async Task<MPResponse> MPPICUIFailHandle(List<PutCouponBackups> backUpsList, MPPutInCouponRule ruleEntity, long tfCount, string putCouponLess)
        {
            MPResponse result = new MPResponse();
            if (backUpsList.Count > 0)
            {
                //修改券投放
                Dictionary<long, int> picmEpMaxGet = new Dictionary<long, int>();
                backUpsList.ForEach(x =>
                {
                    picmEpMaxGet.Add(x.PICMID, -1);
                });

                await mppicService.UpdateCouponPutInNew(ruleEntity, ruleEntity.Title, ruleEntity.Desc, picmEpMaxGet, tfCount, Identity.CMSUser.ID, Identity.CMSUser.RealName);

            }
            result.Code = Code.DataOverflow;
            result.Message = "上传失败，" + putCouponLess;
            return result;
        }
        #endregion

        #endregion

        #region 券模板编辑导入核销商户
        /// <summary>
        /// 导入第三方VCode
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponEdit)]
        [HttpPost]
        public async Task<JsonResult> ImportVerifyShop(long mallID)
        {
            var file = Request.Form.Files["FileData"];

            #region 上传Excel文件类型校验
            var excelTypeCheckResult = ExcelUtil.ExcelTypeCheck(file);
            if (excelTypeCheckResult.Code != Code.Success)
            {
                if (excelTypeCheckResult.Code == Code.FileNotSpecifiedFormat) { excelTypeCheckResult.Message = "上传的文件格式有误，需第一列为“ID”的excel文件"; }
                return Json(excelTypeCheckResult);
            }
            #endregion

            path += "/VerifyShop";

            System.Data.DataTable dt = ExcelUtil.ConvertDataTable(file, System.Web.HttpContext.Current.Server, path);
            //在excel中的当前行数
            int index = 2;
            //注：商户列表中导出有双头（故意做的），此处兼容掉
            if (dt != null && dt.Rows.Count >= 1 && dt.Rows[0][0].ToString().ToUpper() == "ID") { dt.Rows.RemoveAt(0); index += 1; }
            if (dt == null || dt.Rows.Count == 0) { return Json(new Result<ImportVerifyShopModel>() { Code = Code.Success, Message = Code.Success.Description(), Data = new ImportVerifyShopModel() }); }

            #region 将DataTable转换成指定的集合对象
            List<ImportVerifyShop_In> VerifyShopIDList = new List<ImportVerifyShop_In>();
            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    var columnName = dt.Columns[0].ColumnName;
                    object value = row[nameof(ImportVerifyShop_In.ID)];
                    //不能为空（-1 表示 空值）
                    if (value == null || string.IsNullOrWhiteSpace(value.ToString())) { VerifyShopIDList.Add(new ImportVerifyShop_In() { ID = -1 }); continue; }
                    long id = 0;
                    if (!long.TryParse(value.ToString(), out id)) { return Json(new Result<ImportVerifyShopModel>() { Code = Code.ParameterError, Message = string.Format("第 {0} 行的“{1}”：{2} 格式错误", index, columnName, value) }); }

                    VerifyShopIDList.Add(new ImportVerifyShop_In() { ID = id });

                    index++;
                }
            }
            catch { return Json(new Result<ImportVerifyShopModel>() { Code = Code.ParameterError, Message = "上传的文件格式有误，需第一列为“ID”的excel文件" }); }
            #endregion

            //导入结果集合
            ImportVerifyShopModel verifyShopModel = new ImportVerifyShopModel()
            {
                Succ_VerifyShopList = new List<ImportVerifyShop_Out>(VerifyShopIDList.Count),
                Fail_VerifyShopList = new List<ImportVerifyShop_Out>(VerifyShopIDList.Count)
            };

            //获取上传商户ID集合对应的商户信息
            var shopList = await cmsService.GetShopListByIDs(VerifyShopIDList.Select(x => x.ID).ToList());
            var shopDic = shopList.ToDictionary(x => x.ID);
            foreach (var verifyShopID in VerifyShopIDList)
            {
                Shop shop = null;
                shopDic.TryGetValue(verifyShopID.ID, out shop);

                #region 商户状态判断
                if (shop == null || shop.Status == Mall.Enum.Status.Deleted)
                {
                    verifyShopModel.Fail_VerifyShopList.Add(new ImportVerifyShop_Out() { ShopID = verifyShopID.ID, Message = "商户不存在或已删除" });
                    continue;
                }
                if (shop.Status == Mall.Enum.Status.Freezed)
                {
                    verifyShopModel.Fail_VerifyShopList.Add(new ImportVerifyShop_Out() { ShopID = verifyShopID.ID, Message = "商户已冻结" });
                    continue;
                }
                #endregion

                #region 商户所属方判断
                if (shop.MallID != mallID)
                {
                    verifyShopModel.Fail_VerifyShopList.Add(new ImportVerifyShop_Out() { ShopID = verifyShopID.ID, Message = "项目中未找到此商户" });
                    continue;
                }
                #endregion

                #region 重复判断
                var verifyShop = verifyShopModel.Succ_VerifyShopList.FirstOrDefault(x => x.ShopID == verifyShopID.ID);
                if (verifyShop != null)
                {
                    verifyShopModel.Fail_VerifyShopList.Add(new ImportVerifyShop_Out() { ShopID = verifyShopID.ID, Message = "商户重复，已合并" });
                    continue;
                }
                #endregion

                verifyShopModel.Succ_VerifyShopList.Add(new ImportVerifyShop_Out() { MallID = shop.MallID, ShopID = verifyShopID.ID, ShopName = shop.Name, Message = "成功" });
            }

            //总数量
            verifyShopModel.SumCount = VerifyShopIDList.Count;
            //失败的数量
            verifyShopModel.FailCount = verifyShopModel.Fail_VerifyShopList.Count;
            //导入成功的数量
            verifyShopModel.SuccessCount = verifyShopModel.Succ_VerifyShopList.Count;

            return Json(new Result<ImportVerifyShopModel>() { Code = Code.Success, Data = verifyShopModel });
        }
        #endregion

        #region 备份投放前数据
        /// <summary>
        /// 备份投放前数据
        /// </summary>
        public class PutCouponBackups
        {
            /// <summary>
            /// 后台发券ID
            /// </summary>
            public long MPPICRID { get; set; }

            /// <summary>
            /// 后台发券Title
            /// </summary>
            public string Title { get; set; }

            /// <summary>
            /// 投放ID
            /// </summary>
            public long PICMID { get; set; }

            /// <summary>
            /// 后台发券商场
            /// </summary>
            public long MallID { get; set; }

            /// <summary>
            /// 投放数量
            /// </summary>
            public int StoreCount { get; set; }

            /// <summary>
            /// 修改人
            /// </summary>
            public long UpdateId { get; set; }

            /// <summary>
            /// 修改人名称
            /// </summary>
            public string UpdateName { get; set; }

            /// <summary>
            /// 没人最多领取
            /// </summary>
            public int EPMaxGet { get; set; }
        }
        #endregion

    }
}