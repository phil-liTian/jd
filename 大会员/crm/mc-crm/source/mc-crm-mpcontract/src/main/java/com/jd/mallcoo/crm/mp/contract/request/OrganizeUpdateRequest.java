package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "更新集团参数")
public class OrganizeUpdateRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long id;
    /**
     * 集团名称
     */
    @NotEmpty
    @Length(max = 25)
    @ApiModelProperty(value = "集团名称，不超过25个字符", required = true)
    private String name;
    /**
     * 描述
     */
    @Length(max = 150)
    @ApiModelProperty(value = "描述，不超过150个字符")
    private String ogDesc;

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

    public String getOgDesc() {
        return ogDesc;
    }

    public void setOgDesc(String ogDesc) {
        this.ogDesc = ogDesc;
    }
}
