package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "新增集团参数")
public class OrganizeInsertRequest {
    /**
     * 集团名称
     */
    @NotEmpty
    @Length(max = 25)
    @ApiModelProperty(value = "集团名称，不超过25个字符", required = true)
    private String name;

    /**
     * 集团类型
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "集团类型，取值：1-会员积分池统一,2-会员积分池分开,3-每个项目独享会员积分体系", required = true, allowableValues = "1,2,3")
    private Integer businessPoolType;

    /**
     * 描述
     */
    @Length(max = 150)
    @ApiModelProperty(value = "描述，不超过150个字符")
    private String ogDesc;

    /**
     * 业务池名称，当 businessPoolType=1 时，接收此参数。
     */
    @Length(max = 25)
    @ApiModelProperty(value = "业务池名称，不超过25个字符")
    private String businessPoolName;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public String getOgDesc() {
        return ogDesc;
    }

    public void setOgDesc(String ogDesc) {
        this.ogDesc = ogDesc;
    }

    public String getBusinessPoolName() {
        return businessPoolName;
    }

    public void setBusinessPoolName(String businessPoolName) {
        this.businessPoolName = businessPoolName;
    }
}
