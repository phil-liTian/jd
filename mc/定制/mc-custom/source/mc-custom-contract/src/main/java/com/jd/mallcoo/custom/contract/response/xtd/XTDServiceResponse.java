package com.jd.mallcoo.custom.contract.response.xtd;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * C端主服务响应
 */
@ApiModel("新天地主服务响应")
public class XTDServiceResponse {

    @ApiModelProperty("服务ID")
    private long id;

    @ApiModelProperty("服务名称")
    private String serviceName;

    @ApiModelProperty("首页展示图")
    private String image;

    @ApiModelProperty("关联的 Content 服务模块列表")
    private List<XTDModuleRefResponse> modules;

    @ApiModelProperty("是否置顶")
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

    public List<XTDModuleRefResponse> getModules() {
        return modules;
    }

    public void setModules(List<XTDModuleRefResponse> modules) {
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