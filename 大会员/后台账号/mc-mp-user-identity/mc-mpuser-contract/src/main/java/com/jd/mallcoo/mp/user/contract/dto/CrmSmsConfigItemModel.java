package com.jd.mallcoo.mp.user.contract.dto;

import lombok.Data;

@Data
public class CrmSmsConfigItemModel {

    private String apiUrl;

    private String appId;

    private String desc;

    private String privateKey;

    private String publicKey;
}
