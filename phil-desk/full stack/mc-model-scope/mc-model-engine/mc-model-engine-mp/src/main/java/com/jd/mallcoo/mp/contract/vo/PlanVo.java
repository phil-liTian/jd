package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import com.jd.mallcoo.pojo.mongo.model.PlanRoute;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 方案Vo
 *
 * @author mallcoo
 */
public class PlanVo extends BaseDTO {

    /** ID */
    @Schema(description = "ID")
    private Long id;

    /** 方案名称 */
    @Schema(description = "方案名称")
    private String name;

    /** 版本号 */
    @Schema(description = "版本号")
    private String version;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    /** 方案路由配置列表 */
    @Schema(description = "方案路由配置列表")
    private List<PlanRoute> routes;

    /** 是否默认方案 */
    @Schema(description = "是否默认方案")
    private Boolean defaultFlag;

    /** 方案类型 */
    @Schema(description = "方案类型")
    private Integer type;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public List<PlanRoute> getRoutes() {
        return routes;
    }

    public void setRoutes(List<PlanRoute> routes) {
        this.routes = routes;
    }

    public Boolean getDefaultFlag() {
        return defaultFlag;
    }

    public void setDefaultFlag(Boolean defaultFlag) {
        this.defaultFlag = defaultFlag;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
