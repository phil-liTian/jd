package com.jd.mallcoo.mp.common.client.clientuser.dto.request;

import com.jd.mallcoo.mp.common.enums.SNSType;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * GetUserRequest
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class GetUserRequest {

    /** 商场ID */
    private Long MallID;

    /** 手机号 */
    private String Mobile;

    /** 用户ID */
    private Long UID;

    /** OpenID */
    private String OpenID;

    /** SNSType */
    private SNSType SNSType;

    /** 是否只查询用户 */
    private Boolean IsQueryOnlyUser;

    /**
     * 获取搜索键
     * @return 搜索键字符串
     */
    public String getSearchKey() {
        return "mid:" + MallID + ",mobile:" + Mobile;
    }
}