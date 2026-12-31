package com.jd.mallcoo.open.api.web.model.clientuser;

import lombok.Data;
import java.util.Date;

/**
 * 获取消费积分列表请求
 */
@Data
public class GetConsumeBonusModelRequest {
    private Long mallID;
    private Long shopID;
    private String mobile;
    private Date consumeStartTime;
    private Date consumeEndTime;
    private Double consumeAmount;
    private String deviceID;
    private String tradeSerialNo;
    private Long pagingID;
    private Integer pageSize;
    private Long userID;
}
