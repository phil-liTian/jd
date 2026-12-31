package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetTaskListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }


    /**
     *     GreenTravel(3,"绿色出行"),
     *     GreenConsumption(4,"绿色消费"),
     *     GreenLiving(5,"绿色生活"),
     *     IKEA(6,"宜家家居"),
     *     IKEA_OFFICE(9,"荟聚办公"),
     */
    @ApiModelProperty(value = "任务分类：0-全部, 3-绿色出行, 5-绿色生活, 6-宜家家居, 9-荟聚办公")
    private Integer taskClassification;

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
    }
}
