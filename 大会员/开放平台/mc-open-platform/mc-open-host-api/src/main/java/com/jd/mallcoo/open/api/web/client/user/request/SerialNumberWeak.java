package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;
import java.util.Date;

/**
 * 流水号弱匹配模型
 */
@Data
public class SerialNumberWeak {
    private Long mallID;
    private Long shopID;
    private String shopCode;
    private Double amount;
    private Date tradeTime;
    private String deviceID;
    private String tradeSerialNo;
}