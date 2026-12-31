package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;

@Data
public class GetUserForOpenRequest {

    private  long MallID;

    private String Mobile;

    private long UID;

    private boolean ISRealBonus;

    private  Integer MallCardSNStype;
}
