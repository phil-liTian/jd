package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * 批量开户请求参数
 *
 * @auth xyy
 * @date 2020-09-11
 */
@Data
public class BatchInsertUserRequest {
    /**
     * 所选商场ID
     */
    @Min(value = 1, message = "请选择商场")
    private Long mallId;

    /**
     * 商户id集合
     */
    @NotEmpty(message = "请选择商户")
    private List<Long> shopIds;

    /**
     * 角色id集合
     */
    @NotEmpty(message = "请选择角色")
    private List<Long> roleIds;

    /**
     * 是否允许创建多个商家账号
     */
    private boolean isRepeat;
}
