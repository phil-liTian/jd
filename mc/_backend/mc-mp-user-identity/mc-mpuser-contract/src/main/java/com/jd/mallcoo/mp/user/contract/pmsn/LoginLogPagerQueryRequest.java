package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import java.util.Date;

/**
 * 用户登录日志列表查询请求类
 *
 * @author damon
 * @date 2020-08-13
 */
@Data
@EqualsAndHashCode(callSuper=true)
public class LoginLogPagerQueryRequest extends BasePageRequest {

    /**
     * 商场id
     */
    @Min(value = 1, message = "商场id必须大于0")
    private Long mallId;

    /**
     * 用户id
     */
    @Min(value = 1, message = "用户id必须大于0")
    private Long userId;

    /**
     * 登录名
     */
    @Length(max = 20, message = "登录名长度不可超20个字符")
    private String userName;

    /**
     * 登录类型
     */
    @InList(value = {1, 2}, message = "登录类型错误")
    private Integer logType;

    /**
     * 记录开始时间
     */
    private Date startTime;

    /**
     * 记录截止时间
     */
    private Date endTime;
}
