package com.jd.mallcoo.open.api.web.model.customization.ydyun;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 添加闸机数据参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AddGateDataParam {

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 进场时间
     */
    @JsonProperty("EnterTime")
    private String enterTime;

    /**
     * 过闸时间
     */
    @JsonProperty("PassTime")
    private String passTime;

    /**
     * 过闸闸机
     */
    @JsonProperty("PassGate")
    private String passGate;

    /**
     * 进出标识 (1:进场 2:出场)
     */
    @JsonProperty("PassInOurOutFlag")
    private Integer passInOurOutFlag;

    /**
     * 过闸方向
     */
    @JsonProperty("PassDirect")
    private Integer passDirect;

    /**
     * 过闸类型
     */
    @JsonProperty("PassType")
    private Integer passType;

    /**
     * 过闸描述
     */
    @JsonProperty("PassDescribe")
    private String passDescribe;
}
