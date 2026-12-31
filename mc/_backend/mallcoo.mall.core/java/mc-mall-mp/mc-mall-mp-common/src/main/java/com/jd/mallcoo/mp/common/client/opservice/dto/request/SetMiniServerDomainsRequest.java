package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 设置小程序服务器域名请求
 * 对应 C#: SetMiniServerDomainsRequest
 */
@Data
@Accessors(chain = true)
public class SetMiniServerDomainsRequest {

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
    private String requestDomain;

    //
    // 摘要:
    //     socket合法域名，当action参数是get时不需要此字段
    private String wsrequestDomain;

    //
    // 摘要:
    //     uploadFile合法域名，当action参数是get时不需要此字段
    private String uploadDomain;

    //
    // 摘要:
    //     downloadFile合法域名，当action参数是get时不需要此字段
    private String downloadDomain;

    //
    // 摘要:
    //     操作userid
    private long userID;

    //
    // 摘要:
    //     操作username
    private String userName;
}
