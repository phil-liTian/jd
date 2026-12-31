package com.jd.mallcoo.custom.host.mp.web.controller;


import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.OAIntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.ScrollMessageConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint.ExchangeConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint.ExchangeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.*;
import com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint.ExchangeRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint.UpdateExchangeConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.xhj.ConsumptionDeductionResponse;
import com.jd.mallcoo.custom.mp.contract.response.xhj.GetInfoByCardNoResponse;
import com.jd.mallcoo.custom.mp.contract.response.xhj.UpdateIntegralDeductionRuleResponse;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.XHJService;
import com.jd.mallcoo.custom.mpcore.utils.CellMeta;
import com.jd.mallcoo.custom.mpcore.utils.CellRange;
import com.jd.mallcoo.custom.mpcore.utils.CellStyleData;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.poi.ss.usermodel.HorizontalAlignment;
import org.apache.poi.ss.usermodel.VerticalAlignment;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/XHJ")
@Api(tags = "新鸿基后台接口")
public class XHJController extends BaseController {

    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private XHJService xhjService;

    //region 组件配置 MP 接口
    /**
     * 获取组件配置
     * @param request
     * @return
     */
    @ApiOperation("获取组件配置")
    @PostMapping(value = "/GetScrollMessageConfig")
    public BizResult<ScrollMessageConfigDto> getScrollMessageConfig(@RequestBody BaseMallIDRequest request) {
        return xhjService.getScrollMessageConfig(request);
    }

    /**
     * 更新组件内容
     * @param request
     * @return
     */
    @ApiOperation("获取组件配置")
    @PostMapping(value = "/UpdateScrollMessageConfig")
    public BizResult updateScrollMessageConfig(@RequestBody UpdateScrollMessageConfigRequest request)
    {
        return xhjService.updateScrollMessageConfig(request);
    }
    //endregion 组件配置


