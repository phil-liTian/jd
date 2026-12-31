package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class CheckPointConfig extends ActiveBase {
    /**
     * 打卡阶段
     */
    @Field("CheckPointSteps")
    private List<CheckPointStep> checkPointSteps;

    public List<CheckPointStep> getCheckPointSteps() {
        return checkPointSteps;
    }

    public void setCheckPointSteps(List<CheckPointStep> checkPointSteps) {
        this.checkPointSteps = checkPointSteps;
    }
}
