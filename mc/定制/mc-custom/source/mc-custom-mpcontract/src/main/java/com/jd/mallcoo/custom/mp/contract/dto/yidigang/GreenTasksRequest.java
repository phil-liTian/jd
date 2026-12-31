package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class GreenTasksRequest extends BasePageRequestV2 {
    private String name;
    private Integer taskType;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }
}
