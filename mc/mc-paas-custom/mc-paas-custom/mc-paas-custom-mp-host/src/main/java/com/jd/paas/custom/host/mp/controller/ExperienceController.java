package com.jd.paas.custom.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.request.experience.*;
import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperienceActivityDto;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperienceRedemptionDto;
import com.jd.paas.custom.mp.core.client.user.dto.MemberCardConfigModel;
import com.jd.paas.custom.mp.core.client.user.dto.UserBaseResponse;
import com.jd.paas.custom.mp.core.dto.ExperienceCardExchangeListDto;
import com.jd.paas.custom.mp.core.export.ExperienceCardExchangeDto;
import com.jd.paas.custom.mp.contract.response.dto.experience.ExperiencePasswordDto;
import com.jd.paas.custom.mp.core.client.lite.LiteAppApi;
import com.jd.paas.custom.mp.core.client.lite.dto.AcquireWxMiniAppListRequest;
import com.jd.paas.custom.mp.core.client.lite.dto.AcquireWxMiniAppListResponse;
import com.jd.paas.custom.mp.core.client.lite.dto.GetPathWxaCodeRequest;
import com.jd.paas.custom.mp.core.client.lite.dto.ResultV1;
import com.jd.paas.custom.mp.core.service.ExperienceService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.io.ByteArrayOutputStream;
import java.net.URLEncoder;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@Slf4j
@RestController
@RequestMapping("/experience")
@Api(tags = "体验卡活动后台接口")
public class ExperienceController extends BaseController {

    @Autowired
    private ExperienceService experienceService;

    @Autowired
    private LiteAppApi liteAppApi;


    @ApiOperation("体验活动列表")
    @PostMapping(value = "/getExperienceActivityList")
    @CheckPermission(Permission.EXPERIENCE_CARD_LIST_VIEW)
    public BizResult<Pager<ExperienceActivityDto>> getExperienceActivityList(@RequestBody ExperienceActivityListRequest request) {
        return BizResultUtil.success(experienceService.getExperienceActivityList(request));
    }

    @ApiOperation("体验活动详情")
    @PostMapping(value = "/getExperienceActivityDetail")
    @CheckPermission(Permission.EXPERIENCE_CARD_LIST_VIEW)
    public BizResult<ExperienceActivityDto> getExperienceActivityDetail(@RequestBody IdRequest request) {
        return getResult(x -> experienceService.getExperienceActivityDetail(x), request);
    }

    @PostMapping(value = "/updateExperienceActivityStatus")
    @ApiOperation("修改体验活动状态")
    @CheckPermission(Permission.EXPERIENCE_CARD_ACTIVITY_CONFIG)
    public BizResult<String> updateExperienceActivityStatus(@RequestBody @Valid ExperienceActivityOperationRequest request) {
        return getResult(x -> experienceService.updateExperienceActivityStatus(x), request);
    }

    @PostMapping(value = "/saveExperienceActivity")
    @ApiOperation("新增，编辑体验活动")
    @CheckPermission(Permission.EXPERIENCE_CARD_ACTIVITY_CONFIG)
    public BizResult<Long> saveExperienceActivity(@RequestBody @Valid SaveExperienceActivityRequest request) {
        return experienceService.saveExperienceActivity(request);
    }

    @ApiOperation("体验口令列表")
    @PostMapping(value = "/getExperiencePasswordList")
    @CheckPermission(Permission.EXPERIENCE_CARD_LIST_VIEW)
    public BizResult<Pager<ExperiencePasswordDto>> getExperiencePasswordList(@RequestBody ExperiencePasswordListRequest request) {
        return experienceService.getExperiencePasswordList(request);
    }

    @ApiOperation("保存体验口令")
    @PostMapping("/saveExperiencePassword")
    @CheckPermission(Permission.EXPERIENCE_CARD_ACTIVITY_CONFIG)
    public BizResult<Boolean> saveExperiencePassword(@RequestBody @Valid SaveExperiencePasswordRequest request) {
        return experienceService.saveExperiencePassword(request);
    }

