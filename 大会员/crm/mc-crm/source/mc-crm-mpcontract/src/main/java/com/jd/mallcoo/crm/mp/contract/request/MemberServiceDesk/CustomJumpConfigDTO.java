package com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk;

import com.baomidou.mybatisplus.annotation.TableField;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 客服台自定义跳转业务操作
 * @author wangchongfei
 * @date 2024/04/24 9:30
 */
@ApiModel(value = "客服台自定义跳转业务操作")
public class CustomJumpConfigDTO {

    /**
     * 主键
     */
    @ApiModelProperty(value = "主键", required = true)
    private Long id;

    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;

    /**
     * 配置ID
     */
    @ApiModelProperty(value = "配置ID", required = true)
    private Long msdConfigId;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    @NotBlank
    private String name;

    /**
     * 后台地址
     */
    @ApiModelProperty(value = "后台地址")
    @NotBlank
    private String url;

    /**
     * 参数字段
     */
    @ApiModelProperty(value = "参数字段")
    private List<String> fieldList;

    /**
     * 排序值
     */
    @ApiModelProperty(value = "排序值")
    private Integer sort;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty("逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除")
    private Integer bizStatus;


    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public List<String> getFieldList() {
        return fieldList;
    }

    public void setFieldList(List<String> fieldList) {
        this.fieldList = fieldList;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getSort() {
        return sort;
    }

    public void setSort(Integer sort) {
        this.sort = sort;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getMsdConfigId() {
        return msdConfigId;
    }

    public void setMsdConfigId(Long msdConfigId) {
        this.msdConfigId = msdConfigId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
