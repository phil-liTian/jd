package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.pojo.mongo.model.RouteField;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;

import java.util.List;

/**
 * 路由模板保存请求
 *
 * @author mallcoo
 */
public class RouteSaveRequest {

    /** ID（更新时必传） */
    @Schema(description = "ID（更新时必传）")
    private Long id;

    /** 能力域ID */
    @NotNull(message = "能力域ID不能为空")
    @Schema(description = "能力域ID", required = true)
    private Long capabilityId;

    /** 路由模板名称 */
    @NotBlank(message = "路由模板名称不能为空")
    @Schema(description = "路由模板名称", required = true)
    private String name;

    /** 版本号 */
    @NotBlank(message = "版本号不能为空")
    @Schema(description = "版本号", required = true)
    private String version;

    /** 路由模板字段配置列表 */
    @NotEmpty(message = "字段配置列表不能为空")
    @Schema(description = "路由模板字段配置列表", required = true)
    private List<RouteField> fields;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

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

    public List<RouteField> getFields() {
        return fields;
    }

    public void setFields(List<RouteField> fields) {
        this.fields = fields;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
