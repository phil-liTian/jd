package com.jd.mallcoo.open.api.web.model.ims;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 消费-满赠记录查询参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetConsumeRecordListParam {

    /**
     * 手机号(与会员卡号二选一)
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号(与手机号二选一)
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 交易ID
     */
    @JsonProperty("TradeID")
    private String tradeID;

    /**
     * 事件触发时间-开始时间【必填】
     */
    @JsonProperty("EventBeginTime")
    private Date eventBeginTime;

    /**
     * 事件触发时间-结束时间【必填】
     */
    @JsonProperty("EventEndTime")
    private Date eventEndTime;

    /**
     * 页码(默认1)
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 每页条数(默认10)
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 10;
}
