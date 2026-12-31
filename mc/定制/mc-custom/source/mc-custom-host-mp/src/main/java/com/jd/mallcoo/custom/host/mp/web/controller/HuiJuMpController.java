package com.jd.mallcoo.custom.host.mp.web.controller;

import cn.hutool.core.date.DateTime;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.annotations.MobileDesensitized;
import com.jd.mallcoo.custom.common.enums.hj.ServiceTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.*;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.GetWhiteListRequest;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.GetWhiteListResponse;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.ChangeGiftActivityRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.UpdateRankRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.*;
import com.jd.mallcoo.custom.mp.contract.response.huiju.*;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuService;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import javax.validation.Valid;
import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/HJ")
@Api(tags = "荟聚相关定制接口")
public class HuiJuMpController extends BaseController {

    @Autowired
    private HuiJuService huiJuService;

    @Autowired
    private AuthApiClientProxy clientProxy;

    @ApiOperation("查询荟聚服务聚合页配置")
    @RequestMapping(value = "/GetAggregationList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_AGGREGATION)
    public BizResult<Pager<ServiceAggregationResponse>> getAggregationList(@RequestBody GetReceiveAggregationRequest request) {
        return huiJuService.getAggregationList(request);
    }

    //删除聚合分类
    @ApiOperation("删除聚合分类")
    @RequestMapping(value = "/DeleteAggregationInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_AGGREGATION)
    public BizResult<Boolean> deleteAggregationInfo(@RequestBody IdRequest request) {
        return huiJuService.deleteAggregationInfo(request);
    }


    //更新权重值
    @ApiOperation("更新聚合分类权重")
    @RequestMapping(value = "/UpdateServiceRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_AGGREGATION)
    public BizResult<Boolean> updateServiceRank(@RequestBody SaveServiceAggregationRequest request) {
        return huiJuService.updateServiceRank(request);
    }

    @ApiOperation("查询荟聚服务功能详情")
    @RequestMapping(value = "/GetAggregationDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_AGGREGATION)
    public BizResult<ServiceAggregationResponse> getAggregationDetail(@RequestBody IdRequest request) {
        return huiJuService.getAggregationDetail(request);
    }

    @ApiOperation("保存荟聚服务功能详情")
    @RequestMapping(value = "/SaveServiceAggregation", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_AGGREGATION)
    public BizResult<Boolean> saveServiceAggregation(@RequestBody SaveServiceAggregationRequest request) {
        return huiJuService.saveServiceAggregation(request);
    }

    @ApiOperation("查询各分类明细列表")
    @RequestMapping(value = "/GetClassificationDetailList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_AGGREGATION)
    public BizResult<Pager<ReceiveServiceItemResponse>> getClassificationDetailListByType(@RequestBody GetReceiveServiceItemInfoRequest request) {
        return huiJuService.getClassificationDetailListByType(request);
    }

    @ApiOperation("获取分类服务全局配置")
    @RequestMapping(value = "/GetReceiveServiceConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICECONFIG)
    public BizResult<ReceiveServiceConfigResponse> getReceiveServiceConfigByType(@RequestBody GetReceiveServiceConfigRequest request) {
        return huiJuService.getReceiveServiceConfigByType(request);
    }

    //SaveReceiveServiceConfig
    @ApiOperation("保存分类服务全局配置")
    @RequestMapping(value = "/SaveReceiveServiceConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICECONFIG)
    public BizResult<Boolean> saveReceiveServiceConfig(@RequestBody SaveReceiveServiceConfigRequest request) {
        return huiJuService.saveReceiveServiceConfig(request);
    }


    @ApiOperation("获取分类服务 物品列表")
    @RequestMapping(value = "/GetReceiveServiceItemList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<Pager<ReceiveServiceItemResponse>> getReceiveServiceItemList(@RequestBody GetReceiveServiceItemInfoRequest request) {
        return huiJuService.getReceiveServiceItemList(request);
    }

    @ApiOperation("查询荟聚分类服务 物品详情")
    @RequestMapping(value = "/GetReceiveServiceItemInfoDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<ReceiveServiceItemResponse> getReceiveServiceItemInfoDetail(@RequestBody IdRequest request) {
        return huiJuService.getReceiveServiceItemInfoDetail(request);
    }

    @ApiOperation("查询商场卡级信息")
    @RequestMapping(value = "/GetMemberCardConfig", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.CYDYC_MP_ShopRental_CONFIG)
    public BizResult<List<MemberCardReceiveModel>> getMemberCardConfig(@RequestBody BaseMallIDRequest request) {
        return huiJuService.getMemberCardConfig(request);
    }

    @ApiOperation("保存荟聚分类服务 物品详情")
    @RequestMapping(value = "/SaveReceiveServiceItemInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<Boolean> saveReceiveServiceItemInfo(@RequestBody SaveReceiveServiceItemInfoRequest request) {
        return huiJuService.saveReceiveServiceItemInfo(request);
    }

    @ApiOperation("更新领取物品投放数量")
    @RequestMapping(value = "/UpdateReceiveItemPutInNum", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<Boolean> updateReceiveItemPutInNum(@RequestBody @Valid SaveReceiveServiceItemInfoRequest request) {
        return huiJuService.updateReceiveItemPutInNum(request);
    }


    @ApiOperation("删除荟聚分类服务 物品")
    @RequestMapping(value = "/DeleteReceiveServiceItemInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<Boolean> deleteReceiveServiceItemInfo(@RequestBody @Valid ChangeGiftActivityRequest request) {
        return huiJuService.deleteReceiveServiceItemInfo(request);
    }


    @ApiOperation("获取分类服务 订单列表")
    @RequestMapping(value = "/GetReceiveServiceItemOrderList", method = RequestMethod.POST)
    @MobileDesensitized("mobile")
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<Pager<ReceiveServiceOrderResponse>> getReceiveServiceItemOrderList(@RequestBody GetReceiveServiceItemOrderRequest request) {
        return huiJuService.getReceiveServiceItemOrderList(request);
    }

    @ApiOperation("导出分类服务 订单列表")
    @GetMapping("/ExportConvenientRecordList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM_EXPORT)
    public ResponseEntity<byte[]> exportConvenientRecordList(GetReceiveServiceItemOrderRequest request) throws Exception {
        request.setPageIndex(0);
        huiJuService.saveExportRecord(request.getType() == 1 ? ServiceTypeEnum.GOODSCOLLECTION : ServiceTypeEnum.GIFTWRAPPING, request.getMallID(), JSONObject.toJSON(request).toString());
        Pager<ReceiveServiceOrderResponse> data = huiJuService.getReceiveServiceItemOrderList(request).getData();
        return export(data.getData(), ReceiveServiceOrderResponse.class, request.getType() == 1 ? "便民服务订单记录" : "礼品包装订单记录" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")));
    }


    @ApiOperation("获取分类服务 订单详情")
    @RequestMapping(value = "/GetReceiveServiceItemOrderDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<ReceiveServiceOrderResponse> getReceiveServiceItemOrderDetail(@RequestBody IdRequest request) {
        return huiJuService.getReceiveServiceItemOrderDetail(request);
    }


    @ApiOperation("获取物品/礼品订单日志")
    @RequestMapping(value = "/GetReceiveServiceItemOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_RECEIVESERVICEITEM)
    public BizResult<List<OperateLogDto>> getReceiveServiceItemOrderLogs(@RequestBody IdRequest request) {
        return huiJuService.getReceiveServiceItemOrderLogs(request);
    }


    //region  广播服务，失物招领

    @ApiOperation("根据类型和商场ID全局配置")
    @RequestMapping(value = "/GetServiceRegisterConfig", method = RequestMethod.POST)
    public ResultVO getServiceRegisterConfig(@RequestBody GetServiceRegisterConfigRequest request) {
        var result = new BizResult<ServiceRegisterConfigDto>();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var isHasPermission = false;
        if (request.getType() == 3) {
            //广播
            isHasPermission = clientProxy.appointHasPermission(String.valueOf(currentUser.getId()), PermissionList.HJ_SERVICE_BROADCAST, "");
        } else if (request.getType() == 4) {
            //失物
            isHasPermission = clientProxy.appointHasPermission(String.valueOf(currentUser.getId()), PermissionList.HJ_SERVICE_LOST_ARTICLE, "");
        } else {
            result = new BizResult<>(0, "参数异常");
        }
        if (!isHasPermission) {
            return new ResultVO(1009, "没有权限");
        }
        result = huiJuService.getServiceRegisterConfig(request);
        return new ResultVO<>(result);
    }

    @ApiOperation("根据类型和商场ID更新全局配置")
    @RequestMapping(value = "/UpdateServiceRegisterConfig", method = RequestMethod.POST)
    public ResultVO updateServiceRegisterConfig(@RequestBody UpdateServiceRegisterConfigRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var isHasPermission = false;
        if (request.getType() == 3) {
            //广播
            isHasPermission = clientProxy.appointHasPermission(String.valueOf(currentUser.getId()), PermissionList.HJ_SERVICE_BROADCAST, "");
        } else if (request.getType() == 4) {
            //失物
            isHasPermission = clientProxy.appointHasPermission(String.valueOf(currentUser.getId()), PermissionList.HJ_SERVICE_LOST_ARTICLE, "");
        } else {
            return new ResultVO(new BizResult<>(0, "参数异常"));
        }
        if (!isHasPermission) {
            return new ResultVO(1009, "没有权限");
        }
        return new ResultVO(huiJuService.updateServiceRegisterConfig(request));
    }
    //region 广播服务

    @ApiOperation("获取广播订单")
    @RequestMapping(value = "/Page/GetBroadcastRegistrationRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_BROADCAST)
    @MobileDesensitized("mobile")
    public BizResult<Pager<BroadcastRegistrationRecordDto>> getBroadcastRegistrationRecordPageList(@RequestBody BroadcastRegistrationRecordRequest request) {
        return huiJuService.getBroadcastRegistrationRecordPageList(request);
    }

    @ApiOperation("导出广播订单")
    @GetMapping(value = "/Export/BroadcastRegistrationRecord")
    @CheckPermission(PermissionList.HJ_SERVICE_BROADCAST_EXPORT)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportBroadcastRegistrationRecordPageList(BroadcastRegistrationRecordRequest request) throws Exception {
        request.setPageIndex(0);
        huiJuService.saveExportRecord(ServiceTypeEnum.RADIOBROADCAST, request.getMallID(), JSONObject.toJSON(request).toString());
        var data = huiJuService.getBroadcastRegistrationRecordExportList(request);
        return export(data, ExportBroadcastRegistrationRecordDto.class, "广播订单");
    }

    @ApiOperation("获取广播订单详情")
    @RequestMapping(value = "/GetBroadcastRegistrationRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_BROADCAST)
    public BizResult<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecord(@RequestBody IdRequest request) {
        return huiJuService.getBroadcastRegistrationRecord(request);
    }

    @ApiOperation("获取广播订单日志")
    @RequestMapping(value = "/GetBroadcastRegistrationRecordLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_BROADCAST)
    public BizResult<List<OperateLogDto>> getBroadcastRegistrationRecordLogs(@RequestBody IdRequest request) {
        return huiJuService.getBroadcastRegistrationRecordLogs(request);
    }

    @ApiOperation("变更订单状态")
    @RequestMapping(value = "/UpdateBroadcastRegistrationRecordStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_BROADCAST)
    public BizResult<Boolean> UpdateBroadcastRegistrationRecordStatus(@RequestBody UpdateBroadcastRegistrationRecordStatusRequest request) {
        return huiJuService.UpdateBroadcastRegistrationRecordStatus(request);
    }
    //endregion
    //region 失物招领

    @ApiOperation("获取失物招领订单")
    @RequestMapping(value = "/Page/GetLostArticleRegistrationRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    @MobileDesensitized("mobile")
    public BizResult<Pager<LostArticleRegistrationRecordDto>> getLostArticleRegistrationRecordPageList(@RequestBody LostArticleRegistrationRecordRequest request) {
        return huiJuService.getLostArticleRegistrationRecordPageList(request);
    }

    @ApiOperation("招领登记")
    @RequestMapping(value = "/LostAndFoundRegistration", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult lostAndFoundRegistration(@RequestBody LostAndFoundRegistrationRequest request) {
        return huiJuService.lostAndFoundRegistration(request);
    }

    @ApiOperation("验证会员")
    @RequestMapping(value = "/CheckMember", method = RequestMethod.POST)
    public BizResult<CheckMemberDto> checkMember(@RequestBody CheckMemberRequest request) {
        return huiJuService.checkMember(request);
    }

    @ApiOperation("获取订单详情")
    @RequestMapping(value = "/GetLostArticleRegistrationRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecord(@RequestBody IdRequest request) {
        return huiJuService.getLostArticleRegistrationRecord(request);
    }

    @ApiOperation("获取失物订单日志")
    @RequestMapping(value = "/GetLostArticleRegistrationRecordLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult<List<OperateLogDto>> getLostArticleRegistrationRecordLogs(@RequestBody IdRequest request) {
        return huiJuService.getLostArticleRegistrationRecordLogs(request);
    }

    @ApiOperation("变更领取状态")
    @RequestMapping(value = "/Update/LostArticle/RegistrationStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult updateLostArticleRegistrationStatus(@RequestBody UpdateLostArticleRegistrationStatusRequest request) {
        return huiJuService.updateLostArticleRegistrationStatus(request);
    }

    @ApiOperation("变更失物状态")
    @RequestMapping(value = "/Update/LostArticle/LostArticleStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult updateLostArticleStatus(@RequestBody UpdateLostArticleStatusRequest request) {
        return huiJuService.updateLostArticleStatus(request);
    }

    @ApiOperation("批量取消")
    @RequestMapping(value = "/Update/LostArticle/BatchCancelLostArticle", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult batchCancelLostArticle(@RequestBody BatchCancelLostArticleRequest request) {
        return huiJuService.batchCancelLostArticle(request);
    }

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @ApiOperation("导出失物、招领订单")
    @RequestMapping(value = "/Export/LostArticleRegistrationRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE_EXPORT)
    public BizResult exportLostArticleRegistrationRecordPageList(@RequestBody LostArticleRegistrationRecordRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getLostArticleRegistrationRecordExportList(request);
        if (request.getProjectType() == 1) {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(20054);
            addExportRequest.setFilterExp(JsonUtil.obj2String(request));
            addExportRequest.setGroupID(0L);
            commonUploadUtil.exportExcel(ModelConverterUtil.toVos(data, ExportLostAndFoundRecordDto.class), addExportRequest, request.getExportField(), "客服台招领登记列表" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExportLostAndFoundRecordDto.class);
            huiJuService.saveExportRecord(10, request.getMallID(), JSONObject.toJSON(request).toString(), request.getExportField());
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(20053);
            addExportRequest.setFilterExp(JsonUtil.obj2String(request));
            addExportRequest.setGroupID(0L);
            commonUploadUtil.exportExcel(ModelConverterUtil.toVos(data, ExportLostArticleRecordDto.class), addExportRequest, request.getExportField(), "失物订单列表" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExportLostArticleRecordDto.class);
            huiJuService.saveExportRecord(ServiceTypeEnum.LOSTANDFOUND, request.getMallID(), JSONObject.toJSON(request).toString(), request.getExportField());
        }
        return new BizResult();
    }

    /**
     * 匹配相关客服台订单或者失物订单
     *
     * @param request
     * @return
     */
    @ApiOperation("匹配相关客服台订单或者失物订单")
    @RequestMapping(value = "/GetLostArticleRegistrationRecord/ByParameterCode", method = RequestMethod.POST)
    public BizResult<List<LostArticleRegistrationRecordDto>> getLostArticleRegistrationRecordByParameterCode(@RequestBody LostArticleRegistrationRecordByParameterCodeRequest request) {
        return huiJuService.getLostArticleRegistrationRecordByParameterCode(request);
    }

    /**
     * 获取最后一次导出字段
     *
     * @return
     */
    @ApiOperation("获取最后一次导出字段")
    @RequestMapping(value = "/Export/getExportFieldList", method = RequestMethod.POST)
    public BizResult<List<String>> getExportFieldList(@RequestBody ExportFieldListRequest request) {
        return huiJuService.getExportFieldList(request);
    }

    /**
     * 查询导出记录
     *
     * @param request
     * @return
     */
    @ApiOperation("查询导出记录")
    @RequestMapping(value = "/Export/GetExportRecordList", method = RequestMethod.POST)
    public BizResult<Pager<ExportRecordDto>> getExportRecordList(@RequestBody ExportRecordRequest request) {
        return huiJuService.getExportRecordList(request);
    }

    /**
     * 获取分类列表
     *
     * @return
     */
    @ApiOperation("获取分类列表")
    @RequestMapping(value = "/Page/GetServiceRegisterCategory", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult<Pager<HJServiceRegisterCategoryDto>> getServiceRegisterCategoryList(@RequestBody ServiceRegisterCategoryListRequest request) {
        return huiJuService.getServiceRegisterCategoryList(request);
    }

    /**
     * 获取分类详情
     *
     * @param request
     * @return
     */
    @ApiOperation("获取分类详情")
    @RequestMapping(value = "/GetServiceRegisterCategory", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult<HJServiceRegisterCategoryDto> getServiceRegisterCategory(@RequestBody ServiceRegisterCategoryRequest request) {
        return huiJuService.getServiceRegisterCategory(request);
    }

    /**
     * 更新分类
     *
     * @return
     */
    @ApiOperation("更新分类")
    @RequestMapping(value = "/Update/ServiceRegisterCategory", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult updateServiceRegisterCategory(@RequestBody UpdateServiceRegisterCategoryRequest request) {
        return huiJuService.updateServiceRegisterCategory(request);
    }

    /**
     * 变更分类状态
     *
     * @return
     */
    @ApiOperation("变更分类状态")
    @RequestMapping(value = "/Update/ServiceRegisterCategory/Status", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_SERVICE_LOST_ARTICLE)
    public BizResult updateServiceRegisterCategoryStatus(@RequestBody UpdateServiceCategoryStatusRequest request) {
        return huiJuService.updateServiceRegisterCategoryStatus(request);
    }
    //endregion
    //endregion

    //region 小程序评分

    /**
     * 获取标签列表
     *
     * @param request
     * @return
     */
    @ApiOperation("获取标签列表")
    @RequestMapping(value = "/AppComment/GetLabelPageList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public BizResult<Pager<AppCommentLabelDto>> getLabelPageList(@RequestBody LabelPageListRequest request) {
        return huiJuService.getLabelPageList(request);
    }

    /**
     * 获取标签详情
     *
     * @param request
     * @return
     */
    @ApiOperation("获取标签详情")
    @RequestMapping(value = "/AppComment/GetLabel", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public BizResult<AppCommentLabelDto> getLabel(@RequestBody IdRequest request) {
        return huiJuService.getLabel(request);
    }

    /**
     * 编辑标签
     *
     * @param request
     * @return
     */
    @ApiOperation("获取标签详情")
    @RequestMapping(value = "/AppComment/UpdateLabel", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public BizResult updateLabel(@RequestBody UpdateLabelRequest request) {
        return huiJuService.updateLabel(request);
    }

    /**
     * 编辑权重
     *
     * @param request
     * @return
     */
    @ApiOperation("编辑权重")
    @RequestMapping(value = "/AppComment/UpdateRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public BizResult updateLabelRank(@RequestBody UpdateRankRequest request) {
        return huiJuService.updateLabelRank(request);
    }

    /**
     * 获取评论列表
     *
     * @param request
     * @return
     */
    @ApiOperation("编辑权重")
    @RequestMapping(value = "/AppComment/GetAppCommentList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public BizResult getAppCommentList(@RequestBody AppCommentListRequest request) {
        return huiJuService.getAppCommentList(request);
    }

    /**
     * 编辑状态
     *
     * @param request
     * @return
     */
    @ApiOperation("编辑状态")
    @RequestMapping(value = "/AppComment/updateStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public BizResult updateLabelStatus(@RequestBody UpdateStatusRequest request) {
        return huiJuService.updateLabelStatus(request);
    }

    @ApiOperation("导出反馈记录")
    @GetMapping("/AppComment/ExportCommentRecordList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_APP_COMMENT)
    public ResponseEntity<byte[]> exportCommentRecordList(AppCommentListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuService.getCommentRecordExportList(request);
        return export(data, AppCommentRecordDto.class, "反馈记录");
    }
    //endregion

    //region 荟聚员工认证

    @CheckPermission(PermissionList.HJEmployee)
    @PostMapping("getHJEmployee")
    public BizResult<com.jd.mallcoo.contract.Pager<HJEmployeeResponse>> getHJEmployee(@RequestBody HJEmployeeRequest request) {
        return getResult(x -> huiJuService.getHJEmployee(x), request);
    }

    @CheckPermission(PermissionList.HJEmployee)
    @PostMapping("ApprovalHJEmployee")
    public BizResult<Boolean> ApprovalHJEmployee(@RequestBody HJEmployeeStatusRequest request) {
        return getResult(x -> huiJuService.ApprovalHJEmployee(x), request);
    }

    @CheckPermission(PermissionList.HJEmployee)
    @PostMapping("revokeAuthentication")
    public BizResult<Boolean> revokeAuthentication(@RequestBody IdRequest request) {
        return getResult(x -> huiJuService.revokeAuthentication(x), request);
    }


    @CheckPermission(PermissionList.HJEmployee)
    @PostMapping("getHJOfficeConfig")
    public BizResult<com.jd.mallcoo.contract.Pager<HJOfficeConfigResponse>> getHJOfficeConfig(@RequestBody getHJOfficeConfigRequest request) {
        return getResult(x -> huiJuService.getHJOfficeConfig(x), request);
    }

    @CheckPermission(PermissionList.HJEmployee)
    @PostMapping("saveHJOfficeConfig")
    public BizResult<Boolean> saveHJOfficeConfig(@RequestBody SimpleRequest<String> request) {
        return getResult(x -> huiJuService.saveHJOfficeConfig(x), request);
    }

    @CheckPermission(PermissionList.HJEmployee)
    @PostMapping("delHJOfficeConfig")
    public BizResult<Boolean> delHJOfficeConfig(@RequestBody IdRequest request) {
        return getResult(x -> huiJuService.delHJOfficeConfig(x), request);
    }


    @ApiOperation("导出员工认证列表")
    @GetMapping("/ExportHJEmployee")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJEmployee)
    public ResponseEntity<byte[]> exportHJEmployee(HJEmployeeRequest request) throws Exception {
        request.setNeedPage(false);
        var data = huiJuService.getHJEmployee(request).getData();
        String fileName = "员工认证列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, HJEmployeeResponse.class, fileName);
    }

    @ApiOperation("批量为已认证员工打标签")
    @PostMapping("batchTagHJEmployee")
    @CheckPermission(PermissionList.HJEmployee)
    public BizResult<BatchTagHJEmployeeResponse> batchTagHJEmployee(@RequestBody BatchTagHJEmployeeRequest request) {
        return huiJuService.batchTagHJEmployee(request);
    }


    //endregion


    //region 荟聚 集团 退订短信用户 打标签
    @RequestMapping(value = "/GetUnsubscribeUserList", method = RequestMethod.POST)
    @ApiOperation("退订用户列表")
    @CheckPermission(PermissionList.HJ_BI_UNSUBSCRIBE_USER_TAG_NAME)
    public BizResult<Pager<GetUnsubscribeUserListResponse>> GetUnsubscribeUserList(@RequestBody GetWhiteListRequest request) {
        return getResult(x -> huiJuService.getUnsubscribeUserList(x), request);
    }

    @PostMapping("/importUnsubscribeUser")
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入退订短信用户名单")
    @CheckPermission(PermissionList.HJ_BI_UNSUBSCRIBE_USER_TAG_NAME)
    public BizResult<Boolean> importUnsubscribeUser(MultipartFile file, @RequestParam Long mallID) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        var val = huiJuService.importUnsubscribeUser(inputStream, mallID);
        return new BizResult(val);
    }

    //endregion

    //region 荟聚集团 商户图片管理

    @ApiOperation("获取商户列表")
    @RequestMapping(value = "/Merchant/GetMerchantList", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.HJ_MerchantImage)
    public BizResult<List<HJMerchantSimpleResponse>> getMerchantList(@RequestBody BaseMallIDRequest request) {
        return huiJuService.queryMerchantList(request);
    }

    @ApiOperation("保存商户图片")
    @RequestMapping(value = "/Merchant/Image/Save", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.HJ_MerchantImage_Edit)
    public BizResult<Boolean> saveMerchantImage(@RequestBody @Valid HJMerchantImageSaveRequest request) {
        return huiJuService.saveMerchantImage(request);
    }

    @ApiOperation("查询商户图片记录列表")
    @RequestMapping(value = "/Merchant/Image/PageList", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.HJ_MerchantImage)
    public BizResult<Pager<HJMerchantImageResponse>> queryMerchantImagePageList(@RequestBody HJMerchantImagePageRequest request) {
        return huiJuService.queryMerchantImagePageList(request);
    }

    @ApiOperation("更新商户图片记录状态")
    @RequestMapping(value = "/Merchant/Image/UpdateStatus", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.HJ_MerchantImage_Edit)
    public BizResult<Boolean> updateMerchantImageStatus(@RequestBody @Valid HJMerchantImageStatusRequest request) {
        return huiJuService.updateMerchantImageStatus(request);
    }

    //endregion

}
