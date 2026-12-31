package com.jd.mallcoo.custom.host.mp.web.controller;


import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.request.tgl.vic.*;
import com.jd.mallcoo.custom.contract.response.tgl.vic.AvailableSessionModel;
import com.jd.mallcoo.custom.contract.response.tgl.vic.VicReservationTableResult;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.taikoo.*;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.*;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.VicReservationQualificationRequest;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.*;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.*;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.vic.*;
import com.jd.mallcoo.custom.mpcore.service.custom.TaikooPointExchangeCouponService;
import com.jd.mallcoo.custom.mpcore.service.custom.TaikooService;
import com.jd.mallcoo.custom.mpcore.service.custom.vic.VicReservationService;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;


@RestController
@RequestMapping("/Taikoo")
@Api(tags = "太古里后台定制")
public class TaikooMpController extends BaseController {

    @Autowired
    TaikooService taikooService;
    @Autowired
    TaikooPointExchangeCouponService taikooPointExchangeCouponService;
    @Autowired
    VicReservationService vicReservationService;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @RequestMapping(value = "/GetMemberSyncRecordList", method = RequestMethod.POST)
    @ApiOperation("运通卡会员数据同步记录")
    @CheckPermission(PermissionList.TaikooLi_MemberSyncRecordList)
    public BizResult<Pager<TaikooMemberSyncRes>> getMemberSyncRecordList(@RequestBody MemberSyncRecordListReq request){
        return taikooService.getMemberSyncRecordList(request);
    }


    @RequestMapping(value = "/GetDoorConfigList", method = RequestMethod.POST)
    @ApiOperation("VIP门禁配置")
    @CheckPermission(PermissionList.TaikooLi_VIPDoorConfigList)
    public BizResult<Pager<GetVIPDoorConfigRes>> getDoorConfigList(@RequestBody DoorConfigListReq request){
        return taikooService.getDoorConfigList(request);
    }


    @RequestMapping(value = "/UpdateDoorConfig", method = RequestMethod.POST)
    @ApiOperation("更新门禁配置")
    @CheckPermission(PermissionList.TaikooLi_VIPDoorConfigEdit)
    public BizResult<Boolean> updateDoorConfig(@RequestBody UpdateDoorConfigReq request){
        return taikooService.updateDoorConfig(request);
    }


    @RequestMapping(value = "/DeleteDoorConfig", method = RequestMethod.POST)
    @ApiOperation("删除门禁配置")
    @CheckPermission(PermissionList.TaikooLi_VIPDoorConfigEdit)
    public BizResult<Boolean> deleteDoorConfig(@RequestBody IdRequest request){
        return taikooService.deleteDoorConfig(request);
    }

    @RequestMapping(value = "/GetOpenRecordList", method = RequestMethod.POST)
    @ApiOperation("开门记录")
    @CheckPermission(PermissionList.TaikooLi_VIPDoorRecordList)
    public BizResult<Pager<GetVIPDoorRecordRes>> getOpenRecordList(@RequestBody DoorRecordListReq request){
        return taikooService.getOpenRecordList(request);
    }

