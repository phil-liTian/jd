package com.jd.mallcoo.invoicecenter.service.core.client.op.dto;


import com.jd.mallcoo.invoicecenter.service.core.client.base.BaseMallIDRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 10:54
 * @desc : 文件描述
 */
public class CardSignPostRequest extends BaseMallIDRequest {

    public CardSignPostRequest(long mid){
        this.setMallID(mid);
    }

    //
    // 摘要:
    //     卡券card_id
    public String card_id ;

    //
    // 摘要:
    //     卡券code
    public String code;

    //
    // 摘要:
    //     指定领券用户的openid
    public String openid;
}
