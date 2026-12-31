package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 新天地主服务响应 DTO（后台管理）
 */
public class XTDServiceDto {

    @ApiModelProperty("服务ID")
    private long id;

    @ApiModelProperty("服务名称")
    private String serviceName;

    @ApiModelProperty("首页展示图")
    private String image;

    @ApiModelProperty("状态：1=启用，2=禁用")
    private int bizStatus;

    @ApiModelProperty("排序权重")
    private long sortOrder;

    @ApiModelProperty("绑定的 Content 服务模块列表")
    private List<XTDModuleRefDto> modules;

    @ApiModelProperty("是否置顶（同一商城下最多一个置顶主服务）")
    private Boolean top;

    @ApiModelProperty("置顶大图")
    private String topImage;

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

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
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

    public List<XTDModuleRefDto> getModules() {
        return modules;
    }

    public void setModules(List<XTDModuleRefDto> modules) {
        this.modules = modules;
    }

    public Boolean getTop() {
        return top;
    }

    public void setTop(Boolean top) {
        this.top = top;
    }

    public String getTopImage() {
        return topImage;
    }

    public void setTopImage(String topImage) {
        this.topImage = topImage;
    }
}