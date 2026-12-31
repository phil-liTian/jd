package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
@ApiModel
public class CategoryUpdateRequest {

    /**
     * 业态id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "业态id", required = true)
    private Long id;
    /**
     * 业态名称
     */
    @NotEmpty
    @Length(max = 20)
    @ApiModelProperty(value = "业态名称", required = true)
    private String name;
    /**
     * 第三方业态id
     */
    @Length(max = 32)
    @ApiModelProperty(value = "第三方业态id")
    private String thirdCategoryId;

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

    public String getThirdCategoryId() {
        return thirdCategoryId;
    }

    public void setThirdCategoryId(String thirdCategoryId) {
        this.thirdCategoryId = thirdCategoryId;
    }
}
