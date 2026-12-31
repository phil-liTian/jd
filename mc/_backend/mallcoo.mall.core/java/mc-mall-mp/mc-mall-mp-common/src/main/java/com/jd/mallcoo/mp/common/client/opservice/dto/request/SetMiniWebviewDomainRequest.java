package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 设置小程序Webview域名请求
 * 对应 C#: SetMiniWebviewDomainRequest
 */
@Data
@Accessors(chain = true)
public class SetMiniWebviewDomainRequest {

    //
    // 摘要:
    //     微信小程序appID
    private String appID;

    //
    // 摘要:
    //     操作类型
    private Integer action;

    //
    // 摘要:
    //     request合法域名，当action参数是get时不需要此字段
    private String domain;


    //
    // 摘要:
    //     操作userid
    private long userID;

    //
    // 摘要:
    //     操作username
    private String userName;
}