    //region 新鸿基-积分抵现 MP 接口
    /**
     * 获取配置列表
     * @param request
     * @return
     */
    @ApiOperation("获取积分抵现活动列表")
    @PostMapping(value = "/GetIntegralDeductionRuleList")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionConfig)
    public BizResult<Pager<IntegralDeductionRuleDto>> getIntegralDeductionRuleList(@RequestBody IntegralDeductionRuleRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionRuleList(x), request);
    }

    @ApiOperation("获取积分抵现活动详情")
    @PostMapping(value = "/GetIntegralDeductionRuleDetail")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionConfig)
    public BizResult<IntegralDeductionRuleDto> getIntegralDeductionRuleDetail(@RequestBody BaseIdRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionRuleDetail(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionRuleStatus")
    @ApiOperation("修改活动状态")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionConfig_Edit)
    public BizResult<UpdateIntegralDeductionRuleResponse> updateIntegralDeductionRuleStatus(@RequestBody UpdateStatusRequest request) {
        return getResult(x -> xhjService.updateIntegralDeductionRuleStatus(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionRule")
    @ApiOperation("新增，编辑积分抵现规则")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionConfig_Edit)
    public BizResult<UpdateIntegralDeductionRuleResponse> updateIntegralDeductionRule(@RequestBody @Valid SaveIntegralDeductionRuleRequest request) {
        return getResult(x -> xhjService.updateIntegralDeductionRule(x), request);
    }


    @ApiOperation("获取积分抵现记录列表")
    @PostMapping(value = "/GetIntegralDeductionRecordList")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionRecord)
    public BizResult<Pager<IntegralDeductionRecordDto>> getIntegralDeductionRecordList(@RequestBody IntegralDeductionRecordRequest request) {
        return getResult(x -> xhjService.getIntegralDeductionRecordList(x), request);
    }


    @PostMapping(value = "/GetIntegralDeductionRecordLogs")
    @ApiOperation("查询抵扣记录操作日志")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionRecord)
    public BizResult<List<OperateLogDto>> getIntegralDeductionRecordLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> xhjService.getIntegralDeductionRecordLogs(x), request);
    }

    /**
     * 管理员发起撤销操作回滚积分
     * @param request
     * @return
     */
    @ApiOperation("管理员发起撤销操作回滚积分")
    @RequestMapping(value = "/RollbackIntegralByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XHJ_IntegralDeductionRecord_Revoke)
    public BizResult<Boolean> rollbackIntegralByAdmin(@RequestBody RollbackIntegralByAdminRequest request){
        return getResult(x -> xhjService.rollbackIntegralByAdmin(x), request);
    }


    @ApiOperation("积分抵现记录导出")
    @CheckPermission(PermissionList.XHJ_IntegralDeductionRecord_Export)
    @RequestMapping(value = "/downloadOffRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadOffRecord(
            IntegralDeductionRecordRequest request) throws Exception {

        var mallRequest = new GetMallInfoRequest();
        mallRequest.setMallid(request.getMallID());
        var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
        request.setPageIndex(0);
        var data = xhjService.getIntegralDeductionRecordList(request);
        var metaList = ExcelUtil.initCellMetas(data.getData(), IntegralDeductionRecordDto.class, 6);
        CellStyleData style = new CellStyleData(HorizontalAlignment.LEFT, VerticalAlignment.BOTTOM);
        metaList.add(new CellMeta(new CellRange(0, 7), style, 0, 0, "\n \n \n", 5).setHeight(1000));
        metaList.add(new CellMeta(new CellRange(0, 7), style, 2, 0, "商户联系人及头衔：", 0));
        metaList.add(new CellMeta(new CellRange(0, 7), style, 3, 0, "办公室电话：", 0));
        metaList.add(new CellMeta(new CellRange(0, 7), style, 4, 0, "电邮：", 0));
        metaList.add(new CellMeta(new CellRange(0, 7), style, 5, 0, "#-------------------------------------------------------------------------------------------------顾客消费详情-------------------------------------------------------------------------------------------------#", 0));
        var datasize = data.getData().size();
        metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 7, 0, "#----------------------------------------------------------------------------------------------顾客消费详情结束----------------------------------------------------------------------------------------------#", 0));
        metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 8, 0, String.format("#抵扣总金额：%.2f", data.getData().stream().mapToDouble(IntegralDeductionRecordDto::getDeductionAmount).sum()), 0));
        metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 9, 0, String.format("#消费总积分：%.2f", data.getData().stream().mapToDouble(IntegralDeductionRecordDto::getUseBonus).sum()), 0));
        var sumOp=data.getData().stream().map(IntegralDeductionRecordDto::getAmount).reduce(Double::sum);
        Double sum=0D;
        if(sumOp.isPresent()){
            sum= sumOp.get();
        }
        metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 10, 0, String.format("#消费总金额：%.2f", sum), 0));
        metaList.add(new CellMeta(new CellRange(0, 7), style, datasize + 11, 0, "", 0).setHeight(500));
        metaList.add(new CellMeta(new CellRange(0, 3), style, datasize + 12, 0, "签收及核实", 0));
        metaList.add(new CellMeta(new CellRange(0, 4), style, datasize + 12, 3, "确认签署及盖章", 0));


        metaList.add(new CellMeta(new CellRange(0, 3), style, datasize + 15, 0, "_______________", 0));
        metaList.add(new CellMeta(new CellRange(0, 4), style, datasize + 15, 3, "_______________", 0));
        metaList.add(new CellMeta(new CellRange(0, 3), style, datasize + 16, 0, String.format("%s商场推广部", mallInfo.getData().MallName), 0));
        metaList.add(new CellMeta(new CellRange(0, 4), style, datasize + 16, 3, "参与商户负责职员名称", 0));

//        if (request.getShopId() > 0) {
//            metaList.add(new CellMeta(new CellRange(0, 7), style, 1, 0, String.format("商户名称及店号：%s", data.getData().get(0).getShopName()), 0));
//        } else {
            metaList.add(new CellMeta(new CellRange(0, 7), style, 1, 0, String.format("商户名称及店号：%s", mallInfo.getData().MallName), 0));
