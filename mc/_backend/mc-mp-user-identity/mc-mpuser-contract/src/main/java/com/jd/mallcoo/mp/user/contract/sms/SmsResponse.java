package com.jd.mallcoo.mp.user.contract.sms;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 16:19
 */
@Data
public class SmsResponse {

    /**
     * 接口访问结果(1/0) 1成功 0失败
     */
    @JsonProperty("m")
    private int m;

    /**
     * 错误信息
     */
    @JsonProperty("_e")
    private String e;

    /**
     * 数据
     */
    @JsonProperty("d")
    private String d;

}
