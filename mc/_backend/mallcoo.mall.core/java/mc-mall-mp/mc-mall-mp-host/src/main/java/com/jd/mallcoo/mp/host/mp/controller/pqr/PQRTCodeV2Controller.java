package com.jd.mallcoo.mp.host.mp.controller.pqr;

import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.DataChangeV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.ContinueGenerateV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.DeliveryPointExportV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.DownLoadListViewV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.GeneratePDFV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.GeneratePQRCodeV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.GetInterfaceDataV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.PDFListViewV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.PostSetTempV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.TicketListViewV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.TicketModifyPostV2Request;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.ContinueGenerateV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DataChangeV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DeliveryPointExportV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DownLoadViewV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.ExcelImportV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.GeneratePDFV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.GeneratePQRCodeV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.GetInterfaceDataV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.ModifyTempContentV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.PDFListV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.PostSetTempV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.SetTempContentV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.TicketListV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.WxMiniAppModelV2;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.TicketModifyPostV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.TicketModifyV2Response;
import com.jd.mallcoo.mp.host.mp.service.PQRTCodeService;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.DeliveryPointDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.GeneratePDFDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeDTOV2;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.multimedia.upload.client.DownLoadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RequestPart;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.util.List;
import java.util.Map;

/**
 * 小票二维码 V2 控制器（三层架构 Controller 层）
 *
 * <p>与 V1 的区别
 * <ul>
 *   <li>入参/出参统一使用小驼峰命名</li>
 *   <li>基于 ID 的查询使用 GET 接口</li>
 *   <li>分页查询全部采用 POST + JSON 请求体</li>
 *   <li>业务逻辑下沉到 {@link PQRTCodeService}，控制器仅做参数转发和响应包装</li>
 * </ul>
 *
 * <p>对应 .NET: Mc.Mall.MP.WebSite.Areas.PQR.Controllers.PQRTCodeController
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@RestController
@RequestMapping("PQRTCodeV2/")
@Tag(name = "小票二维码管理V2", description = "小票二维码的增删改查、投放点管理、二维码生成下载等接口（V2小驼峰版）")
public class PQRTCodeV2Controller {

    private static final Logger logger = LoggerFactory.getLogger(PQRTCodeV2Controller.class);

    @Autowired
    private PQRTCodeService pqrtCodeService;

    @Autowired
    private DownLoadUtil downLoadUtil;

    // ==================== 1. 小票列表页面（GET） ====================

    @GetMapping("list")
    @Operation(summary = "小票二维码列表页", description = "显示小票二维码管理首页")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<TicketListV2Response> list(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId) {
        return ApiResponse.success(pqrtCodeService.list(mallId));
    }

    // ==================== 2. 小票列表视图（分页 POST+JSON） ====================

    @PostMapping("listView")
    @Operation(summary = "小票二维码列表视图", description = "分页获取小票二维码列表")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<Pager<SmallTicketQrCodeDTOV2>> listView(@RequestBody TicketListViewV2Request request) {
        return ApiResponse.success(pqrtCodeService.listView(request));
    }

    // ==================== 3. 导出投放点信息（POST+JSON） ====================

    @PostMapping("deliveryPointExport")
    @Operation(summary = "导出投放点信息", description = "异步导出指定小票的投放点信息到Excel")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<DeliveryPointExportV2Response> deliveryPointExport(
            @RequestBody DeliveryPointExportV2Request request) {
        return ApiResponse.success(pqrtCodeService.deliveryPointExport(request));
    }

    // ==================== 4. 获取商场小程序列表（GET） ====================

    @GetMapping("getWeAppList")
    @Operation(summary = "获取商场小程序列表", description = "获取商场的小程序列表，用于跳转小程序配置")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<List<WxMiniAppModelV2>> getWeAppList(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId) {
        return ApiResponse.success(pqrtCodeService.getWeAppList(mallId));
    }

    // ==================== 5. 获取接口数据（分页 POST+JSON） ====================

    @PostMapping("getInterfaceData")
    @Operation(summary = "获取接口数据", description = "根据类型获取关联的接口数据（如抽奖活动列表）")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<GetInterfaceDataV2Response> getInterfaceData(
            @RequestBody GetInterfaceDataV2Request request) {
        return ApiResponse.success(pqrtCodeService.getInterfaceData(request));
    }

    // ==================== 6. 保存小票数据（POST+JSON） ====================

    @PostMapping("dataChange")
    @Operation(summary = "保存小票数据", description = "新增小票二维码及投放点数据，券类型自动投放券库存")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<DataChangeV2Response> dataChange(@RequestBody DataChangeV2Request request) {
        return ApiResponse.success(pqrtCodeService.dataChange(request));
    }

    // ==================== 7. 保存小票数据V2（POST+JSON，复用） ====================

    @PostMapping("dataChangeV2")
    @Operation(summary = "保存小票数据V2", description = "新增小票二维码及投放点数据（V2入口，逻辑同dataChange）")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<DataChangeV2Response> dataChangeV2(@RequestBody DataChangeV2Request request) {
        return ApiResponse.success(pqrtCodeService.dataChange(request));
    }

    // ==================== 8. 导入投放点数据（POST multipart） ====================

    @PostMapping("excelImport")
    @Operation(summary = "导入投放点数据", description = "通过Excel文件批量导入投放点数据")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<ExcelImportV2Response> excelImport(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId,
            @Parameter(description = "投放类型（1-商家，其他-自定义）") @RequestParam("dpType") Integer dpType,
            @Parameter(description = "Excel文件") @RequestPart("file") MultipartFile file) {
        return ApiResponse.success(pqrtCodeService.excelImport(mallId, dpType, file));
    }

    // ==================== 9. 小票修改页面（GET） ====================

    @GetMapping("ticketModify")
    @Operation(summary = "小票修改页面", description = "获取小票修改页面数据，包括投放点、券信息等")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<TicketModifyV2Response> ticketModify(
            @Parameter(description = "小票ID") @RequestParam("id") Long id) {
        return ApiResponse.success(pqrtCodeService.ticketModify(id));
    }

    // ==================== 10. 修改小票数据（POST+JSON） ====================

    @PostMapping("ticketModifyPost")
    @Operation(summary = "修改小票数据", description = "保存小票修改数据")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<TicketModifyPostV2Response> ticketModifyPost(
            @RequestBody TicketModifyPostV2Request request) {
        return ApiResponse.success(pqrtCodeService.ticketModifyPost(request));
    }

    // ==================== 11. 设置模板页面（GET） ====================

    @GetMapping("setTempContent")
    @Operation(summary = "设置模板页面", description = "显示小票模板设置页面")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<SetTempContentV2Response> setTempContent(
            @Parameter(description = "小票ID") @RequestParam("id") Long id,
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId) {
        return ApiResponse.success(pqrtCodeService.setTempContent(id, mallId));
    }

    // ==================== 12. 重设模板页面（GET） ====================

    @GetMapping("modifyTempContent")
    @Operation(summary = "重设模板页面", description = "显示重新设置小票模板页面，加载已有模板内容")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<ModifyTempContentV2Response> modifyTempContent(
            @Parameter(description = "小票ID") @RequestParam("id") Long id) {
        return ApiResponse.success(pqrtCodeService.modifyTempContent(id));
    }

    // ==================== 13. 保存模板设置（POST+JSON） ====================

    @PostMapping("postSetTemp")
    @Operation(summary = "保存模板设置", description = "保存小票模板内容设置")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<PostSetTempV2Response> postSetTemp(@RequestBody PostSetTempV2Request request) {
        return ApiResponse.success(pqrtCodeService.postSetTemp(request));
    }

    // ==================== 14. 下载二维码页面（GET） ====================

    @GetMapping("downLoadView")
    @Operation(summary = "下载二维码页面", description = "显示下载二维码页面，检查模板是否已设置")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<DownLoadViewV2Response> downLoadView(
            @Parameter(description = "小票ID") @RequestParam("ticketId") Long ticketId) {
        return ApiResponse.success(pqrtCodeService.downLoadView(ticketId));
    }

    // ==================== 15. 下载列表视图（分页 POST+JSON） ====================

    @PostMapping("deliveryPoints/page")
    @Operation(summary = "下载列表视图", description = "分页查询小票的投放点列表，显示生成和下载状态")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<Pager<DeliveryPointDTOV2>> downLoadListView(
            @RequestBody DownLoadListViewV2Request request) {
        return ApiResponse.success(pqrtCodeService.downLoadListView(request));
    }

    // ==================== 16. 生成二维码（POST+JSON） ====================

    @PostMapping("generatePQRCode")
    @Operation(summary = "生成二维码", description = "为指定投放点生成二维码任务")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<GeneratePQRCodeV2Response> generatePQRCode(
            @RequestBody GeneratePQRCodeV2Request request) {
        return ApiResponse.success(pqrtCodeService.generatePQRCode(request));
    }

    // ==================== 17. 继续生成二维码（POST+JSON） ====================

    @PostMapping("continueGenerate")
    @Operation(summary = "继续生成二维码", description = "继续执行已中断的二维码生成任务")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<ContinueGenerateV2Response> continueGenerate(
            @RequestBody ContinueGenerateV2Request request) {
        return ApiResponse.success(pqrtCodeService.continueGenerate(request));
    }

    // ==================== 18. 生成PDF任务（POST+JSON） ====================

    @PostMapping("generatePDF")
    @Operation(summary = "生成PDF任务", description = "创建生成PDF文件的任务")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<GeneratePDFV2Response> generatePDF(@RequestBody GeneratePDFV2Request request) {
        return ApiResponse.success(pqrtCodeService.generatePDF(request));
    }

    // ==================== 19. PDF下载列表页面（GET） ====================

    @GetMapping("pdfList")
    @Operation(summary = "PDF下载列表页面", description = "显示PDF文件下载列表页面")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<PDFListV2Response> pdfList(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallId) {
        return ApiResponse.success(pqrtCodeService.pdfList(mallId));
    }

    // ==================== 20. PDF下载列表视图（分页 POST+JSON） ====================

    @PostMapping("pdfListView")
    @Operation(summary = "PDF下载列表视图", description = "分页查询PDF生成任务列表")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<Pager<GeneratePDFDTOV2>> pdfListView(@RequestBody PDFListViewV2Request request) {
        return ApiResponse.success(pqrtCodeService.pdfListView(request));
    }

    /**
     * 按PDF任务ID下载生成的小票压缩包。
     */
    @GetMapping("downloadPDF")
    @Operation(summary = "下载小票PDF压缩包")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public void downloadPDF(@RequestParam("id") Long id, HttpServletResponse response) throws Exception {
        String downloadUrl = pqrtCodeService.getPDFDownloadUrl(id);
        try {
            downLoadUtil.download(downloadUrl, AuthTypeEnum.SECRET, null);
        } catch (Exception ex) {
            logger.error("download error", ex);
            throw new BizException(0, "文件下载失败");
        }
    }

    // ==================== 导出状态枚举列表（GET） ====================

    @GetMapping("exportExcelStatusList")
    @Operation(summary = "导出状态枚举", description = "获取PDF导出的可选状态")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<List<Map<String, Object>>> exportExcelStatusList() {
        return ApiResponse.success(pqrtCodeService.getExportExcelStatusList());
    }

    // ==================== 21. 获取投放点类型枚举列表（GET） ====================

    @GetMapping("getPQRTPutInTypeList")
    @Operation(summary = "获取投放点类型枚举列表", description = "返回所有投放点类型枚举")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<List<Map<String, Object>>> getPQRTPutInTypeList() {
        return ApiResponse.success(pqrtCodeService.getPQRTPutInTypeList());
    }

    // ==================== 22. 获取跳转类型枚举列表（GET） ====================

    @GetMapping("getJumpTypeList")
    @Operation(summary = "获取跳转类型枚举列表", description = "返回所有跳转类型枚举")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<List<Map<String, Object>>> getJumpTypeList() {
        return ApiResponse.success(pqrtCodeService.getJumpTypeList());
    }
}
