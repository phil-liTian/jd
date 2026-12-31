package com.jd.paas.custom.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.mall.contract.mpapi.GetMallInfoRequest;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.utils.*;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.request.ShopDataListRequest;
import com.jd.paas.custom.mp.contract.request.point.*;
import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import com.jd.paas.custom.mp.contract.response.dto.point.*;
import com.jd.paas.custom.mp.core.client.mall.MallClient;
import com.jd.paas.custom.mp.core.client.mall.dto.*;
import com.jd.paas.custom.mp.core.service.PointService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.poi.ss.usermodel.HorizontalAlignment;
import org.apache.poi.ss.usermodel.VerticalAlignment;
import org.apache.poi.util.IOUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.io.ByteArrayOutputStream;
import java.net.URLEncoder;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Date;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/Point")
@Api(tags = "积分抵现后台接口")
public class PointMPController extends BaseController {

    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private PointService pointService;

    //region 组件配置 MP 接口
    /**
     * 获取组件配置
     * @param request
     * @return
     */
//    @ApiOperation("获取组件配置")
//    @PostMapping(value = "/GetScrollMessageConfig")
//    public BizResult<ScrollMessageConfigDto> getScrollMessageConfig(@RequestBody BaseMallIDRequest request) {
//        return pointService.getScrollMessageConfig(request);
//    }

    /**
     * 更新组件内容
     * @param request
     * @return
     */
//    @ApiOperation("获取组件配置")
//    @PostMapping(value = "/UpdateScrollMessageConfig")
//    public BizResult updateScrollMessageConfig(@RequestBody UpdateScrollMessageConfigRequest request)
//    {
//        return pointService.updateScrollMessageConfig(request);
//    }
    //endregion 组件配置


    //region 新鸿基-积分抵现 MP 接口
    /**
     * 获取配置列表
     * @param request
     * @return
     */
    @ApiOperation("获取积分抵现活动列表")
    @PostMapping(value = "/GetIntegralDeductionRuleList")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<Pager<IntegralDeductionRuleDto>> getIntegralDeductionRuleList(@RequestBody IntegralDeductionRuleRequest request) {
        return getResult(x -> pointService.getIntegralDeductionRuleList(x), request);
    }

