package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import com.jd.mallcoo.pojo.mongo.model.RouteField;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 路由模板Vo
 *
 * @author mallcoo
 */
public class RouteVo extends BaseDTO {

    /** ID */
    @Schema(description = "ID")
    private Long id;

    /** 能力域ID */
    @Schema(description = "能力域ID")
    private Long capabilityId;

    /** 路由模板名称 */
    @Schema(description = "路由模板名称")
    private String name;

    /** 版本号 */
    @Schema(description = "版本号")
    private String version;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    /** 路由模板字段配置列表 */
    @Schema(description = "路由模板字段配置列表")
    private List<RouteField> fields;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<RouteField> getFields() {
        return fields;
    }

    public void setFields(List<RouteField> fields) {
        this.fields = fields;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
