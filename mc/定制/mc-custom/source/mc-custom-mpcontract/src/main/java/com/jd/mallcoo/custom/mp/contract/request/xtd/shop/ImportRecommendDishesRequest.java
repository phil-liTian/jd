package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 批量导入商户推荐菜请求
 * <p>
 * 前端将 zip 包上传得到 FileUrl 后，通过此接口触发批量导入。
 * zip 包结构：解压之后为多个文件夹，每个文件夹以 ShopID 命名，
 * 文件夹内部为该商户的多张推荐菜图片，图片文件名即菜名（去扩展名）。
 * 后端将解压 zip、把每张图片上传至 OSS，并将 (菜名, 图片地址) 组装成
 * RecommendDish 列表写入对应 ShopExtraField 的 RecommendDishes 字段。
 */
public class ImportRecommendDishesRequest extends BaseMallIDRequest {

    /**
     * 文件名称
     */
    @JsonProperty("FileName")
    @ApiModelProperty(value = "文件名称")
    private String fileName;

    /**
     * 文件路径（zip 包在 OSS 中的完整下载地址）
     */
    @JsonProperty("FileUrl")
    @ApiModelProperty(value = "文件路径（zip包下载地址）")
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