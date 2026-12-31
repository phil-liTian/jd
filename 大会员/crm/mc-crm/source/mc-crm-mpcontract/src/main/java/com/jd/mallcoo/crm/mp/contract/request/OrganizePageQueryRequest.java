package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 集团分页查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "集团分页查询参数")
public class OrganizePageQueryRequest extends PageBaseRequest {
    /**
     * 查询关键字
     */
    @Length(max = 20)
    @ApiModelProperty(value = "查询关键字，不超过20个字符")
    private String keyword;
    /**
     * 包含的项目id
     */
    @Min(1)
    @ApiModelProperty(value = "包含的项目id")
    private Long projectId;
    /**
     * 状态
     */
    @InList(value = {1, 2})
    @ApiModelProperty(value = "状态，取值：1-正常,2-冻结", allowableValues = "1,2")
    private Integer bizStatus;
    /**
     * 是否是空集团
     */
    @NotNull
    @InList(value = {0, 1, 2})
    @ApiModelProperty(value = "是否是空集团，取值：0-否,1-是,2-不限", allowableValues = "0,1,2", required = true)
    private Integer isEmpty;

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getisEmpty() {
        return isEmpty;
    }

    public void setisEmpty(Integer isEmpty) {
        this.isEmpty = isEmpty;
    }
}
