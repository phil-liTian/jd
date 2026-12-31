package com.jd.mallcoo.custom.host.mp.web.controller;


import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.receipt.*;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ConciergeListRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.GetGlobalConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.SaveConciergeRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.SaveGlobalConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.UpdateConciergeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ClassifyListRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ClassifyPagerRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.SaveClassifyRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.UpdateClassifyStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.*;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ClassifyModel;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ClassifyResponse;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.GetReceiptPlanListRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ReceiptMarketingResultByEnterIDResponse;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.ReceiptMarketingResultDTO;
import com.jd.mallcoo.custom.mpcore.service.custom.ReceiptActivityService;
import com.jd.mallcoo.custom.mpcore.service.custom.ReceiptConciergeService;
import com.jd.mallcoo.custom.mpcore.service.custom.ReceiptClassifyService;
import com.jd.mallcoo.custom.mpcore.service.custom.ReceiptGlobalConfigService;
import com.jd.mallcoo.custom.mpcore.service.custom.ReceiptService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;
import java.math.BigDecimal;
import java.util.List;

/**
 * IFS小票活动相关定制后台接口
 */
@Api(tags = "IFS小票活动相关定制后台接口")
@RestController
@RequestMapping("/receipt")
public class ReceiptController extends BaseController {

    @Autowired
    private ReceiptService receiptService;
    @Autowired
    private ReceiptActivityService receiptActivityService;
    @Autowired
    private ReceiptConciergeService conciergeService;
    @Autowired
    private ReceiptClassifyService classifyService;
    @Autowired
    private ReceiptGlobalConfigService globalConfigService;

    //region ==================== 小票活动 ====================

    /**
     * 新增/编辑小票活动
     */
    @CheckPermission(PermissionList.RECEIPT_ACTIVITY_EDIT)
    @ApiOperation("新增/编辑小票活动")
    @PostMapping("/save")
    public BizResult<Boolean> saveReceiptActivity(@Valid @RequestBody SaveReceiptActivityRequest request) {
        return getResult(x->receiptActivityService.saveReceiptActivity(x),request);
    }

    /**
     * 分页查询小票活动列表
     */
    @CheckPermission(PermissionList.RECEIPT_ACTIVITY_LIST)
    @ApiOperation("分页查询小票活动列表")
    @PostMapping("/page")
    public BizResult<Pager<ReceiptActivityResponse>> pageReceiptActivity(@Valid @RequestBody ReceiptActivityPageRequest request) {
        return getResult(x -> receiptActivityService.pageReceiptActivity(x), request);
    }

    /**
     * 根据ID查询小票活动详情
     */
    @ApiOperation("根据ID查询小票活动详情")
    @PostMapping("/detail")
    public BizResult<ReceiptActivityDetailResponse> getReceiptActivityDetail(@Valid @RequestBody BaseIdRequest request) {
        return getResult(x->receiptActivityService.getReceiptActivityDetail(x),request);
    }

    /**
     * 启用、禁用、删除小票活动
     */
    @CheckPermission(PermissionList.RECEIPT_ACTIVITY_STATUS)
    @ApiOperation("启用、禁用、删除小票活动")
    @PostMapping("/updateStatus")
    public BizResult<Boolean> updateStatus(@Valid @RequestBody UpdateStatusRequest request) {
        return getResult(x->receiptActivityService.updateStatus(x),request);
    }

    /**
     * 更新剩余量
     */
    @CheckPermission(PermissionList.RECEIPT_ACTIVITY_EDIT)
    @ApiOperation("更新剩余量")
    @PostMapping("/updateRemainCount")
    public BizResult<UpdateRemainCountResponse> updateRemainCount(@Valid @RequestBody UpdateRemainCountRequest request) {
        return getResult(x->receiptActivityService.updateRemainCount(x),request);
    }


    /**
     * 根据礼宾台ID查询当前有效的小票活动
     */
    @CheckPermission(PermissionList.RECEIPT_ACTIVITY_LIST)
    @ApiOperation("根据礼宾台ID和活动分类ID查询当前有效的小票活动")
    @PostMapping("/getList")
    public BizResult<List<GetReceiptActivityListResponse>> getReceiptActivityList(@Valid @RequestBody GetReceiptActivityListRequest request) {
        return getResult(x -> receiptActivityService.getReceiptActivityList(x), request);
    }

    /**
     * 查询当前有效的小票活动（排除指定活动ID）
     */
    @CheckPermission(PermissionList.RECEIPT_ACTIVITY_LIST)
    @ApiOperation("查询当前有效的小票活动")
    @PostMapping("/getValidList")
    public BizResult<List<GetValidReceiptActivityResponse>> getValidReceiptActivity(@Valid @RequestBody GetValidReceiptActivityRequest request) {
        return getResult(x -> receiptActivityService.getValidReceiptActivity(x), request);
    }
    //endregion


