package com.jd.mallcoo.invoicecenter.service.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 10:42
 * @desc : 文件描述
 */
public class AliRequest {

    /**
     * 商场ID
      */
    public long MallID;

    /**
     * 开放平台，默认为微信
      */
    public int PlatForm;

    /**
     * 业务参数，内容为json格式
     */
    public String BizContent;
}
