package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 用户资料提交请求V2
 */
@Data
public class UserPostRequestV2 {
    /** 用户资料模型 */
    private UserPostCModel userPostCModel;
    /** 用户信息(JSON) */
    private String userInfo;
    /** 修改来源 */
    private Integer modifySource;
}
