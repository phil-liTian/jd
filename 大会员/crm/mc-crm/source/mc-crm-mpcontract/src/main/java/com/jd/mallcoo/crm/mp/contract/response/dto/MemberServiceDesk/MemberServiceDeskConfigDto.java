package com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk;

import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.CustomJumpConfigDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 会员客服台配置DTO
 * @author wangchongfei
 * @date 2024/04/24 11:45
 */
@ApiModel(value = "会员客服台配置DTO")
public class MemberServiceDeskConfigDto {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id")
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id")
    private Long projectId;

    /**
     * 可见用户资料管理（选中字段才会展示在会员客服台的用户信息栏）
     */
    @ApiModelProperty("可见用户资料管理（选中字段才会展示在会员客服台的用户信息栏）")
    private List<String> visibleFieldsList;

    /**
     * 脱敏可见用户资料管理（同时选中为可见与脱敏可见的，统一按脱敏可见处理）
     *
     */
    @ApiModelProperty("脱敏可见用户资料管理（同时选中为可见与脱敏可见的，统一按脱敏可见处理）")
    private List<String> sensitiveFieldsList;

    /**
     * 支持查看用户消费积分记录
     */
    @ApiModelProperty("支持查看用户消费积分记录")
    private Integer canViewConsume;

    //region 操作台管理

    /**
     * 客服台可操作  MSDCanOperateActionEnum
     */
    @ApiModelProperty("客服台可操作  MSDCanOperateActionEnum")
    public List<Integer> operateList;

    /**
     * 客服台可跳转业务操作  MSDCanJumpActionEnum
     */
    @ApiModelProperty("客服台可跳转业务操作  MSDCanJumpActionEnum")
    public List<Integer> jumpList;

    /**
     * 客服台自定义跳转业务操作
     */
    @ApiModelProperty(value = "客服台自定义跳转业务操作")
    private List<CustomJumpConfigDTO> customJumpList;

    //endregion


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public List<String> getVisibleFieldsList() {
        return visibleFieldsList;
    }

    public void setVisibleFieldsList(List<String> visibleFieldsList) {
        this.visibleFieldsList = visibleFieldsList;
    }

    public List<String> getSensitiveFieldsList() {
        return sensitiveFieldsList;
    }

    public void setSensitiveFieldsList(List<String> sensitiveFieldsList) {
        this.sensitiveFieldsList = sensitiveFieldsList;
    }

    public Integer getCanViewConsume() {
        return canViewConsume;
    }

    public void setCanViewConsume(Integer canViewConsume) {
        this.canViewConsume = canViewConsume;
    }

    public List<Integer> getOperateList() {
        return operateList;
    }

    public void setOperateList(List<Integer> operateList) {
        this.operateList = operateList;
    }

    public List<Integer> getJumpList() {
        return jumpList;
    }

    public void setJumpList(List<Integer> jumpList) {
        this.jumpList = jumpList;
    }

    public List<CustomJumpConfigDTO> getCustomJumpList() {
        return customJumpList;
    }

    public void setCustomJumpList(List<CustomJumpConfigDTO> customJumpList) {
        this.customJumpList = customJumpList;
    }
}
