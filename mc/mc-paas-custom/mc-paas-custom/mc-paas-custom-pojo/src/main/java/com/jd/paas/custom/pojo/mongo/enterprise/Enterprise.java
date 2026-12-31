package com.jd.paas.custom.pojo.mongo.enterprise;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc B端企业档案（归属集团层，跨项目共享）
 */
@Document(collection = "Enterprise")
@Data
public class Enterprise extends BaseEntity {
    /**
     * 集团ID（企业归属集团）
     */
    private Long groupId;

    /**
     * 企业名称
     */
    private String enterpriseName;

    /**
     * 统一社会信用代码（18位，集团内唯一）
     */
    private String creditCode;

    /**
     * 行业类型（系统字典维护）
     */
    private String industryType;

    /**
     * 联系人姓名
     */
    private String contactName;

    /**
     * 联系电话（手机号）
     */
    private String contactPhone;

    /**
     * 签约状态 1:合作中 2:待签约 3:已终止
     */
    private Integer signStatus;

    /**
     * 合同有效期-开始
     */
    private LocalDateTime contractStartTime;

    /**
     * 合同有效期-结束
     */
    private LocalDateTime contractEndTime;

    /**
     * 企业等级 1:注册企业会员 2:高级企业会员
     */
    private Integer enterpriseLevel;

    /**
     * 关联项目（集团下项目ID集合；仅集团层可配置；为空表示全项目只读）
     */
    private List<Long> relatedMallIds;

    /**
     * 档案状态 1:有效 2:失效
     */
    private Integer archiveStatus;

    /**
     * 是否黑名单 0:非黑名单 1:黑名单
     * 历史数据未存该字段，基础类型默认值 0，即历史企业均为非黑名单
     */
    private int blackFlag;
}
