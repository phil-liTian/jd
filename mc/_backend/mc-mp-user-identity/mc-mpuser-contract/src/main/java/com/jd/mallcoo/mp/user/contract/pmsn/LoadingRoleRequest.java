package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;
import org.springframework.lang.Nullable;

import java.util.List;

/**
 * 编辑用户时角色加载请求
 *
 * @author xyy
 * @date 2020-08-19
 */
@Data
public class LoadingRoleRequest {
    /**
     * 集团ID
     */
    private List<Long> mallGroupIds;

    /**
     * 商场ID
     */
    private List<Long> mallIds;

    /**
     * 编辑的用户ID
     */
    @Nullable
    private Long editUserId;
    /**
     * 是否复制
     */
    private boolean copy;
}
