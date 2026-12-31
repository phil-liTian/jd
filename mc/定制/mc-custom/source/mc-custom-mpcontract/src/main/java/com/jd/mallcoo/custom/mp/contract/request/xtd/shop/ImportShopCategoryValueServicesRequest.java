package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 批量导入一级业态增值服务请求
 * Excel 列：一级业态ID、增值服务（多个用英文逗号隔开）、备注（结果回填）
 */
public class ImportShopCategoryValueServicesRequest extends BaseMallIDRequest {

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