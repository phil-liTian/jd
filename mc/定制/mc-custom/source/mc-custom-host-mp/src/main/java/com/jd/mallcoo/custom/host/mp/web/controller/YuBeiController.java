package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.ExportPunchInRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInActivityDto;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.yubei.*;
import com.jd.mallcoo.custom.mp.contract.response.yubei.*;
import com.jd.mallcoo.custom.mpcore.service.custom.YuBeiService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiModelProperty;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@RestController
@RequestMapping("/YuBei/")
@Api(tags = "渝北吾悦")
public class YuBeiController extends  BaseController {

    @Autowired
    private YuBeiService yuBeiService;
    //region 打卡活动

    /**
     * 获取全局配置
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInConfig")
    @ApiOperation("获取全局配置")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult getPunchInConfig(@RequestBody BaseMallIDRequest request){
        return  yuBeiService.getPunchInConfig(request);
    }

    /**
     * 编辑全局配置
     * @param request
     * @return
     */
    @PostMapping(value = "UpdatePunchInConfig")
    @ApiOperation("编辑全局配置")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult updatePunchInConfig(@RequestBody UpdatePunchInConfigRequest request)
    {
        return  yuBeiService.updatePunchInConfig(request);
    }

    /**
     * 新增，编辑活动
     *
     * @param request
     * @return
     */
    @PostMapping(value = "UpdatePunchInActivity")
    @ApiOperation("新增，编辑活动")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult updatePunchInActivity(@RequestBody UpdatePunchInActivityRequest request) {
        return yuBeiService.updatePunchInActivity(request);
    }

    /**
     * 获取活动详情
     *
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInActivity")
    @ApiOperation("获取活动详情")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult<PunchInActivityDto> getPunchInActivity(@RequestBody IdRequest request) {
        return yuBeiService.getPunchInActivity(request);
    }

    /**
     * 获取活动列表
     *
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInActivityList")
    @ApiOperation("获取活动列表")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult<Pager<PunchInActivityDto>> getPunchInActivityList(@RequestBody PunchInActivityListRequest request) {
        return yuBeiService.getPunchInActivityList(request);
    }

    /**
     * 更新活动状态
     *
     * @param request
     * @return
     */
    @PostMapping(value = "UpdatePunchInActivityStatus")
    @ApiOperation("更新活动状态")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult updatePunchInActivityStatus(@RequestBody UpdateStatusRequest request) {
        return yuBeiService.updatePunchInActivityStatus(request);
    }

    /**
     * 分页获取打卡记录
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInRecordList")
    @ApiOperation("分页获取打卡记录")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult<Pager<PunchInRecordDto>> getPunchInRecordList(@RequestBody PunchInRecordListRequest request)
    {
        return yuBeiService.getPunchInRecordList(request);
    }

    @PostMapping(value = "GetPunchInRecord")
    @ApiOperation("获取打卡详情")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult<PunchInRecordDto> getPunchInRecord(@RequestBody IdRequest request)
    {
        return yuBeiService.getPunchInRecord(request);
    }

    @ApiOperation("导出打卡记录")
    @GetMapping("/ExportPunchInRecordList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public ResponseEntity<byte[]> exportPunchInRecordList(PunchInRecordListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = yuBeiService.getPunchInRecordExportList(request);
        return export(data, ExportPunchInRecordDto.class, "打卡记录");
    }
    /**
     * 审核
     * @param request
     * @return
     */
    @PostMapping(value = "AuditPunchIn")
    @ApiOperation("审核")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult auditPunchIn(@RequestBody UpdateStatusRequest request)
    {
        return yuBeiService.auditPunchIn(request);
    }

    /**
     * 批量审核
     * @param request
     * @return
     */
    @PostMapping(value = "BatchAuditPunchIn")
    @ApiOperation("批量审核")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult batchAuditPunchIn(@RequestBody UpdateStatusRequest request)
    {
        return yuBeiService.batchAuditPunchIn(request);
    }

    /**
     * 查询打卡记录日志
     * @param request
     * @return
     */
    @PostMapping(value = "GetPunchInRecordLogs")
    @ApiOperation("查询打卡记录日志")
    @CheckPermission(PermissionList.YuBei_PunchIn)
    public BizResult<List<OperateLogDto>> getPunchInRecordLogs(@RequestBody IdRequest request)
    {
        return yuBeiService.getPunchInRecordLogs(request);
    }
    //endregion


    //region 潮物交易

    /**
     * 新增，编辑潮物
     *
     * @param request
     * @return
     */
    @PostMapping(value = "UpdateBestTrading")
    @ApiOperation("新增，编辑潮物")
    @CheckPermission(PermissionList.YuBei_BestTradingEdit)
    public BizResult updateBestTrading(@RequestBody @Valid SaveBestTradingRequest request) {
        return yuBeiService.updateBestTrading(request);
    }
    /**
     * 获取潮物详情
     *
     * @param request
     * @return
     */
    @PostMapping(value = "GetBestTradingDetail")
    @ApiOperation("获取潮物详情")
    @CheckPermission(PermissionList.YuBei_BestTradingList)
    public BizResult<WYBestTradingResponse> getBestTradingDetail(@RequestBody IdRequest request) {
        return yuBeiService.getBestTradingDetail(request);
    }

    /**
     * 获取潮物列表
     *
     * @param request
     * @return
     */
    @PostMapping(value = "GetBestTradingList")
    @ApiOperation("获取潮物列表")
    @CheckPermission(PermissionList.YuBei_BestTradingList)
    public BizResult<Pager<WYBestTradingResponse>> getBestTradingList(@RequestBody WYBestTradingListRequest request) {
        return yuBeiService.getBestTradingList(request);
    }
    /**
     * 删除潮物
     *
     * @param request
     * @return
     */
    @PostMapping(value = "DelBestTrading")
    @ApiOperation("删除潮物")
    @CheckPermission(PermissionList.YuBei_BestTradingEdit)
    public BizResult<Boolean> delBestTrading(@RequestBody IdRequest request) {
        return yuBeiService.delBestTrading(request);
    }

