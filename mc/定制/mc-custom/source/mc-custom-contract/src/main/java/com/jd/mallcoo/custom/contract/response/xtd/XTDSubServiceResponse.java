package com.jd.mallcoo.custom.contract.response.xtd;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * C端子服务响应
 */
@ApiModel("新天地子服务响应")
public class XTDSubServiceResponse {

    @ApiModelProperty("子服务ID")
    private long id;

    @ApiModelProperty("子服务名称")
    private String serviceName;

    @ApiModelProperty("列表小图（服务列表及详情卡片上方）")
    private String thumbnailImage;

    @ApiModelProperty("服务说明（显示在服务详情卡片上方）")
    private String description;

    @ApiModelProperty("富文本详情内容")
    private String content;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public String getThumbnailImage() {
        return thumbnailImage;
    }

    public void setThumbnailImage(String thumbnailImage) {
        this.thumbnailImage = thumbnailImage;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}