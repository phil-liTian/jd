package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetPerQrCodeForMallRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.QrCodeModel;
import com.jd.mallcoo.mp.common.client.paycenter.dto.request.RefundRequest;
import com.jd.mallcoo.mp.common.client.paycenter.dto.response.RefundResponse;
import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.account.GetWeixinModel;
import com.jd.mallcoo.mp.mp.contract.response.account.ImportExcelResponse;
import com.jd.mallcoo.mp.mp.contract.response.account.OprationTabJumpResponse;
import com.jd.mallcoo.mp.mp.contract.response.account.UploadExcelResponse;
import com.jd.mallcoo.mp.mp.core.service.PayCenterService;
import com.jd.mallcoo.mp.pojo.entity.excel.ExcelModeItem;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Random;

@RestController
@RequestMapping("Account/")
@Tag(name = "账户管理")
public class AccountController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(AccountController.class);

    @Autowired
    private PayCenterService payCenterService;

    @Autowired
    private OPServiceClient opServiceClient;

    @Value("${temp.file.path:/temp}")
    private String tempFilePath;

    @GetMapping("OprationTabJump")
    @Operation(summary = "操作标签跳转")
    public ApiResponse<OprationTabJumpResponse> oprationTabJump() {
        OprationTabJumpResponse response = new OprationTabJumpResponse();
        response.setViewName("OprationTabJump");
        return ApiResponse.success(response);
    }

    @GetMapping("UploadExcel")
    @Operation(summary = "上传Excel")
    @CheckPermission(Permission.PROMOTION_REFUND_AMOUNT)
    public ApiResponse<UploadExcelResponse> uploadExcel() {
        UploadExcelResponse response = new UploadExcelResponse();
        response.setViewName("UploadExcel");
        return ApiResponse.success(response);
    }

    @PostMapping("ImportExcel")
    @Operation(summary = "导入Excel")
    @CheckPermission(Permission.PROMOTION_REFUND_AMOUNT)
    public ApiResponse<ImportExcelResponse> importExcel(@RequestParam("file") MultipartFile file) {
        ImportExcelResponse result = new ImportExcelResponse();
        String filePath = null;

        try {
            if (file == null || file.isEmpty()) {
                result.setSuccess(false);
                result.setErr("未找到要导出的文件");
                return ApiResponse.success(result);
            }

            String fileName = file.getOriginalFilename();
            String timestamp = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd-HH-mm"));
            String random = String.format("%02d", new Random().nextInt(99));
            String saveFileName = timestamp + "-" + random + "-" + fileName;
            filePath = tempFilePath + "/" + saveFileName;

            File destFile = new File(filePath);
            if (!destFile.getParentFile().exists()) {
                destFile.getParentFile().mkdirs();
            }
            file.transferTo(destFile);

            List<ExcelModeItem> list = new ArrayList<>();
            StringBuilder readErrMsg = new StringBuilder();
            boolean[] readSuccess = {true};

            EasyExcel.read(destFile, ExcelModeItem.class, new AnalysisEventListener<ExcelModeItem>() {
                private int rowIndex = 0;

                @Override
                public void invoke(ExcelModeItem data, AnalysisContext context) {
                    rowIndex++;
                    if (data.getPayCenterOrderID() == null || data.getPayCenterOrderID().trim().isEmpty()) {
                        readErrMsg.append("第").append(rowIndex).append("行的支付中心订单号没填写");
                        readSuccess[0] = false;
                        return;
                    }
                    if (data.getOrderNo() == null || data.getOrderNo().trim().isEmpty()) {
                        readErrMsg.append("第").append(rowIndex).append("行的业务订单号没填写");
                        readSuccess[0] = false;
                        return;
                    }
                    if (data.getAmount() == null) {
                        readErrMsg.append("第").append(rowIndex).append("行的支付金额没填写");
                        readSuccess[0] = false;
                        return;
                    }
                    if (readSuccess[0]) {
                        list.add(data);
                    }
                }

                @Override
                public void onException(Exception exception, AnalysisContext context) {
                    readErrMsg.append("表格数据格式有误: ").append(exception.getMessage());
                    readSuccess[0] = false;
                }

                @Override
                public void doAfterAllAnalysed(AnalysisContext context) {
                }
            }).sheet().doRead();

            if (!readSuccess[0]) {
                deleteFile(filePath);
                result.setSuccess(false);
                result.setErr(readErrMsg.length() > 0 ? readErrMsg.toString() : "表格数据格式有误，无法读取到相关的数据");
                return ApiResponse.success(result);
            }

            if (list.isEmpty()) {
                deleteFile(filePath);
                result.setSuccess(false);
                result.setErr("Excel中没有有效数据");
                return ApiResponse.success(result);
            }

            StringBuilder mess = new StringBuilder();
            int index = 0;
            for (ExcelModeItem item : list) {
                index++;
                String refundMess = executeRefund(item);
                if (refundMess != null && !refundMess.isEmpty()) {
                    mess.append(item.getPayCenterOrderID()).append("-").append(refundMess).append("；");
                }
                if (index % 100 == 0) {
                    Thread.sleep(100);
                }
            }

            deleteFile(filePath);
            result.setSuccess(true);
            result.setErr(mess.toString());
            result.setFileName(fileName);
            result.setRecordCount(list.size());
            return ApiResponse.success(result);

        } catch (Exception ex) {
            logger.error("导入Excel失败", ex);
            if (filePath != null) {
                deleteFile(filePath);
            }
            result.setSuccess(false);
            result.setErr(ex.getMessage());
            return ApiResponse.success(result);
        }
    }

    private String executeRefund(ExcelModeItem item) {
        String mess = "";

        try {
            RefundRequest refundParam = new RefundRequest();
            refundParam.setRefundNo(item.getOrderNo());
            refundParam.setOrderNo(item.getPayCenterOrderID());
            refundParam.setAmount(item.getAmount());
            refundParam.setOperatorUserId(11L);
            refundParam.setOperatorName("后台导入申请退款");
            refundParam.setRefundDes("后台导入申请退款");

            RefundResponse refundResult = payCenterService.refund(refundParam);

            if (refundResult != null && refundResult.getCode() != null && refundResult.getCode() != 1) {
                mess = refundResult.getMessage();
            }
        } catch (Exception ex) {
            logger.error("执行退款失败", ex);
        }

        return mess;
    }

    private void deleteFile(String filePath) {
        try {
            File file = new File(filePath);
            if (file.exists()) {
                file.delete();
            }
        } catch (Exception ex) {
            logger.error("删除文件失败: " + filePath, ex);
        }
    }

}
