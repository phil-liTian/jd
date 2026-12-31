package com.jd.paas.custom.pojo.mongo.enterprise;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级变更记录（审计追溯）
 */
@Document(collection = "EnterpriseLevelChangeLog")
@Data
public class EnterpriseLevelChangeLog extends BaseEntity {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 企业ID
     */
    private Long enterpriseId;

    /**
     * 变更前等级
     */
    private Integer fromLevel;

    /**
     * 变更后等级
     */
    private Integer toLevel;

    /**
     * 变更来源 1:手动 2:接口
     */
    private Integer changeSource;

    /**
     * 操作人（手动=操作账号；接口="系统"）
     */
    private String operator;

    /**
     * 备注（手动可填；接口展示传入备注）
     */
    private String remark;
}