    //更新权重值
    @ApiOperation("更新潮物权重")
    @RequestMapping(value = "UpdateBestTradingRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YuBei_BestTradingEdit)
    public BizResult<Boolean> updateBestTradingRank(@RequestBody @Valid UpdateBestTradingRankRequest request){
        return yuBeiService.updateBestTradingRank(request);
    }

    //endregion

    //region 抽签

    @PostMapping(value = "GetDrawLotsConfig")
    @ApiModelProperty("抽签活动全局配置")
    @CheckPermission(PermissionList.YuBei_DrawLotsConfig)
    public BizResult<WYDrawLotsConfigResponse> getDrawLotsConfig(@RequestBody BaseMallIDRequest request){
        return yuBeiService.getDrawLotsConfig(request);
    }

    @PostMapping(value = "SaveDrawLotsConfig")
    @ApiModelProperty("保存抽签活动全局配置")
    @CheckPermission(PermissionList.YuBei_DrawLotsConfig)
    public BizResult saveDrawLotsConfig(@RequestBody WYDrawLotsConfigRequest request){
        return yuBeiService.saveDrawLotsConfig(request);
    }

    @PostMapping(value = "GetDrawLotsList")
    @ApiModelProperty("抽签活动商品列表")
    @CheckPermission(PermissionList.YuBei_DrawLotsList)
    public BizResult<Pager<WYDrawLotsResponse>> getDrawLotsList(@RequestBody WYDrawLotsRequest request){
        return yuBeiService.getDrawLotsList(request);
    }

    @PostMapping(value = "GetDrawLotsDetail")
    @ApiModelProperty("抽签活动商品详情")
    @CheckPermission(PermissionList.YuBei_DrawLotsList)
    public BizResult<WYDrawLotsDetailResponse> getDrawLotsDetail(@RequestBody IdRequest request){
        return yuBeiService.getDrawLotsDetail(request);
    }

    @PostMapping(value = "SaveDrawLotsInfo")
    @ApiModelProperty("保存抽签活动信息")
    @CheckPermission(PermissionList.YuBei_DrawLotsEdit)
    public BizResult saveDrawLotsInfo(@RequestBody SaveDrawLotsInfoRequest request){
        return yuBeiService.saveDrawLotsInfo(request);
    }


    @PostMapping(value = "UpdateDrawLotsStatus")
    @ApiOperation("批量更新抽签商品状态")
    @CheckPermission(PermissionList.YuBei_DrawLotsEdit)
    public BizResult updateDrawLotsStatus(@RequestBody UpdateDrawLotsStatusRequest request) {
        return yuBeiService.updateDrawLotsStatus(request);
    }

    @PostMapping(value = "DelDrawLots")
    @ApiOperation("删除抽奖")
    @CheckPermission(PermissionList.YuBei_DrawLotsEdit)
    public BizResult<Boolean> delDrawLots(@RequestBody IdRequest request) {
        return yuBeiService.delDrawLots(request);
    }

    @ApiOperation("更新抽奖权重")
    @RequestMapping(value = "UpdateDrawLotsRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YuBei_DrawLotsEdit)
    public BizResult<Boolean> updateDrawLotsRank(@RequestBody @Valid UpdateBestTradingRankRequest request){
        return yuBeiService.updateDrawLotsRank(request);
    }


    @PostMapping(value = "GetDrawLotsRecord")
    @ApiOperation("获取申请记录")
    @CheckPermission(PermissionList.YuBei_DrawLotsRecordList)
    public BizResult getDrawLotsRecord(@RequestBody WYDrawLotsRecordRequest request) {
        var data = yuBeiService.getDrawLotsRecord(request);
        return new BizResult<>(data);
    }

    @PostMapping(value = "GetDrawLotsOwnRecord")
    @ApiOperation("获取中奖记录")
    @CheckPermission(PermissionList.YuBei_DrawLotsRecordList)
    public BizResult<Pager<WYDrawLotsRecordResponse>> getDrawLotsOwnRecord(@RequestBody WYDrawLotsRecordRequest request) {
        request.setHasWon(true);
        var data = yuBeiService.getDrawLotsRecord(request);
        return new BizResult<>(data);
    }

    @ApiOperation("导出抽奖申请列表")
    @GetMapping("ExportDrawLotsRecordList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.YuBei_DrawLotsRecordList_Export)
    public ResponseEntity<byte[]> exportDrawLotsRecordList(WYDrawLotsRecordRequest request) throws Exception {
        request.setPageIndex(0);
        var data = yuBeiService.getDrawLotsRecord(request);
        return export(data.getData(), WYDrawLotsRecordResponse.class, "抽奖申请记录");
    }


    @PostMapping(value = "GetDrawLotsListByUser")
    @ApiModelProperty("获取指定用户参与抽签商品列表")
    @CheckPermission(PermissionList.YuBei_DrawLotsRecordList)
    public BizResult<WYDrawLotsUserResponse> getDrawLotsListByUser(@RequestBody WYDrawLotsUserRequest request){
        return yuBeiService.getDrawLotsListByUser(request);
    }

    @PostMapping(value = "AddDrawLotsWhiteList")
    @ApiModelProperty("添加抽奖白名单")
    @CheckPermission(PermissionList.YuBei_DrawLotsWhiteList)
    public BizResult addDrawLotsWhiteList(@RequestBody WYDrawLotsWhiteListRequest request){
        return yuBeiService.addDrawLotsWhiteList(request);
    }

    //endregion

}