    @ApiOperation("体验口令操作")
    @PostMapping(value = "/operateExperiencePassword")
    @CheckPermission(Permission.EXPERIENCE_CARD_ACTIVITY_CONFIG)
    public BizResult<String> operateExperiencePassword(@RequestBody @Valid ExperiencePasswordOperationRequest request) {
        return experienceService.operateExperiencePassword(request.getId(), request.getPublishStatus());
    }

    @ApiOperation("下载小程序码")
    @PostMapping("getPathWxaCode")
    public Object getPathWxaCode(@RequestBody GetPathWxaCodeRequest request){
        return  liteAppApi.GetPathWxaCode(request);
    }

    @ApiOperation("查询商场绑定的小程序")
    @PostMapping("acquireWxMiniAppList")
    public Object acquireWxMiniAppList(@RequestBody AcquireWxMiniAppListRequest request){
        var result = liteAppApi.AcquireWxMiniAppList(request);
        
        // 如果返回成功且有数据，默认取第一条返回
        if (result.Code == 1 && result.Data != null && !result.Data.isEmpty()) {
            // 创建新的返回结果，只包含第一条数据
            var singleResult = new ResultV1<AcquireWxMiniAppListResponse>();
            singleResult.Code = result.Code;
            singleResult.Message = result.Message;
            singleResult.Data = result.Data.get(0); // 取第一条数据
            return singleResult;
        }
        
        return result;
    }

    @ApiOperation("导出有效口令")
    @CheckPermission(Permission.EXPERIENCE_CARD_PASSWORD_EXPORT)
    @GetMapping("/downloadExperiencePassword")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadExperiencePassword(
            ExperienceCardDownloadRequest request) throws Exception {

        var data = experienceService.getExperiencePasswordListByActivity(request);
        String fileName = "有效口令列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        return easyExcelExport(data.getData(), ExperiencePasswordDto.class, fileName);
    }

    @ApiOperation("兑换记录列表")
    @PostMapping(value = "/getExchangeRecordList")
    @CheckPermission(Permission.EXPERIENCE_CARD_EXCHANGE_VIEW)
    public BizResult<Pager<ExperienceCardExchangeListDto>> getExchangeRecordList(@RequestBody ExperienceCardExchangeRequest request) {
        return BizResultUtil.success(experienceService.getExchangeRecordPageList(request));
    }

    @ApiOperation("兑换记录导出")
    @CheckPermission(Permission.EXPERIENCE_CARD_EXCHANGE_EXPORT)
    @GetMapping("/downloadExchangeRecord")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadExchangeRecord(
            ExperienceCardExchangeRequest request) throws Exception {

        request.setPageIndex(0);
        var data = experienceService.getExchangeRecordList(request);
        String fileName = "体验卡兑换记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        return easyExcelExport(data.getData(), ExperienceCardExchangeDto.class, fileName);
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

    @ApiOperation("获取商场卡级")
    @PostMapping(value = "/getMemberCardConfig")
    @CheckPermission(Permission.EXPERIENCE_CARD_LIST_VIEW)
    public BizResult<List<MemberCardConfigModel>> getMemberCardConfig(@RequestBody BaseMallIDRequest request) {
        return BizResultUtil.success(experienceService.getMemberCardConfig(request));
    }

    @ApiOperation("导出兑换码")
    @CheckPermission(Permission.EXPERIENCE_Redemption_EXPORT)
    @GetMapping("/downloadExperienceRedemption")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadExperienceRedemption(
            ExperienceCardDownloadRequest request) throws Exception {

        var data = experienceService.getExperienceRedemptionListByActivity(request);
        String fileName = "兑换码列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        return easyExcelExport(data, ExperienceRedemptionDto.class, fileName);
    }

    @ApiOperation("生成兑换码")
    @PostMapping("/generateRedemptionCodes")
    @CheckPermission(Permission.EXPERIENCE_Redemption_EXPORT)
    public BizResult<String> generateRedemptionCodes(@RequestBody GenerateRedemptionCodesRequest request) {
        experienceService.generateRedemptionCodes(request.getCount());
        return BizResultUtil.success("生成成功");
    }
}
