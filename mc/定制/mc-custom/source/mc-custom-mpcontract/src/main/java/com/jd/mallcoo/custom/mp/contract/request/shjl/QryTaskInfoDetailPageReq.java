package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/28
 * @description：
 */
public class QryTaskInfoDetailPageReq extends BasePageRequest {

    /**
     * 任务id
     */
    @ApiModelProperty(value = "任务id")
    private Long taskId;

    @ApiModelProperty(value = "店员ID")
    private Long userId;

    @ApiModelProperty(value = "账期")
    private String taskImplement;

    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;

    private List<Long> userIds;

    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        return null;
    }

    public List<Long> getUserIds() {
        return userIds;
    }

    public void setUserIds(List<Long> userIds) {
        this.userIds = userIds;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }
}
