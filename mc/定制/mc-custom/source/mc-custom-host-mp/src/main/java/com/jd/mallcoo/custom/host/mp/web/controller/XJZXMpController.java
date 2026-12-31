package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.enums.xjzx.XJZXUpgradeStatusEnum;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xjzx.XJZXQRUpgradeConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xjzx.XJZXQRUpgradeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xjzx.*;
import com.jd.mallcoo.custom.mpcore.service.custom.XJZXService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.net.URLEncoder;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Date;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 新嘉中心扫码升级会员等级后台管理接口
 */
@RestController
@RequestMapping("/XJZX")
@Api(tags = "新嘉中心相关定制后台接口")
public class XJZXMpController extends BaseController {

    @Autowired
    private XJZXService xjzxService;

    //region 活动配置管理

    @ApiOperation("分页查询扫码升级活动列表")
    @PostMapping("/GetQRUpgradeConfigList")
//    @CheckPermission(PermissionList.XJZX_QRUpgradeConfig)
    public BizResult<Pager<XJZXQRUpgradeConfigDto>> getQRUpgradeConfigList(@RequestBody XJZXQRUpgradeConfigListRequest request) {
        return getResult(x -> xjzxService.getQRUpgradeConfigList(x), request);
    }

    @ApiOperation("获取扫码升级活动配置详情")
    @PostMapping("/GetQRUpgradeConfig")
//    @CheckPermission(PermissionList.XJZX_QRUpgradeConfig)
    public BizResult<XJZXQRUpgradeConfigDto> getQRUpgradeConfig(@RequestBody IdRequest request) {
        return getResult(x -> xjzxService.getQRUpgradeConfig(x), request);
    }

    @ApiOperation("新增/编辑扫码升级活动配置")
    @PostMapping("/SaveQRUpgradeConfig")
//    @CheckPermission(PermissionList.XJZX_QRUpgradeConfig_Edit)
    public BizResult<Boolean> saveQRUpgradeConfig(@RequestBody XJZXSaveQRUpgradeConfigRequest request) {
        return getResult(x -> xjzxService.saveQRUpgradeConfig(x), request);
    }

    @ApiOperation("更新扫码升级活动状态")
    @PostMapping("/UpdateQRUpgradeConfigStatus")
//    @CheckPermission(PermissionList.XJZX_QRUpgradeConfig_Edit)
    public BizResult<Boolean> updateQRUpgradeConfigStatus(@RequestBody UpdateStatusRequest request) {
        return getResult(x -> xjzxService.updateQRUpgradeConfigStatus(x), request);
    }

    //endregion

    //region 二维码生成导出

    @ApiOperation("批量生成二维码并导出ZIP压缩包")
    @PostMapping("/GenerateQRCodes")
    @IgnoreResponseBodyAdvice
//    @CheckPermission(PermissionList.XJZX_QRUpgradeConfig_Edit)
    public ResponseEntity<byte[]> generateQRCodes(@RequestBody XJZXExportQRCodesRequest request) throws Exception {
        byte[] zipBytes = xjzxService.generateQRCodes(request);

        HttpHeaders headers = new HttpHeaders();
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        String fileName = "XJZX_QRCodes_" + format.format(new Date()) + ".zip";
        headers.add("Content-Type", "application/zip");
        headers.add("Content-Length", String.valueOf(zipBytes.length));
        headers.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(fileName, "UTF-8"));
        return new ResponseEntity<>(zipBytes, headers, HttpStatus.OK);
    }

    //endregion

    //region 参与记录管理

    @ApiOperation("分页查询扫码升级参与记录")
    @PostMapping("/GetQRUpgradeRecordList")
//    @CheckPermission(PermissionList.XJZX_QRUpgradeRecord)
    public BizResult<Pager<XJZXQRUpgradeRecordDto>> getQRUpgradeRecordList(@RequestBody XJZXQRUpgradeRecordListRequest request) {
        return getResult(x -> xjzxService.getQRUpgradeRecordList(x), request);
    }

    @ApiOperation("查询升级状态枚举字典（供前端下拉/筛选使用）")
    @PostMapping("/GetUpgradeStatusEnums")
//    @CheckPermission(PermissionList.XJZX_QRUpgradeRecord)
    public BizResult<List<Map<String, Object>>> getUpgradeStatusEnums() {
        List<Map<String, Object>> result = new ArrayList<>();
        for (XJZXUpgradeStatusEnum e : XJZXUpgradeStatusEnum.values()) {
            Map<String, Object> item = new HashMap<>(2);
            item.put("Code", e.getCode());
            item.put("Desc", e.getDesc());
            result.add(item);
        }
        return BizResultUtil.success(result);
    }

    @ApiOperation("导出扫码升级参与记录")
    @PostMapping("/ExportQRUpgradeRecordList")
    @IgnoreResponseBodyAdvice
//    @CheckPermission(PermissionList.XJZX_QRUpgradeRecord_Export)
    public ResponseEntity<byte[]> exportQRUpgradeRecordList(@RequestBody XJZXQRUpgradeRecordListRequest request) throws Exception {
        // Service 内部会取消分页；时间字段在 DTO setter 内已格式化为镜像 String 字段供 Excel 写入
        var data = xjzxService.getQRUpgradeRecordExportList(request);
        String fileName = "新嘉中心扫码升级参与记录-"
                + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS"))
                + ".xlsx";
        return easyExcelExport(data, XJZXQRUpgradeRecordDto.class, fileName);
    }

    //endregion
}