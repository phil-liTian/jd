package com.jd.mallcoo.mp.common.client.read.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 抽奖项目模型
 * 对应 C#: InterfaceDataModel
 */
@Data
@Accessors(chain = true)
public class LotteryItemModel {
    
    /** 抽奖ID */
    private Long lotteryID;
    
    /** 抽奖名称 */
    private String lotteryName;
    
    /** 商场ID */
    private Long mallID;
    
    /** 状态 */
    private Integer status;
    
    /** 开始时间 */
    private String startTime;
    
    /** 结束时间 */
    private String endTime;
}