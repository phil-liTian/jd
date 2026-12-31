package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import org.springframework.web.multipart.MultipartFile;

/**
 * 上传Excel更新商户请求DTO
 * 对应 .NET ShopController.UploadExcelUpdateShop
 *
 * @author mallcoo
 */
@Data
@Schema(description = "上传Excel更新商户请求")
public class UploadExcelUpdateShopRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "用户ID", required = true)
    private Long userID;

    @Schema(description = "Excel文件", required = true)
    private MultipartFile file;
}
