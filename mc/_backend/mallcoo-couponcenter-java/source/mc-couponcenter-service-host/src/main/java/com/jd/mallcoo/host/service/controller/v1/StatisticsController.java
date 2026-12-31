package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;

import com.jd.mallcoo.service.contract.dto.v1.statistics.model.*;
import com.jd.mallcoo.service.contract.dto.v1.statistics.param.*;
import com.jd.mallcoo.service.core.service.statistics.StatisticsInfoService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 券统计相关接口
 */
@RestController
@RequestMapping("Coupon/Statistics/v1")
@Api(tags = "券统计相关接口")
public class StatisticsController {

    /**
     * 应用基础配置：是否开启ES查询通道
     */
    @Value("${couponcenter.openES:false}")
    private boolean openES;

    /**
     * 统计信息service
     */
    @Autowired
    private StatisticsInfoService statisticsInfoService;

    /**
     * 获取券发放统计列表（分页，支持按照券名称查询）
     */
    @PostMapping("GetSendList")
    @ApiOperation(value = "获取券发放统计列表（分页，支持按照券名称查询）")
    public APIResponse<GetSendStatisticsListModel> getSendStatisticsList(@RequestBody GetSendStatisticsListParam request) {
        return statisticsInfoService.getSendStatisticsList(request);
    }

    /**
     * 券发放统计明细（分页，每日发放明细）
     */
    @PostMapping("GetDetailSendList")
    @ApiOperation(value = "券发放统计明细（分页，每日发放明细）")
    public APIResponse<GetDetailSendStatisticsListModel> getDetailSendStatisticsList(@RequestBody GetDetailSendStatisticsListParam request) {
        return statisticsInfoService.getDetailSendStatisticsList(request, openES);
    }

    /**
     * 券发放统计数量（分页，每日/每月 数量统计）
     */
    @PostMapping("GetCountSendList")
    @ApiOperation(value = "券发放统计数量（分页，每日/每月 数量统计）")
    public APIResponse<GetCountSendStatisticsListModel> getCountSendStatisticsList(@RequestBody GetCountSendStatisticsListParam request) {
        return statisticsInfoService.getCountSendStatisticsList(request);
    }

    /**
     * 获取券核销统计列表（分页，支持按照券名称来查询）
     */
    @PostMapping("Get/UseList")
    @ApiOperation(value = "获取券核销统计列表（分页，支持按照券名称来查询）")
    public APIResponse<GetUseStatisticsListModel> getUseStatisticsList(@RequestBody GetUseStatisticsListParam request) {
        return statisticsInfoService.getUseStatisticsList(request);
    }

    /**
     * 券核销统计数量（分页，每日/每月 数量统计）
     */
    @PostMapping("GetCount/UseList")
    @ApiOperation(value = "券核销统计数量（分页，每日/每月 数量统计）")
    public APIResponse<GetCountUseStatisticsListModel> getCountUseStatisticsList(@RequestBody GetCountUseStatisticsListParam request) {
        return statisticsInfoService.getCountUseStatisticsList(request);
    }

    /**
     * 撤销核销记录列表（分页）
     * 核销方为此商户or商场的券的撤销记录（按操作时间倒叙排列）
     */
    @PostMapping("GetCancel/UseList")
    @ApiOperation(value = "撤销核销记录列表（分页）")
    public APIResponse<GetCancelUseListModel> getCancelUseList(@RequestBody GetCancelUseListParam request) {
        return statisticsInfoService.getCancelUseList(request, openES);
    }

    /**
     * 核销明细列表 分页，按核销时间倒叙排列
     */
    @PostMapping("GetUse/DetailList")
    @ApiOperation(value = "核销明细列表")
    public APIResponse<GetUseDetailListModel> getUseDetailList(@RequestBody GetUseDetailListParam request) {
        return statisticsInfoService.getUseDetailList(request, openES);
    }
}