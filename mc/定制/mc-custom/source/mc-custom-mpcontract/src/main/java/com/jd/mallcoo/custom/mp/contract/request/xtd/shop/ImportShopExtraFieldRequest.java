package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 批量导入商户额外字段(ShopExtraField)请求
 * <p>
 * 前端将 Excel 上传得到 FileUrl 后，通过此接口触发批量导入。
 * Excel 列结构：商户ID、开业时间(yyyy-MM-dd HH:mm:ss)、是否含包厢预定(是/否，仅餐饮商户)。
 * 后端下载 Excel、按行解析并更新对应 ShopExtraField 的相关字段。
 */
public class ImportShopExtraFieldRequest extends BaseMallIDRequest {

    /**
     * 文件名称
     */
    @JsonProperty("FileName")
    @ApiModelProperty(value = "文件名称")
    private String fileName;

    /**
     * 文件路径（Excel 在 OSS 中的完整下载地址）
     */
    @JsonProperty("FileUrl")
    @ApiModelProperty(value = "文件路径（Excel下载地址）")
    private String fileUrl;

    public String getFileName() {
        return fileName;
    }

    public void setFileName(String fileName) {
        this.fileName = fileName;
    }

    public String getFileUrl() {
        return fileUrl;
    }

    public void setFileUrl(String fileUrl) {
        this.fileUrl = fileUrl;
    }
}