package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;
import org.springframework.lang.Nullable;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 更新用户昵称、头像请求类
 *
 * @author xyy
 * @date 2020-09-02
 */
@Data
public class UpdateUserBasicRequest {

    /**
     * 用户id
     */
    @NotNull(message = "ID为空")
    @Min(value = 1, message = "用户ID必须大于0")
    private Long userId;

    /**
     * 昵称
     */
    private String nickName;

    /**
     * 用户头像
     */
    private String avatar;

    /**
     * 激活状态  1:未激活，2:已激活
     */
    @Nullable
    private Integer isActivation;

    /**
     * 用户状态  1:正常，0：冻结
     */
    @Nullable
    private Integer status;
}
