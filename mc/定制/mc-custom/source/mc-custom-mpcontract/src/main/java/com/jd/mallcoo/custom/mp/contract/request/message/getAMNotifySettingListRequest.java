package com.jd.mallcoo.custom.mp.contract.request.message;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:58
 * @desc : 文件描述
 */
public class getAMNotifySettingListRequest  extends BasePageRequestV2 {
    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 状态
     */
    @ApiModelProperty(value = "状态 1:正常 2:冻结")
    private Integer status;

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
