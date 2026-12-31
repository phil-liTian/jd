package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.njgh.*;
import com.jd.mallcoo.custom.mp.contract.request.njgh.GetNJGHAudioGuideListRequest;
import com.jd.mallcoo.custom.mp.contract.request.njgh.GetReservationSubOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.request.njgh.GetSubOrderCodeListRequest;
import com.jd.mallcoo.custom.mp.contract.request.njgh.GetSubOrderListByOrderIdRequest;
import com.jd.mallcoo.custom.mp.contract.request.njgh.GetTicketVerificationLogListRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.NJGHMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * 南京光环来宾楼 - B端后台接口
 *
 * @author liuxiaoqing45
 */
@RestController
@RequestMapping("/NJGH")
@Api(tags = "南京光环来宾楼-后台接口")
public class NJGHMpController extends BaseController {

    @Autowired
    private NJGHMpService njghMpService;

    // region 首页配置

    @ApiOperation("获取首页配置")
    @RequestMapping(value = "/GetHomePageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getHomePageConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghMpService.getHomePageConfig(x), request);
    }

    @ApiOperation("保存首页配置")
    @RequestMapping(value = "/SaveHomePageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveHomePageConfig(@RequestBody SaveNJGHHomePageConfigRequest request) {
        return getResult(x -> njghMpService.saveHomePageConfig(x), request);
    }

    // endregion

    // region 壁画空间配置（多展区模型）

    @ApiOperation("获取壁画空间展区列表")
    @RequestMapping(value = "/GetMuralSpaceList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getMuralSpaceList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghMpService.getMuralSpaceList(x), request);
    }

    @ApiOperation("获取壁画空间展区详情")
    @RequestMapping(value = "/GetMuralSpaceDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getMuralSpaceDetail(@RequestBody DeleteNJGHMuralSpaceSceneRequest request) {
        return getResult(x -> njghMpService.getMuralSpaceDetail(x), request);
    }

