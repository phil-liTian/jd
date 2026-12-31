package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 新建/编辑主服务请求
 * id=0 时为新建，id>0 时为编辑
 */
public class XTDServiceRequest extends BaseMallIDRequest {

    @ApiModelProperty("服务ID（编辑时传入，新建时传0）")
    private long id;

    @ApiModelProperty(value = "服务名称，限10字", required = true)
    private String serviceName;

    @ApiModelProperty("首页展示图")
    private String image;

    @ApiModelProperty("绑定的 Content 服务模块列表")
    private List<XTDModuleRefDto> modules;

    @ApiModelProperty("是否置顶（同一商城下最多一个置顶主服务）")
    private Boolean top;

    @ApiModelProperty("置顶大图（置顶时必传）")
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