    //region ==================== 小票录入 ====================

    /**
     * 查询用户信息
     */
    @ApiOperation("查询用户信息")
    @PostMapping("/queryUser")
    public BizResult<QueryUserResponse> queryUser(@Valid @RequestBody QueryUserRequest request) {
        return getResult(x -> receiptService.queryUser(x), request);
    }


    /**
     * 录入小票
     */
    @CheckPermission(PermissionList.RECEIPT_MANAGE)
    @ApiOperation("录入小票")
    @PostMapping("/saveReceipt")
    public BizResult<Long> saveReceipt(@Valid @RequestBody SaveReceiptRequest request) {
        return getResult(x->receiptService.saveReceipt(x),request);
    }


    /**
     * 批量编辑消费小票
     * 提交前变更活动ID
     * 小票录入，最终提交接口
     */
    @CheckPermission(PermissionList.RECEIPT_MANAGE)
    @ApiOperation("批量编辑消费小票")
    @PostMapping("/batchEdit")
    public BizResult<Boolean> batchEditReceipt(@Valid @RequestBody BatchEditReceiptRequest request) {
        return getResult(x -> receiptService.batchEditReceipt(x), request);
    }

    /**
     * 分页查询消费小票列表
     */
    @CheckPermission(PermissionList.RECEIPT_RECORD_LIST)
    @ApiOperation("分页查询消费小票列表")
    @PostMapping("/receiptList")
    public BizResult<Pager<ReceiptListResponse>> getReceiptList(@Valid @RequestBody ReceiptListPageRequest request) {
        return getResult(x -> receiptService.getReceiptList(x), request);
    }

    @CheckPermission(PermissionList.RECEIPT_RECORD_LIST)
    @ApiOperation("查询小票累计消费金额")
    @PostMapping("/receiptAmount")
    public BizResult<BigDecimal> getReceiptAmount(@Valid @RequestBody ReceiptListPageRequest request) {
        return getResult(x -> receiptService.getReceiptAmount(x), request);
    }

    /**
     * 导出消费小票列表
     */
    @CheckPermission(PermissionList.RECEIPT_RECORD_EXPORT)
    @ApiOperation("导出消费小票列表")
    @PostMapping("/exportReceiptList")
    public BizResult exportReceiptList(@Valid @RequestBody ReceiptListPageRequest request) {
        return receiptService.exportReceiptList(request);
    }

    /**
     * 删除保存失败的消费小票
     */
    @CheckPermission(PermissionList.RECEIPT_MANAGE)
    @ApiOperation("删除保存失败的消费小票")
    @PostMapping("/deleteFailedReceipt")
    public BizResult<Boolean> deleteFailedReceipt(@Valid @RequestBody BaseIdRequest request) {
        return getResult(x -> receiptService.deleteFailedReceipt(x), request);
    }

    /**
     * 获取小票计划列表
     * NEW 获取活动对应MA营销计划营销条件
     */
    @ApiOperation("获取小票计划列表")
    @PostMapping("/getReceiptPlanList")
    public BizResult<ReceiptPlanListResponse> getReceiptPlanList(@Valid @RequestBody GetReceiptPlanListRequest request) {
        return getResult(x -> receiptService.getReceiptPlanList(x), request);
    }

    /**
     * 批量获取小票营销结果
     */
    @ApiOperation("批量获取小票营销结果")
    @PostMapping("/getReceiptMarketingResult")
    public BizResult<List<ReceiptMarketingResultDTO>> getReceiptMarketingResult(@Valid @RequestBody GetReceiptMarketingRequestWithEnterId request) {
        return getResult(x -> receiptService.getReceiptMarketingResult(x), request);
    }


    /**
     * 根据 批次ID/录入ID，获取小票营销结果
     */
    @ApiOperation("获取小票营销结果")
    @PostMapping("/getReceiptMarketingResultByEnterID")
    public BizResult<ReceiptMarketingResultByEnterIDResponse> getReceiptMarketingResultByEnterID(@Valid @RequestBody GetReceiptMarketingRequestWithEnterId request) {
        return getResult(x -> receiptService.getReceiptMarketingResultByEnterID(x), request);
    }


    /**
     * 根据录入ID查询小票列表
     */
    @ApiOperation("根据录入ID查询小票列表")
    @PostMapping("/getReceiptByEnterId")
    public BizResult<List<ReceiptListResponse>> getReceiptByEnterId(@Valid @RequestBody QueryReceiptByEnterIdRequest request) {
        return getResult(x -> receiptService.getReceiptByEnterId(x), request);
    }

