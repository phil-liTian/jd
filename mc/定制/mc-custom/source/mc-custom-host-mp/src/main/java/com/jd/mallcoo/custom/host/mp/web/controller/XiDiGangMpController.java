package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.mp.contract.request.xidigang.*;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardListRequest;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponMerchantListRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponSummationRes;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardResponse;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGSettlementListRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponRecordDetailRes;
import com.jd.mallcoo.custom.mpcore.service.custom.XiDiGangService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 熙地港MP相关定制接口
 * 主要用于券核销结算单管理功能
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@RestController
@RequestMapping("/XDG")
@Api(tags = "熙地港MP相关定制接口")
public class XiDiGangMpController extends BaseController {

    @Autowired
    private XiDiGangService xiDiGangService;

    //region 结算单 配置
    /**
     * 新增/编辑结算单配置
     * 创建新的结算单或编辑现有结算单配置信息
     */
    @RequestMapping(value = "/SaveSettlementConfig", method = RequestMethod.POST)
    @ApiOperation("新增/编辑结算单配置")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<Boolean> saveSettlementConfig(@RequestBody @Valid XDGSaveSettlementRequest request) {
        return xiDiGangService.saveSettlementConfig(request);
    }


    /**
     * 获取结算单详情
     * 根据ID获取结算单的详细配置信息
     */
    @RequestMapping(value = "/SettlementDetail", method = RequestMethod.POST)
    @ApiOperation("获取结算单详情")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<XDGSettlementListRes> getSettlementDetail(@RequestBody @Valid IdRequest request) {
        return xiDiGangService.getSettlementDetail(request);
    }


    /**
     * 分页获取结算单列表
     * 支持按结算单编号、名称、状态等条件筛选
     */
    @RequestMapping(value = "/SettlementList", method = RequestMethod.POST)
    @ApiOperation("分页获取结算单列表")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<Pager<XDGSettlementListRes>> getSettlementList(@RequestBody @Valid XDGSettlementListRequest request) {
        return xiDiGangService.getSettlementList(request);
    }

    /**
     * 修改结算单状态
     * 0-草稿 1-已推送 2-已截止 3-已作废
     */
    @RequestMapping(value = "/UpdateSettlementStatus", method = RequestMethod.POST)
    @ApiOperation("修改结算单状态")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<Boolean> updateSettlementStatus(@RequestBody @Valid XDGSettlementStatusRequest request) {
        return xiDiGangService.updateSettlementStatus(request);
    }

    //endregion

    //region 结算单- 核销详情

    /**
     * 查询结算单券核销记录详情
     * 获取指定结算单下的券核销记录详细信息
     *
     * @param request 券核销记录查询请求参数
     * @return 券核销记录详情数据
     */
    @RequestMapping(value = "/CouponRecordDetail", method = RequestMethod.POST)
    @ApiOperation("查询结算单券核销记录详情")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<Pager<XDGCouponRecordDetailRes>> getCouponRecordDetail(@RequestBody @Valid XDGCouponRecordDetailRequest request) {
        return xiDiGangService.getCouponRecordDetail(request);
    }

    @RequestMapping(value = "/CouponSummation", method = RequestMethod.POST)
    @ApiOperation("查询结算单券核销统计值")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<XDGCouponSummationRes> CouponSummation(@RequestBody @Valid XDGCouponSummationRequest request) {
        return xiDiGangService.getCouponSummation(request);
    }
    
    @RequestMapping(value = "/CouponMerchantList", method = RequestMethod.POST)
    @ApiOperation("查询券核销商户列表")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<List<XDGCouponMerchantListRes>> getCouponMerchantList(@RequestBody @Valid XDGCouponRecordDetailRequest request) {
        return xiDiGangService.getCouponMerchantList(request);
    }

    /**
     * 导出券核销记录数据
     * 导出指定结算单的券核销记录数据到Excel文件
     *
     * @param request 导出请求参数
     * @return Excel文件数据
     */
    @ApiOperation("导出券核销记录数据")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    @GetMapping("/ExportCouponRecord")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportCouponRecord(XDGCouponRecordDetailRequest request)  throws Exception {
        request.setPageIndex(0);
        var data = xiDiGangService.getCouponRecordDetail(request).getData();
        String fileName = "结算单-券核销记录数据-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data.getData(), XDGCouponRecordDetailRes.class, fileName);
    }


    /**
     * 删除结算单配置
     * 删除指定的结算单配置（仅限草稿状态）
     *
     * @param request ID请求参数
     * @return 操作结果
     */
    @RequestMapping(value = "/DeleteSettlement", method = RequestMethod.POST)
    @ApiOperation("删除结算单配置")
    @CheckPermission(PermissionList.XDG_SETTLEMENT_VIEW)
    public BizResult<Boolean> deleteSettlement(@RequestBody @Valid IdRequest request) {
        return xiDiGangService.deleteSettlement(request);
    }


    //endregion

}