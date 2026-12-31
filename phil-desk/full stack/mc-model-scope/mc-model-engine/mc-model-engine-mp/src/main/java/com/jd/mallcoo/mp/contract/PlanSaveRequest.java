package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.pojo.mongo.model.PlanRoute;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;

import java.util.List;

/**
 * 方案保存请求
 *
 * @author mallcoo
 */
public class PlanSaveRequest {

    /** ID（更新时必传） */
    @Schema(description = "ID（更新时必传）")
    private Long id;

    /** 方案名称 */
    @NotBlank(message = "方案名称不能为空")
    @Schema(description = "方案名称", required = true)
    private String name;

    /** 版本号 */
    @NotBlank(message = "版本号不能为空")
    @Schema(description = "版本号", required = true)
    private String version;

    /** 方案路由配置列表 */
    @NotEmpty(message = "路由配置列表不能为空")
    @Schema(description = "方案路由配置列表", required = true)
    private List<PlanRoute> routes;

    /** 方案类型 */
    @NotNull(message = "方案类型不能为空")
    @Schema(description = "方案类型", required = true)
    private Integer type;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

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

    public List<PlanRoute> getRoutes() {
        return routes;
    }

    public void setRoutes(List<PlanRoute> routes) {
        this.routes = routes;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
