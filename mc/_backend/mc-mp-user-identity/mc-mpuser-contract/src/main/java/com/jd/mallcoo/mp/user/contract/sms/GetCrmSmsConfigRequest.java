package com.jd.mallcoo.mp.user.contract.sms;

import lombok.Data;

@Data
public class GetCrmSmsConfigRequest {

    private Long groupId;

    private Long projectId;
}