//        }
        return exportV3(metaList, "积分抵现记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")));
    }



    //endregion  MP 接口

    //region 新鸿基-积分抵现 OA 接口
    @ApiOperation("查询会员及抵扣规则信息")
    @RequestMapping(value = "/OA/GetInfoByCardNo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XHJ_IntegralDeduction_OA_API)
    public BizResult<GetInfoByCardNoResponse> getInfoByCardNo(@RequestBody GetUserInfoRequest request){
        return getResult(x -> xhjService.getInfoByCardNo(x), request);
    }

    @ApiOperation("消费抵扣")
    @RequestMapping(value = "/OA/ConsumptionDeduction", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XHJ_IntegralDeduction_OA_API)
    public BizResult<ConsumptionDeductionResponse> consumptionDeduction(@RequestBody ConsumptionDeductionRequest request){
        return getResult(x -> xhjService.consumptionDeduction(x), request);
    }

    @ApiOperation("上传小票")
    @RequestMapping(value = "/OA/UpdateOrderByImageUrl", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XHJ_IntegralDeduction_OA_API)
    public BizResult<Boolean> updateOrderByImageUrl(@RequestBody UpdateOrderByImageUrlRequest request){
        return getResult(x -> xhjService.updateOrderByImageUrl(x), request);
    }

    @ApiOperation("抵扣记录")
    @RequestMapping(value = "/OA/GetDeductionRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XHJ_IntegralDeduction_OA_API)
    public BizResult<Pager<OAIntegralDeductionRecordDto>> getDeductionRecord(@RequestBody IntegralDeductionRecordRequest request){
        return getResult(x -> xhjService.getDeductionRecord(x), request);
    }

    @ApiOperation("积分抵现记录导出")
    @CheckPermission(PermissionList.XHJ_IntegralDeduction_OA_API)
    @RequestMapping(value = "/OA/DownloadRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadRecord(
            IntegralDeductionRecordRequest request) throws Exception {
        request.setPageIndex(0);
        var data = xhjService.getDeductionRecord(request).getData();
        String fileName = "积分抵现记录-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, OAIntegralDeductionRecordDto.class, fileName);
    }

    @ApiOperation("下载积分抵现记录")
    @CheckPermission(PermissionList.XHJ_IntegralDeduction_OA_API)
    @RequestMapping(value = "/OA/DownloadPDF", method = RequestMethod.POST)
    public BizResult<String> downloadPDF(@RequestBody IntegralDeductionRecordRequest request){
        return getResult(x -> xhjService.downloadEasyExcel(x), request);

    }

    //endregion OA 接口

    //region thePoint
    /**
     * 获取兑换配置
     * @return
     */
    @ApiOperation("获取thePoint积分兑换配置")
   @CheckPermission(PermissionList.XHJ_THE_POINT)
    @RequestMapping(value = "/ThePoint/GetExchangeConfig", method = RequestMethod.POST)
    public BizResult<ExchangeConfigDto> getExchangeConfig(@RequestBody BaseMallIDRequest request){
        return xhjService.getExchangeConfig(request);
    }

    /**
     *更新配置
     * @param request
     * @return
     */
    @ApiOperation("更新thePoint积分兑换配置")
    @CheckPermission(PermissionList.XHJ_THE_POINT)
    @RequestMapping(value = "/ThePoint/UpdateExchangeConfig", method = RequestMethod.POST)
    public BizResult<ExchangeConfigDto> updateExchangeConfig(@RequestBody UpdateExchangeConfigRequest request){
        return xhjService.updateExchangeConfig(request);
    }

    /**
     * 分页获取兑换记录
     * @param request
     * @return
     */
    @ApiOperation("分页获取兑换记录")
    @CheckPermission(PermissionList.XHJ_THE_POINT)
    @RequestMapping(value = "/ThePoint/GetExchangeRecordPage", method = RequestMethod.POST)
    public BizResult<Pager<ExchangeRecordDto>> getExchangeRecordPage(@RequestBody ExchangeRecordPageRequest request){
        return xhjService.getExchangeRecordPage(request);
    }

    /**
     * 导出
     *
     * @return
     */
    @ApiOperation("兑换记录导出")
    @CheckPermission(PermissionList.XHJ_THE_POINT)
    @RequestMapping(value = "/ThePoint/ExchangeRecordExport", method = RequestMethod.POST)
    public BizResult exchangeRecordExport(@RequestBody ExchangeRecordPageRequest request) {
        return xhjService.exchangeRecordExport(request);
    }

    /**
     * 获取商场的BI标签
     * @return
     */
    @ApiOperation("获取商场的BI标签")
    @CheckPermission(PermissionList.XHJ_THE_POINT)
    @RequestMapping(value = "/ThePoint/GetMallBITag", method = RequestMethod.POST)
    public BizResult getMallBITag(@RequestBody BaseMallIDRequest request){
        return xhjService.getMallBITag(request);
    }
    //endregion
}
