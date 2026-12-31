package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 能力域Vo
 *
 * @author mallcoo
 */
public class CapabilityVo extends BaseDTO {

    /** ID */
    @Schema(description = "ID")
    private Long id;

    /** 能力域code */
    @Schema(description = "能力域code")
    private String code;

    /** 能力域名称 */
    @Schema(description = "能力域名称")
    private String name;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    /** 引用字段code列表 */
    @Schema(description = "引用字段code列表")
    private List<Integer> fieldCodes;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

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

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<Integer> getFieldCodes() {
        return fieldCodes;
    }

    public void setFieldCodes(List<Integer> fieldCodes) {
        this.fieldCodes = fieldCodes;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
