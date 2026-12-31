package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;
import javax.validation.constraints.NotNull;

/**
 * 更新密码请求
 *
 * @author xyy
 * @date 2020-09-03
 */
@Data
public class UpdatePasswordRequest {

    /**
     * 旧密码
     */
    @NotNull
    private String oldPwd;

    /**
     * 新密码
     */
    @NotNull
    private String newPwd;

}
