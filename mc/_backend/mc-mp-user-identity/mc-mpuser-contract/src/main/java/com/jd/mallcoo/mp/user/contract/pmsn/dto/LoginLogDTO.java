package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.mp.user.contract.dto.BaseDTO;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * @author damon
 */
@Data
public class LoginLogDTO {

    /**
     * 主键
     */
    private long id;

    /**
     * 用户id
     */
    private long userId;

    /**
     * 用户名
     */
    private String name;

    /**
     * 用户昵称
     */
    private String nickName;

    /**
     * 真实姓名
     */
    private String realName;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * E-Mail
     */
    private String email;

    /**
     * 用户类型
     */
    private Integer userType;

    /**
     * 关联商场ID
     */
    public List<Long> mallIdList ;

    /**
     * 关联商场名称
     */
    public String mallName ;

    /**
     * 登录时间
     */
    @JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    private LocalDateTime loginTime;

    /**
     * 日志类型
     */
    private Integer logType;

    /**
     * 登录IP
     */
    private String loginIp;

    /**
     * 用户登录系统版本（1：CMS定制版；2：MP标准版）
     */
    private String siteType;
}