    @ApiOperation("获取日志")
    @RequestMapping(value = "/GetRecordLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.TaikooLi_VIPDoorRecordList)
    public BizResult<List<OperateLogDto>> getRecordLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> taikooService.getRecordLogs(x),request);
    }


    @ApiOperation("开门记录")
    @CheckPermission(PermissionList.TaikooLi_VIPDoorRecordListExport)
    @RequestMapping(value = "/DownloadRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadRecord(
            DoorRecordListReq request) throws Exception {
        request.setPageIndex(0);
        var data = taikooService.getOpenRecordList(request).getData();
        String fileName = "开门记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data.getData(), GetVIPDoorRecordRes.class, fileName);
    }

    //region 处理数据
    @RequestMapping(value = "/", method = RequestMethod.POST)
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入数据")
    @CheckPermission(PermissionList.TaikooLi_MemberSync_UpdateData)
    public BizResult<Boolean> UpdateData(MultipartFile file, @RequestParam Long mallID) throws IOException {

        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        var val = taikooService.importWhiteUser(inputStream, mallID);
        return new BizResult(val);
    }

    @RequestMapping(value = "/UpdateDataProvincialAreas", method = RequestMethod.POST)
    @ApiOperation("更新省市区数据")
    @CheckPermission(PermissionList.TaikooLi_MemberSync_UpdateData)
    public BizResult<Boolean> UpdateDataProvincialAreas(@RequestParam(name = "mallId", required = false)  Long mallID) {
        taikooService.updateDataProvincialAreas(mallID);
        return new BizResult(true);
    }

    //endregionUpdateData


    //region 积分兑换定制
    /**
     * 查询商场会员卡等级配置
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/MemberLevels")
    @CheckPermission(PermissionList.POC_MemberLevelConfig_View)
    public BizResult<List<CommonTreeRes>> memberLevels(@RequestBody BaseMallIDRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.memberLevels(x),request);
    }

    /**
     * 编辑卡级
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/SaveMemberLevel")
    @CheckPermission(PermissionList.POC_MemberLevelConfig_Manage)
    public BizResult<Boolean> saveMemberLevel(@RequestBody SaveMemberLevelRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.saveMemberLevel(x),request);
    }

    /**
     * 查询配置的卡级
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/memberLevel")
    public BizResult<MemberLevelDto> memberLevel(@RequestBody MemberLevelRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.memberLevel(x),request);
    }

    /**
     * 根据二级分类ID匹配项目
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/memberSpLevels")
    public BizResult<List<MemberSpLevelDto>> MemberSpLevels(@RequestBody MemberSpLevelsRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.memberSpLevels(x),request);
    }

    /**
     * 删除卡级
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/DelMemberLevel")
    @CheckPermission(PermissionList.POC_MemberLevelConfig_Manage)
    public BizResult<Boolean> delMemberLevel(@RequestBody DelMemberLevelRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.delMemberLevel(x),request);
    }

    /**
     * 冻结配置
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/FrozenMemberLevel")
    @CheckPermission(PermissionList.POC_MemberLevelConfig_Manage)
    public BizResult<Boolean> frozenMemberLevel(@RequestBody BaseIdRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.frozenMemberLevel(x),request);
    }

    /**
     * 查询积分兑换分类
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/CategoryList")
    public BizResult<List<CommonTreeRes>> categoryList(@RequestBody CategoryListRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.categoryList(x),request);
    }

    /**
     * 查询分类详情
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/CategoryDetail")
    public BizResult<ExchangeCouponCategoryDto> categoryDetail(@RequestBody BaseIdRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.categoryDetail(x),request);
    }

    /**
     * 编辑兑换分类
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/SaveCategory")
    @CheckPermission(PermissionList.POC_CouponCatalog_Manage)
    public BizResult<Boolean> saveCategory(@RequestBody SaveCategoryRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.saveCategory(x),request);
    }

    /**
     * 删除兑换分类
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/DelCategory")
    @CheckPermission(PermissionList.POC_CouponCatalog_Manage)
    public BizResult<Boolean> delCategory(@RequestBody BaseIdRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.delCategory(x),request);
    }

    /**
     * 冻结启用兑换分类
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/changeCategoryStatus")
    @CheckPermission(PermissionList.POC_CouponCatalog_Manage)
    public BizResult<Boolean> changeCategoryStatus(@RequestBody ChangeStatusRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.changeCategoryStatus(x),request);
    }


    /**
     * 积分兑券配置列表
     * @param req
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/ExchangeSettingList")
    @CheckPermission(PermissionList.POC_CouponDetail_List)
    public BizResult<Pager<ExchangeSettingDto>> exchangeSettingList(@RequestBody ExchangeSettingListRequest req) {
        return getResult(x -> taikooPointExchangeCouponService.exchangeSettingList(x), req);
    }

    /**
     * 编辑积分兑券配置
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/SaveExchangeSetting")
    @CheckPermission(PermissionList.POC_CouponDetail_Manage)
    public BizResult<Boolean> saveExchangeSetting(@RequestBody SaveExchangeSettingRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.saveExchangeSetting(x),request);
    }

    /**
     * 修改库存
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/ChangeStock")
    @CheckPermission(PermissionList.POC_CouponDetail_Manage)
    public BizResult<Boolean> changeStock(@RequestBody ChangeStockRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.changeStock(x),request);
    }


    /**
     * 查询积分兑换配置
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/ExchangeSetting")
    @CheckPermission(PermissionList.POC_CouponDetail_List)
    public BizResult<ExchangeSettingDto> exchangeSetting(@RequestBody BaseIdRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.exchangeSetting(x),request);
    }

    /**
     * 积分兑换配置 启用、禁用、删除
     * @param request
     * @return
     */
    @PostMapping("/PointExchangeCoupon/ChangeStatus")
    @CheckPermission(PermissionList.POC_CouponDetail_Manage)
    public BizResult<Boolean> changeStatus(@RequestBody ChangeStatusRequest request)
    {
        return getResult(x->taikooPointExchangeCouponService.changeStatus(x),request);
    }

    /**
     * 分页查询积分兑券订单列表
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/ExchangeOrderList")
    @CheckPermission(PermissionList.POC_CouponGrantRecord_List)
    public BizResult<Pager<ExchangeCouponOrderDto>> exchangeOrderList(@RequestBody ExchangeOrderListRequest request) {
        return getResult(x -> taikooPointExchangeCouponService.exchangeOrderList(x), request);
    }


    /**
     * 导出积分兑券订单列表
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/ExportExchangeOrderList")
    @CheckPermission(PermissionList.POC_CouponGrantRecord_Export)
    public BizResult exportExchangeOrderList(@RequestBody ExchangeOrderListRequest request) {
        return taikooPointExchangeCouponService.exportExchangeOrderList(request);
    }

    /**
     * 分页查询积分兑券订单列表
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/ExchangeRefundOrderList")
    public BizResult<Pager<ExchangeCouponOrderDto>> exchangeRefundOrderList(@RequestBody ExchangeOrderListRequest request) {
        return getResult(x -> taikooPointExchangeCouponService.exchangeRefundOrderList(x), request);
    }

    /**
     * 导出积分兑券退单列表
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/ExportExchangeRefundOrderList")
    public BizResult exportExchangeRefundOrderList(@RequestBody ExchangeOrderListRequest request) {
        return taikooPointExchangeCouponService.exportExchangeRefundOrderList(request);
    }


    /**
     * 保存礼品分组
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/SaveGiftGroupSetting")
    @CheckPermission(PermissionList.POC_CouponDetailGroup_Manage)
    public BizResult saveGiftGroupSetting(@RequestBody SaveGiftGroupSettingRequest request) {
        return taikooPointExchangeCouponService.saveGiftGroupSetting(request);
    }

    /**
     * 查看礼品分组
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/GetGiftGroupSetting")
    @CheckPermission(PermissionList.POC_CouponDetailGroup_Manage)
    public BizResult<GiftGroupSettingDto> getGiftGroupSetting(@RequestBody BaseIdRequest request) {
        return taikooPointExchangeCouponService.getGiftGroupSetting(request);
    }
    //endregion


    //region 积分通兑
    /**
     * 分页查询积分通兑订单列表
     * @param request
     * @return
     */
    @PostMapping(value = "/PointExchangeCoupon/BonusExchangeOrderList")
    @CheckPermission(PermissionList.POC_PointExchangeRecord_List)
    public BizResult<Pager<BonusExchangeOrderDto>> bonusExchangeOrderList(@RequestBody BonusExchangeOrderListRequest request) {
        return getResult(x -> taikooPointExchangeCouponService.bonusExchangeOrderList(x), request);
    }
    //endregion

    //region OneID用户
    /**
     * OneID用户列表
     * @param request
     * @return
     */
    @PostMapping(value = "/OneId/OneIdList")
    @CheckPermission(PermissionList.POC_OneIDUser_List)
    public BizResult<Pager<OneIdUserRelationDto>> oneIdList(@RequestBody OneIdUserRelationRequest request) {
        return getResult(x -> taikooService.oneIdList(x), request);
    }

    /**
     * 解绑
     * @param request
     * @return
     */
    @PostMapping("/OneId/UnbindOneId")
    @CheckPermission(PermissionList.POC_OneIDUser_Unbind)
    public BizResult<Boolean> unbindOneId(@RequestBody BaseIdRequest request)
    {
        return new BizResult(taikooService.unbindOneId(request));
    }
    //endregion

    //region poc券核销

    /**
     * poc券核销
     * @param request
     * @return
     */
    @PostMapping("/Poc/VerifyCoupon")
    @CheckPermission(PermissionList.POC_CatManager_CouponVerify)
    public BizResult<Boolean> verifyCoupon(@RequestBody VerifyCouponRequest request)
    {
        return new BizResult(taikooPointExchangeCouponService.verifyCoupon(request));
    }
    //endregion

    //region 商户同步及业态同步刷新

    /**
     * 商户、业态同步状态
     * @param request
     * @return
     */
    @PostMapping("/Sync/SyncStatus")
    public BizResult<List<ShopSyncStatusDto>> shopStatus(@RequestBody BaseMallIDRequest request)
    {
        return new BizResult(taikooPointExchangeCouponService.syncStatus(request));
    }

    /**
     * 业态同步
     * @param request
     * @return
     */
    @PostMapping("/Sync/Commercial")
    public BizResult<Boolean> syncCommercial(@RequestBody SyncShopRequest request)
    {
        return new BizResult(taikooPointExchangeCouponService.syncCommercial(request));
    }

    /**
     * 商户同步
     * @param request
     * @return
     */
    @PostMapping("/Sync/Shop")
    public BizResult<Boolean> syncShop(@RequestBody SyncShopRequest request)
    {
        return new BizResult(taikooPointExchangeCouponService.syncShop(request));
    }
    //endregion

    //region VIC预约相关接口
    /**
     * 查询预约配置
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetReservationConfig")
    @ApiOperation("查询预约配置")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationConfigManager)
    public BizResult<VicReservationConfigResponse> getReservationConfig(@RequestBody VicReservationConfigQueryRequest request) {
        return getResult(x -> vicReservationService.getReservationConfig(x), request);
    }

    /**
     * 修改预约配置
     * @param request
     * @return
     */
    @PostMapping("/VIC/UpdateReservationConfig")
    @ApiOperation("修改预约配置")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationConfigManager)
    public BizResult<Boolean> updateReservationConfig(@RequestBody VicReservationConfigUpdateRequest request) {
        return getResult(x -> vicReservationService.updateReservationConfig(x), request);
    }

    /**
     * 查询预约记录列表
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetReservationRecordList")
    @ApiOperation("查询预约记录列表")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordManager)
    public BizResult<Pager<VicReservationRecordResponse>> getReservationRecordList(@RequestBody VicReservationRecordListRequest request) {
        return getResult(x -> vicReservationService.getReservationRecordList(x), request);
    }

    /**
     * 查询预约记录详情
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetReservationRecord")
    @ApiOperation("查询预约记录详情")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordManager)
    public BizResult<VicReservationRecordResponse> getReservationRecord(@RequestBody IdRequest request) {
        return getResult(x -> vicReservationService.getReservationRecord(x), request);
    }

    /**
     * 预约记录导出
     * @param request
     * @return
     * @throws Exception
     */
    @ApiOperation("预约记录导出")
    @PostMapping(value = "/VIC/ExportReservationRecordList")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult exportReservationRecordList(
            @RequestBody VicReservationRecordListRequest request)  {
        request.setNeedPage(false);
        request.setPageIndex(0);
        Pager<VicReservationRecordResponse> reservationRecordPage = vicReservationService.getReservationRecordList(request);
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20126);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(reservationRecordPage.getData(),
                addExportRequest, "VIC预约记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx",
                "xlsx",
                VicReservationRecordResponse.class);
        return BizResultUtil.success();
    }

    /**
     * 查询预约记录日历
     * @param request
     * @return
     */
    @PostMapping("/VIC/getReservationRecordListByCalendarDay")
    @ApiOperation("查询预约记录日历")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordManager)
    public BizResult<List<ReservationRecordListByCalendarDayResponse>> getReservationRecordListByCalendarDay(@RequestBody VicReservationRecordListByCalendarDayRequest request) {
        return getResult(x -> vicReservationService.getReservationRecordListByCalendarDay(x), request);
    }

    /**
     * 查询客户消息通知
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetNotificationList")
    @ApiOperation("查询客户消息通知")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult<List<VicNotificationResponse>> getNotificationList(@RequestBody VicNotificationQueryRequest request) {
        return getResult(x -> vicReservationService.getNotificationList(x), request);
    }

    /**
     * 查询客户消息未读通知数量
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetUnReadNotificationCount")
    @ApiOperation("查询客户消息未读通知数量")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult<UnReadNotificationCountResponse> getUnReadNotificationCount(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> vicReservationService.getUnReadNotificationCount(x), request);
    }

    /**
     * 查询预约资格
     * @param request
     * @return
     */
    @PostMapping("/VIC/CheckReservationQualification")
    @ApiOperation("查询预约资格")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult<CheckReservationQualificationResponse> checkReservationQualification(@RequestBody VicReservationQualificationRequest request) {
        return getResult(x -> vicReservationService.checkReservationQualification(x), request);
    }

    /**
     * 客服台预约
     * @param request
     * @return
     */
    @PostMapping("/VIC/CreateCustomerServiceReservation")
    @ApiOperation("客服台预约")
    @CheckPermission(PermissionList.TaikooLi_VIC_CustomerReservation)
    public BizResult<Long> createCustomerServiceReservation(@RequestBody VicReservationRequest request) {
        return vicReservationService.createCustomerServiceReservation(request);
    }

    /**
     * 取消预约
     * @param request
     * @return
     */
    @PostMapping("/VIC/CancelReservation")
    @ApiOperation("取消预约")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult cancelReservation(@RequestBody VicCancelReservationRequest request) {
        return vicReservationService.cancelReservation(request);
    }

    /**
     * 标记离场
     * @param request
     * @return
     */
    @PostMapping("/VIC/MarkLeave")
    @ApiOperation("标记离场")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult<Boolean> markLeave(@RequestBody VicMarkLeaveRequest request) {
        return vicReservationService.markLeave(request);
    }

    /**
     * 标记出餐
     * @param request
     * @return
     */
    @PostMapping("/VIC/MarkServed")
    @ApiOperation("标记出餐")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult<Boolean> markServed(@RequestBody VicMarkServedRequest request) {
        return getResult(x -> vicReservationService.markServed(x), request);
    }

    /**
     * 调整预约信息
     * @param request
     * @return
     */
    @PostMapping("/VIC/AdjustReservation")
    @ApiOperation("调整预约信息")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationRecordExport)
    public BizResult adjustReservation(@RequestBody VicAdjustReservationRequest request) {
        return vicReservationService.adjustReservation(request);
    }

    /**
     * 查询可用预约桌台
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetAvailableTables")
    @ApiOperation("查询可用预约桌台")
    public BizResult<List<VicReservationTableResult>> getAvailableTables(@RequestBody VicAvailableTablesQueryRequest request) {
        return vicReservationService.getAvailableTables(request);
    }

    /**
     * 查询预约记录详细日志
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetReservationOperationLogs")
    @ApiOperation("查询预约记录详细日志")
    public BizResult<List<VicReservationOperationLogResponse>> getReservationOperationLogs(@RequestBody VicReservationOperationLogQueryRequest request) {
        return getResult(x -> vicReservationService.getReservationOperationLogs(x), request);
    }

    /**
     * 查询可预约场次
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetAvailableSessions")
    @ApiOperation("查询可预约场次")
    public BizResult<List<AvailableSessionModel>> GetAvailableSessions(
            @RequestBody CheckAvailableReservationRequest request)
    {
        return vicReservationService.getAvailableSessions(request);
    }

    /**
     * 查询会员画像
     */
    @PostMapping("/VIC/MemberProfile")
    @ApiOperation("查询会员画像")
    @CheckPermission(PermissionList.TaikooLi_VIC_MemberProfile)
    public BizResult<Map<String,String>> memberProfile(@RequestBody MemberProfileRequest request)
    {
        return vicReservationService.memberProfile(request);
    }

    /**
     * 查询用户的剩余免费预约次数
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetUserFreeReservationCount")
    @ApiOperation("查询用户的剩余免费预约次数")
    @CheckPermission(PermissionList.TaikooLi_VIC_FreeCountManage)
    public BizResult<UserFreeReservationCountResponse> getUserFreeReservationCount(@RequestBody UserFreeReservationCountRequest request) {
        return getResult(x -> vicReservationService.getUserFreeReservationCount(x), request);
    }

    /**
     * 增加用户的免费次数
     * @param request
     * @return
     */
    @PostMapping("/VIC/AddUserFreeReservationCount")
    @ApiOperation("增加用户的免费次数")
    @CheckPermission(PermissionList.TaikooLi_VIC_FreeCountManage)
    public BizResult<Boolean> addUserFreeReservationCount(@RequestBody AddUserFreeReservationCountRequest request) {
        return getResult(x -> vicReservationService.addUserFreeReservationCount(x), request);
    }

    /**
     * 查询指定月份的禁用日期集合
     * @param request
     * @return
     */
    @PostMapping("/VIC/QueryBlockDates")
    @ApiOperation("查询指定月份的禁用日期集合")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationConfigManager)
    public BizResult<QueryBlockDatesResponse> queryBlockDates(@RequestBody QueryBlockDatesRequest request) {
        return getResult(x -> vicReservationService.queryBlockDates(x), request);
    }

    /**
     * 保存禁用日期
     * @param request
     * @return
     */
    @PostMapping("/VIC/SaveBlockDates")
    @ApiOperation("保存禁用日期")
    @CheckPermission(PermissionList.TaikooLi_VIC_ReservationConfigManager)
    public BizResult<Boolean> saveBlockDates(@RequestBody SaveBlockDatesRequest request) {
        return getResult(x -> vicReservationService.saveBlockDates(x), request);
    }


    /**
     * 查询可用套餐
     */
    @PostMapping("/VIC/GetAvailablePackages")
    @ApiOperation("查询可用套餐")
    public BizResult<List<VicAfternoonTeaPackageDto>> GetAvailablePackages(@RequestBody BaseMallIDRequest request)
    {
        return getResult(x -> vicReservationService.getAvailablePackages(x), request);
    }
    //endregion
}
