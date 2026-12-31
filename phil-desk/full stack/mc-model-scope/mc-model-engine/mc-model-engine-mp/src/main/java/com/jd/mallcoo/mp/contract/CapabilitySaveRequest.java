package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;

import java.util.List;

/**
 * 能力域保存请求
 *
 * @author mallcoo
 */
public class CapabilitySaveRequest {

    /** ID（更新时必传） */
    @Schema(description = "ID（更新时必传）")
    private Long id;

    /** 能力域code */
    @NotBlank(message = "能力域code不能为空")
    @Schema(description = "能力域code", required = true)
    private String code;

    /** 能力域名称 */
    @NotBlank(message = "能力域名称不能为空")
    @Schema(description = "能力域名称", required = true)
    private String name;

    /** 引用字段code列表 */
    @NotEmpty(message = "字段code列表不能为空")
    @Schema(description = "引用字段code列表", required = true)
    private List<Integer> fieldCodes;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Integer> getFieldCodes() {
        return fieldCodes;
    }

    public void setFieldCodes(List<Integer> fieldCodes) {
        this.fieldCodes = fieldCodes;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
