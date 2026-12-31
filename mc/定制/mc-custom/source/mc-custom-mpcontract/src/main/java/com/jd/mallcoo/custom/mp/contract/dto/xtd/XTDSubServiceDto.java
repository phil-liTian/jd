package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地子服务响应 DTO（后台管理）
 */
public class XTDSubServiceDto {

    @ApiModelProperty("子服务ID")
    private long id;

    @ApiModelProperty("子服务名称")
    private String serviceName;

    @ApiModelProperty("绑定的主服务ID")
    private long parentId;

    @ApiModelProperty("绑定的主服务名称")
    private String parentName;

    @ApiModelProperty("列表小图")
    private String thumbnailImage;

    @ApiModelProperty("服务说明")
    private String description;

    @ApiModelProperty("富文本详情内容")
    private String content;

    @ApiModelProperty("状态：1=启用，2=禁用")
    private int bizStatus;

    @ApiModelProperty("排序权重")
    private long sortOrder;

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

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }

    public String getParentName() {
        return parentName;
    }

    public void setParentName(String parentName) {
        this.parentName = parentName;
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

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }
}