package com.jd.paas.custom.pojo.mongo.enterprise;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc B端企业批量导入记录
 */
@Document(collection = "EnterpriseBatchImportRecord")
@Data
public class EnterpriseBatchImportRecord extends BaseEntity {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 业务类型 1:企业档案 2:企业员工关系
     */
    private Integer bizType;

    /**
     * 企业ID（bizType=2 员工导入时填；bizType=1 为 null）
     */
    private Long enterpriseId;

    /**
     * 操作类型 1:新增 2:解绑（本期仅新增）
     */
    private Integer operateType;

    /**
     * 上传文件名称
     */
    private String fileName;

    /**
     * 上传文件URL（文件中心路径）
     */
    private String fileUrl;

    /**
     * 处理状态 1:未开始 2:排队中 3:处理中 4:处理完成 5:处理失败 6:已取消
     */
    private Integer status;

    /**
     * 总条数
     */
    private Integer totalCount;

    /**
     * 已执行条数
     */
    private Integer executedCount;

    /**
     * 成功条数
     */
    private Integer successCount;

    /**
     * 失败条数
     */
    private Integer failCount;

    /**
     * 异常说明（整体异常或汇总信息）
     */
    private String errorMsg;

    /**
     * 异常数据文件URL（失败行导出Excel的文件中心路径）
     */
    private String failFileUrl;

    /**
     * 异常数据文件名称
     */
    private String failFileName;
}
