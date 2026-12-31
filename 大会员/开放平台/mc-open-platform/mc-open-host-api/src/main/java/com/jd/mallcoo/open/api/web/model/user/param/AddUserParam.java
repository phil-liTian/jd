package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [新增用户接口]参数
 *
 * @author converted from C#
 */
@Data
public class AddUserParam {
    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 密码
     */
    @JsonProperty("Password")
    private String password;

    /**
     * 头像地址
     */
    @JsonProperty("Avatar")
    private String avatar;

    /**
     * 用户昵称
     */
    @JsonProperty("NickName")
    private String nickName;
}
