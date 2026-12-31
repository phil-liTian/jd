package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

import java.util.List;

public class UserMissionRequest extends BaseUserIdRequest {
    private List<Long> taskId;

    public List<Long> getTaskId() {
        return taskId;
    }

    public void setTaskId(List<Long> taskId) {
        this.taskId = taskId;
    }

    @Override
    public String validate() {
        if(taskId==null||taskId.size()==0){
            return "未传入勋章任务id";
        }
        return super.validate();
    }
}
