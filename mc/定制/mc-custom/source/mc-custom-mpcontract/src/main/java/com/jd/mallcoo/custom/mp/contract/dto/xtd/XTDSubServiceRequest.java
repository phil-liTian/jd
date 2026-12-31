package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新建/编辑子服务请求
 * id=0 时为新建，id>0 时为编辑
 */
public class XTDSubServiceRequest extends BaseMallIDRequest {

    @ApiModelProperty("子服务ID（编辑时传入，新建时传0）")
    private long id;

    @ApiModelProperty(value = "子服务名称，限10字", required = true)
    private String serviceName;

    @ApiModelProperty("列表小图")
    private String thumbnailImage;

    @ApiModelProperty("服务说明，限20字")
    private String description;

    @ApiModelProperty("富文本详情内容")
    private String content;

    @ApiModelProperty(value = "绑定主服务的ID", required = true)
    private long parentId;

    @ApiModelProperty("排序权重（数值越小越靠前；新建时可选，不传则追加到末尾）")
    private Long sortOrder;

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

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }

    public Long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(Long sortOrder) {
        this.sortOrder = sortOrder;
    }
}