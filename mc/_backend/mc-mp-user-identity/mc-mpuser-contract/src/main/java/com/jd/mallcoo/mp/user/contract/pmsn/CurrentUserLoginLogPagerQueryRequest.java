package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;

import java.util.Date;

/**
 * 分页查询当前登录用户登录日志的参数类
 *
 * @author damon
 * @date 2020-08-18
 */
@Data
public class CurrentUserLoginLogPagerQueryRequest extends BasePageRequest {
    /**
     * 日志记录开始时间
     */
    private Date startTime;

    /**
     * 日志记录截止时间
     */
    private Date endTime;
}