    //endregion


    //region ==================== 礼宾台相关接口 ====================

    /**
     * 新增/编辑礼宾台
     */
    @CheckPermission(PermissionList.RECEIPT_CONCIERGE_LIST)
    @ApiOperation("新增/编辑礼宾台")
    @PostMapping("/concierge/save")
    public BizResult<Boolean> saveConcierge(@Valid @RequestBody SaveConciergeRequest request) {
        return getResult(x -> conciergeService.saveConcierge(x), request);
    }

    /**
     * 启用/禁用礼宾台
     */
    @CheckPermission(PermissionList.RECEIPT_CONCIERGE_LIST)
    @ApiOperation("启用/禁用礼宾台")
    @PostMapping("/concierge/updateStatus")
    public BizResult<Boolean> updateConciergeStatus(@Valid @RequestBody UpdateConciergeStatusRequest request) {
        return getResult(x -> conciergeService.updateConciergeStatus(x), request);
    }

    /**
     * 查询礼宾台列表
     */
    @CheckPermission(PermissionList.RECEIPT_CONCIERGE_LIST)
    @ApiOperation("分页查询礼宾台列表")
    @PostMapping("/concierge/getPager")
    public BizResult<Pager<ConciergeResponse>> getConciergePager(@Valid @RequestBody ConciergePagerRequest request) {
        return getResult(x -> conciergeService.getConciergePager(x), request);
    }

    @ApiOperation("查询礼宾台列表")
    @PostMapping("/concierge/list")
    public BizResult<List<ConciergeModel>> getConciergeList(@Valid @RequestBody ConciergeListRequest request) {
        return getResult(x -> conciergeService.getConciergeList(x), request);
    }

    //endregion

    //region ==================== 活动分类相关接口 ====================

    /**
     * 新增/编辑活动分类
     */
    @CheckPermission(PermissionList.RECEIPT_CLASSIFY_LIST)
    @ApiOperation("新增/编辑活动分类")
    @PostMapping("/classify/save")
    public BizResult<Boolean> saveClassify(@Valid @RequestBody SaveClassifyRequest request) {
        return getResult(x -> classifyService.saveClassify(x), request);
    }

    /**
     * 启用/禁用活动分类
     */
    @CheckPermission(PermissionList.RECEIPT_CLASSIFY_LIST)
    @ApiOperation("启用/禁用活动分类")
    @PostMapping("/classify/updateStatus")
    public BizResult<Boolean> updateClassifyStatus(@Valid @RequestBody UpdateClassifyStatusRequest request) {
        return getResult(x -> classifyService.updateClassifyStatus(x), request);
    }

    /**
     * 查询活动分类列表
     */
    @CheckPermission(PermissionList.RECEIPT_CLASSIFY_LIST)
    @ApiOperation("分页查询活动分类列表")
    @PostMapping("/classify/getPager")
    public BizResult<Pager<ClassifyResponse>> getClassifyPager(@Valid @RequestBody ClassifyPagerRequest request) {
        return getResult(x -> classifyService.getClassifyPager(x), request);
    }

    @ApiOperation("查询活动分类列表")
    @PostMapping("/classify/list")
    public BizResult<List<ClassifyModel>> getClassifyList(@Valid @RequestBody ClassifyListRequest request) {
        return getResult(x -> classifyService.getClassifyList(x), request);
    }

    //endregion

    //region ==================== 全局配置相关接口 ====================

    /**
     * 保存/编辑全局配置
     */
    @CheckPermission(PermissionList.RECEIPT_GLOBAL_CONFIG_VIEW)
    @ApiOperation("保存/编辑全局配置")
    @PostMapping("/globalConfig/save")
    public BizResult<Boolean> saveGlobalConfig(@Valid @RequestBody SaveGlobalConfigRequest request) {
        return getResult(x -> globalConfigService.saveGlobalConfig(x), request);
    }

    /**
     * 查询全局配置
     */
    @CheckPermission(PermissionList.RECEIPT_GLOBAL_CONFIG_VIEW)
    @ApiOperation("查询全局配置")
    @PostMapping("/globalConfig/get")
    public BizResult<GlobalConfigResponse> getGlobalConfig(@Valid @RequestBody GetGlobalConfigRequest request) {
        return getResult(x -> globalConfigService.getGlobalConfig(x.getMallID()), request);
    }

    //endregion


    @CheckPermission(PermissionList.RECEIPT_MANAGE)
    @ApiOperation("删除异常消费小票")
    @PostMapping("/deleteReceipt")
    public BizResult<Boolean> deleteReceipt(@Valid @RequestBody BaseIdRequest request) {
        return getResult(x -> receiptService.deleteReceipt(x), request);
    }
}
