package com.jd.mallcoo.mp.user.contract.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.util.Date;

/**
 * 通用DTO类
 * 有需要的DTO都需继承该类
 *
 * @author damon
 * @date 2020-08-13
 */
@Data
public class BaseDTO {

    /**
     * 主键
     */
    private long id;

    /**
     * 记录创建者id
     */
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    private String creator;

    /**
     * 记录创建时间
     */
    @JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    private Date createTime;

    /**
     * 记录更新者id
     */
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    private String updator;

    /**
     * 记录更新时间
     */
    @JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    private Date updateTime;

    /**
     * 状态
     */
    private int status;
}
