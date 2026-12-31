package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 集团
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@ApiModel(value = "集团")
public class OrganizeDTO extends DTOBase {

    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private String name;

    /**
     * 业务池类型 0:未配置|1:会员积分池统一|2:会员积分池分开
     */
    @ApiModelProperty(value = "集团类型。取值：1-全集团会员积分通,2-集团下部分项目会员积分通,3-每个项目单独会员积分通", allowableValues = "1,2,3")
    private Integer businessPoolType;


    /**
     * 是否是多项目集团 0:否|1:是
     */
    @ApiModelProperty(value = "是否是多项目集团 0:否|1:是")
    private Integer isMultiProject;

    /**
     * 简介
     */
    @ApiModelProperty(value = "简介")
    private String ogDesc;

    /**
     * 是否是空集团
     */
    @ApiModelProperty(value = "是否是空集团。取值：0-否,1-是", allowableValues = "0,1")
    private Integer isEmpty;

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

    public Integer getIsMultiProject() {
        return isMultiProject;
    }

    public void setIsMultiProject(Integer isMultiProject) {
        this.isMultiProject = isMultiProject;
    }

    public String getOgDesc() {
        return ogDesc;
    }

    public void setOgDesc(String ogDesc) {
        this.ogDesc = ogDesc;
    }

    public Integer getIsEmpty() {
        return isEmpty;
    }

    public void setIsEmpty(Integer isEmpty) {
        this.isEmpty = isEmpty;
    }
}
