package com.jd.mallcoo.invoicecenter.service.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 10:56
 * @desc : 文件描述
 */
public class CardSignModel {

    public String appid;

    public String noncestr;

    public String timestamp;

    public String signature;

    public String ticket;
}