    @ApiOperation("获取积分抵现活动详情")
    @PostMapping(value = "/GetIntegralDeductionRuleDetail")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<IntegralDeductionRuleDto> getIntegralDeductionRuleDetail(@RequestBody IdRequest request) {
        return getResult(x -> pointService.getIntegralDeductionRuleDetail(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionRuleStatus")
    @ApiOperation("修改活动状态")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<UpdateIntegralDeductionRuleResponse> updateIntegralDeductionRuleStatus(@RequestBody UpdateStatusRequest request) {
        return getResult(x -> pointService.updateIntegralDeductionRuleStatus(x), request);
    }

    @PostMapping(value = "/UpdateIntegralDeductionRule")
    @ApiOperation("新增，编辑积分抵现规则")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<UpdateIntegralDeductionRuleResponse> updateIntegralDeductionRule(@RequestBody @Valid SaveIntegralDeductionRuleRequest request) {
        return getResult(x -> pointService.updateIntegralDeductionRule(x), request);
    }


    @ApiOperation("获取积分抵现记录列表")
    @PostMapping(value = "/GetIntegralDeductionRecordList")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<Pager<IntegralDeductionRecordDto>> getIntegralDeductionRecordList(@RequestBody IntegralDeductionRecordRequest request) {
        return getResult(x -> pointService.getIntegralDeductionRecordList(x), request);
    }


    @PostMapping(value = "/GetIntegralDeductionRecordLogs")
    @ApiOperation("查询抵扣记录操作日志")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<List<OperateLogDto>> getIntegralDeductionRecordLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> pointService.getIntegralDeductionRecordLogs(x), request);
    }

    /**
     * 管理员发起撤销操作回滚积分
     * @param request
     * @return
     */
    @ApiOperation("管理员发起撤销操作回滚积分")
    @RequestMapping(value = "/RollbackIntegralByAdmin", method = RequestMethod.POST)
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<Boolean> rollbackIntegralByAdmin(@RequestBody RollbackIntegralByAdminRequest request){
        return getResult(x -> pointService.rollbackIntegralByAdmin(x), request);
    }

    @ApiOperation("积分抵现记录导出")
    @CheckPermission(Permission.IntegralDeductionConfig)
    @RequestMapping(value = "/downloadOffRecord", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadOffRecord(
            IntegralDeductionRecordRequest request) throws Exception {

        request.setPageIndex(0);
        var data = pointService.getIntegralDeductionRecordList(request);
        String fileName = "积分抵现记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        return easyExcelExport(data.getData(), IntegralDeductionRecordDto.class, fileName);
    }

    public <T> ResponseEntity<byte[]> easyExcelExport(List<T> list, Class<T> clazz, String excelName)
            throws Exception {

        ByteArrayOutputStream outputStream = new ByteArrayOutputStream();
        ExcelWriter excelWriter = EasyExcel.write(outputStream).build();
        WriteSheet writeSheet = EasyExcel.writerSheet("sheet1").head(clazz).build();
        excelWriter.write(list, writeSheet);
        excelWriter.finish();

        // 创建ResponseEntity<byte[]>对象
        HttpHeaders headers = new HttpHeaders();
        headers.add("Content-Type", "application/x-download");
        headers.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(excelName, "UTF-8"));
        if (outputStream != null) {
            byte[] bytes = outputStream.toByteArray();
            headers.add("Content-Length", String.valueOf(bytes.length));
            return new ResponseEntity<>(bytes, headers, HttpStatus.OK);
        } else {
            String string = "数据为空";
            headers.add("Content-Length", "0");
            return new ResponseEntity<>(string.getBytes(), headers, HttpStatus.OK);
        }
    }


    protected ResponseEntity<byte[]> exportV3(List<CellMeta> data, String excelName) throws Exception {
        HttpHeaders header = new HttpHeaders();
        var steam = ExcelUtil.ExportV3(data);
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = excelName.concat(format.format(new Date()));
        var name = fileSuffix.concat(".xlsx");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xlsx", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (StringUtils.hasText(contentType) ? contentType : "application/x-download"));
        if (steam != null && steam.available() != 0) {
            header.add("Content-Length", String.valueOf(steam.available()));
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            byte[] bs = IOUtils.toByteArray(steam);
            return new ResponseEntity<>(bs, header, HttpStatus.OK);
        } else {
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
    }

    @ApiOperation("查询商场卡级信息")
    @RequestMapping(value = "/GetMemberCardConfig", method = RequestMethod.POST)
    public BizResult<List<MemberCardReceiveModel>> getMemberCardConfig(@RequestBody BaseMallIDRequest request) {
        return pointService.getMemberCardConfig(request);
    }


    @PostMapping("GetShops")
    @ApiOperation(value = "获取商店列表", notes = "获取指定商场的商店列表")
    public ShopResponse getShops(@RequestBody ShopDataListRequest request) {
        // 创建获取商店列表的请求
        GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
        getShopInfoRequest.MallID = request.getMallId();
        getShopInfoRequest.IsIgoredStatus = true;
        getShopInfoRequest.ShelfOff = 2;
        getShopInfoRequest.Keyword = request.getKeyWord();

        // 调用API获取商店数据
        MallResponseModel<List<ShopInfoModel>> shopData = mallServiceClient.GetShopList(getShopInfoRequest);

        if (shopData.getCode() == 1) {
            // 提取商店类型数据
            List<ShopType> shopTypes = shopData.getData().stream()
                    .map(x -> new ShopType(x.CommercialTypeID, x.CommercialTypeName))
                    .distinct()
                    .collect(Collectors.toList());

            // 提取商店数据
            List<Shop> shops = shopData.getData().stream()
                    .map(x -> new Shop(x.ShopID, x.ShopName, x.CommercialTypeID, x.ShopCode))
                    .collect(Collectors.toList());

            // 返回包含商店类型和商店列表的响应
            return new ShopResponse(shopTypes, shops);
        }

        // 如果没有数据，返回null
        return null;
    }

    //endregion  MP 接口



    //region 全局配置
    @ApiOperation("查询积分抵扣全局配置")
    @RequestMapping(value = "/GetDeductionConfig", method = RequestMethod.POST)
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<IntegralDeductionGlobalConfigDto> getDeductionConfig(@RequestBody BaseMallIDRequest request) {
        return pointService.getDeductionConfig(request);
    }

    @PostMapping(value = "/UpdateDeductionConfig")
    @ApiOperation("编辑积分抵现全局配置")
    @CheckPermission(Permission.IntegralDeductionConfig)
    public BizResult<IntegralDeductionGlobalConfigDto> updateDeductionConfig(@RequestBody @Valid SaveDeductionConfigRequest request) {
        return pointService.updateDeductionConfig( request);
    }

    //endregion

}
