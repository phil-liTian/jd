package com.jd.paas.custom.pojo.mongo.enterprise;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业-员工关系（不匹配用户中心，仅以手机号为员工标识）
 */
@Document(collection = "EnterpriseEmployeeRelation")
@Data
public class EnterpriseEmployeeRelation extends BaseEntity {
    /**
     * 集团ID（冗余，便于按集团范围查询）
     */
    private Long groupId;

    /**
     * 企业ID
     */
    private Long enterpriseId;

    /**
     * 员工手机号（员工标识）
     */
    private String mobile;

    /**
     * 用户姓名（来源于用户资料，可能为空；本期不匹配用户，预留字段）
     */
    private String userName;

    /**
     * 员工工号
     */
    private String employeeNo;

    /**
     * 岗位信息
     */
    private String position;

    /**
     * 入职时间
     */
    private LocalDate entryTime;

    /**
     * 关系状态 1:在职 2:非企业员工
     */
    private Integer relationStatus;
}
