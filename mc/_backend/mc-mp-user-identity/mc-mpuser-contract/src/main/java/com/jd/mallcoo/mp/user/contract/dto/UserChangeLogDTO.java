package com.jd.mallcoo.mp.user.contract.dto;

import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户变更日志 DTO
 * 用于 MQ 消息传输
 *
 * @Author: Claude
 * @Date: 2026-07-20
 */
@Data
public class UserChangeLogDTO {
    /**
     * 事件类型：1-创建 2-变更 3-状态变更
     */
    private Integer eventType;

    /**
     * 用户ID
     */
    private String userId;

    /**
     * 账号类型：1=单商场 2=多商场 3=集团商场
     */
    private Integer userType;

    /**
     * 登录账号
     */
    private String account;

    /**
     * 姓名
     */
    private String name;

    /**
     * 昵称，显示名称
     */
    private String nickName;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 电子邮箱
     */
    private String email;

    /**
     * 账号状态：-1=删除 0=冻结 1=正常 2=待激活
     */
    private Integer status;

    /**
     * 单商场场景（MP 账号事件）所属项目 ID，与 mallIds 二选一
     */
    private Long mallId;

    /**
     * 商场权限列表（全量），对应 ab_contact.mall_id
     */
    private java.util.List<Long> mallIds;

    /**
     * 集团ID 对应集团商场
     */
    private Long groupId;

    private List<Long> shopIds;
}