    @ApiOperation("保存壁画空间展区（新增或更新）")
    @RequestMapping(value = "/SaveMuralSpaceScene", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveMuralSpaceScene(@RequestBody SaveNJGHMuralSpaceSceneRequest request) {
        return getResult(x -> njghMpService.saveMuralSpaceScene(x), request);
    }

    @ApiOperation("删除壁画空间展区")
    @RequestMapping(value = "/DeleteMuralSpaceScene", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult deleteMuralSpaceScene(@RequestBody DeleteNJGHMuralSpaceSceneRequest request) {
        return getResult(x -> njghMpService.deleteMuralSpaceScene(x), request);
    }

    // endregion

    // region 壁画空间配置（旧单文档模型 - 已废弃）

    /**
     * @deprecated 已迁移至多展区模型，请使用 {@link #getMuralSpaceList(BaseMallIDRequest)}
     */
    @Deprecated
    @ApiOperation(value = "获取壁画空间配置（已废弃）", notes = "请使用 GetMuralSpaceList")
    @RequestMapping(value = "/GetMuralSpaceConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getMuralSpaceConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghMpService.getMuralSpaceConfig(x), request);
    }

    /**
     * @deprecated 已迁移至多展区模型，请使用 {@link #saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest)}
     */
    @Deprecated
    @ApiOperation(value = "切换壁画空间展示类型（已废弃）", notes = "请使用 SaveMuralSpaceScene")
    @RequestMapping(value = "/SwitchMuralSpaceDisplayType", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult switchMuralSpaceDisplayType(@RequestBody SwitchMuralSpaceDisplayTypeRequest request) {
        return getResult(x -> njghMpService.switchMuralSpaceDisplayType(x), request);
    }

    /**
     * @deprecated 已迁移至多展区模型，请使用 {@link #saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest)}
     */
    @Deprecated
    @ApiOperation(value = "保存壁画空间富文本内容（已废弃）", notes = "请使用 SaveMuralSpaceScene")
    @RequestMapping(value = "/SaveMuralSpaceRichText", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveMuralSpaceRichText(@RequestBody SaveMuralSpaceRichTextRequest request) {
        return getResult(x -> njghMpService.saveMuralSpaceRichText(x), request);
    }

    /**
     * @deprecated 已迁移至多展区模型，请使用 {@link #saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest)}
     */
    @Deprecated
    @ApiOperation(value = "保存壁画空间图文条目（已废弃）", notes = "请使用 SaveMuralSpaceScene")
    @RequestMapping(value = "/SaveMuralSpaceImageItems", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveMuralSpaceImageItems(@RequestBody SaveMuralSpaceImageItemsRequest request) {
        return getResult(x -> njghMpService.saveMuralSpaceImageItems(x), request);
    }

    // endregion

    // region 语音讲解配置（多讲解点位模型）

    @ApiOperation("获取语音讲解点位列表")
    @RequestMapping(value = "/GetAudioGuideList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getAudioGuideList(@RequestBody GetNJGHAudioGuideListRequest request) {
        return getResult(x -> njghMpService.getAudioGuideList(x), request);
    }

    @ApiOperation("获取语音讲解点位详情")
    @RequestMapping(value = "/GetAudioGuideDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getAudioGuideDetail(@RequestBody DetailNJGHAudioGuideConfigRequest request) {
        return getResult(x -> njghMpService.getAudioGuideDetail(x), request);
    }

    @ApiOperation("保存语音讲解点位（新增或更新）")
    @RequestMapping(value = "/SaveAudioGuideConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveAudioGuideConfig(@RequestBody SaveNJGHAudioGuideConfigRequest request) {
        return getResult(x -> njghMpService.saveAudioGuideConfig(x), request);
    }

    @ApiOperation("删除语音讲解点位")
    @RequestMapping(value = "/DeleteAudioGuideConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult deleteAudioGuideConfig(@RequestBody DeleteNJGHAudioGuideConfigRequest request) {
        return getResult(x -> njghMpService.deleteAudioGuideConfig(x), request);
    }

    // endregion

    // region 参观预约配置

    @ApiOperation("获取参观预约配置")
    @RequestMapping(value = "/GetReservationConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getReservationConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> njghMpService.getReservationConfig(x), request);
    }

    @ApiOperation("保存参观预约栏目")
    @RequestMapping(value = "/SaveReservationColumn", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveReservationColumn(@RequestBody SaveReservationColumnRequest request) {
        return getResult(x -> njghMpService.saveReservationColumn(x), request);
    }

    @ApiOperation("删除参观预约栏目")
    @RequestMapping(value = "/DeleteReservationColumn", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult deleteReservationColumn(@RequestBody DeleteReservationColumnRequest request) {
        return getResult(x -> njghMpService.deleteReservationColumn(x), request);
    }

    @ApiOperation("保存参观预约票种")
    @RequestMapping(value = "/SaveReservationTicket", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveReservationTicket(@RequestBody SaveReservationTicketRequest request) {
        return getResult(x -> njghMpService.saveReservationTicket(x), request);
    }

    @ApiOperation("删除参观预约票种")
    @RequestMapping(value = "/DeleteReservationTicket", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult deleteReservationTicket(@RequestBody DeleteReservationTicketRequest request) {
        return getResult(x -> njghMpService.deleteReservationTicket(x), request);
    }

    @ApiOperation("保存参观预约时间段")
    @RequestMapping(value = "/SaveReservationTimeSlot", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveReservationTimeSlot(@RequestBody SaveReservationTimeSlotRequest request) {
        return getResult(x -> njghMpService.saveReservationTimeSlot(x), request);
    }

    @ApiOperation("删除参观预约时间段")
    @RequestMapping(value = "/DeleteReservationTimeSlot", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult deleteReservationTimeSlot(@RequestBody DeleteReservationTimeSlotRequest request) {
        return getResult(x -> njghMpService.deleteReservationTimeSlot(x), request);
    }

    @ApiOperation("整页保存参观预约配置（页面级 + 栏目/票种/时间段批量）")
    @RequestMapping(value = "/SaveReservationPageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult saveReservationPageConfig(@RequestBody SaveReservationPageConfigRequest request) {
        return getResult(x -> njghMpService.saveReservationPageConfig(x), request);
    }

    // endregion

    // region 预约订单

    @ApiOperation("获取预约订单列表（子单维度）")
    @RequestMapping(value = "/GetReservationOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getReservationOrderList(@RequestBody GetReservationSubOrderListRequest request) {
        return getResult(x -> njghMpService.getReservationSubOrderList(x), request);
    }

    @ApiOperation("根据主单ID获取子单列表（附带返回UCode）")
    @RequestMapping(value = "/GetSubOrderListByOrderId", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getSubOrderListByOrderId(@RequestBody GetSubOrderListByOrderIdRequest request) {
        return getResult(x -> njghMpService.getSubOrderListByOrderId(x), request);
    }

    @ApiOperation("根据子单ID获取码记录列表")
    @RequestMapping(value = "/GetSubOrderCodeList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getSubOrderCodeList(@RequestBody GetSubOrderCodeListRequest request) {
        return getResult(x -> njghMpService.getSubOrderCodeList(x), request);
    }

    // endregion

    // region 核销记录

    @ApiOperation("获取门票核销记录列表")
    @RequestMapping(value = "/GetTicketVerificationLogList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.NJGH_LAIBIN_LOU)
    public BizResult getTicketVerificationLogList(@RequestBody GetTicketVerificationLogListRequest request) {
        return getResult(x -> njghMpService.getTicketVerificationLogList(x), request);
    }

    // endregion
}