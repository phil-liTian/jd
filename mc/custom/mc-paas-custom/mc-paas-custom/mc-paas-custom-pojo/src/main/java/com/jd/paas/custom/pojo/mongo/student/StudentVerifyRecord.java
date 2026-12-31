package com.jd.paas.custom.pojo.mongo.student;

import com.jd.paas.custom.common.enums.VerifySourceEnum;
import com.jd.paas.custom.common.enums.VerifyStatusEnum;
import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/26 20:13
 * @Desc 学生认证记录
 */
@Document(collection = "StudentVerifyRecord")
@Data
public class StudentVerifyRecord extends BaseEntity {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 认证记录编号
     */
    private String verifyNo;

    /**
     * 用户id
     */
    private Long userId;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 会员手机号
     */
    private String mobile;

    /**
     * 认证来源 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证
     */
    private int verifySource = VerifySourceEnum.USER.getCode();

    /**
     * 自定义参数 邀请人UID、带参码标识、操作人账号
     */
    private String customParam;

    /**
     * 操作类型 1:认证 2:删除
     */
    private Integer operatorType;;

    /**
     * 认证状态
     */
    private int verifyStatus = VerifyStatusEnum.PASSED.getCode();

    /**
     * 认证有效期-开始
     */
    private LocalDateTime startTime;

    /**
     * 认证有效期-结束
     */
    private LocalDateTime endTime;

    /**
     * 勋章 ID
     */
    private String medalId;
}
