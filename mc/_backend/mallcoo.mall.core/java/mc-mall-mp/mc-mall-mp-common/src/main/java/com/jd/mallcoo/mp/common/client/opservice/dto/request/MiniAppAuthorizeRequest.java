package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 小程序授权请求
 * 对应 C#: MiniAppAuthorizeRequest
 */
@Data
@Accessors(chain = true)
public class MiniAppAuthorizeRequest {

    //
    // 摘要:
    //     商场ID
    private long mallID;

    //
    // 摘要:
    //     开放平台，默认为微信
    private Integer platForm;

    //

    //
    // 摘要:
    //     商户ID
    private Long sids;

    //
    // 摘要:
    //     授权码
    private String authorization_codes;

    //
    // 摘要:
    //     操作人ID
    private long userID;

    //
    // 摘要:
    //     操作人名称
    private String userName;
}
