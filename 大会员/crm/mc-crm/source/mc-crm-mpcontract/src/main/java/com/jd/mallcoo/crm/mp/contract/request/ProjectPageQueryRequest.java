package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;

/**
 * 项目列表分页查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "项目列表分页查询参数")
public class ProjectPageQueryRequest extends PageBaseRequest {
    /**
     * 关键字，包含项目id、项目名称、项目英文名称
     */
    @Length(max = 50)
    @ApiModelProperty(value = "关键字，包含项目id、项目名称、项目英文名称，不超过50个字符")
    private String keyword;
    /**
     * 项目类型
     */
    @InList(value = {1, 2, 3, 4, 5})
    @ApiModelProperty(value = "项目类型，取值：1-购物中心,2-写字楼,3-住宅,4-酒店,5-其他", allowableValues = "1,2,3,4,5")
    private Integer projectType;
    /**
     * 是否是测试
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否是测试，取值：0-否,1-是", allowableValues = "0,1")
    private Integer isTest;
    /**
     * 状态
     */
    @InList(value = {1, 2})
    @ApiModelProperty(value = "状态，取值：1-正常,2-冻结", allowableValues = "1,2")
    private Integer bizStatus;


    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getProjectType() {
        return projectType;
    }

    public void setProjectType(Integer projectType) {
        this.projectType = projectType;
    }

    public Integer getIsTest() {
        return isTest;
    }

    public void setIsTest(Integer isTest) {
        this.isTest = isTest;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
