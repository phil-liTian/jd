package com.jd.mallcoo.mp.mp.contract.response;

import lombok.Data;
import java.time.LocalDateTime;

/**
 * 业务日志展示模型
 * 对应 .NET: Mallcoo.BzLog.MP.ContractModel.BzLogModel
 * <p>
 * 用于 Controller 层返回，避免暴露 BzLog 实体中的 BsonDoc 字段。
 * 新增 strOperaTime 字段为操作时间的格式化字符串（yyyy-MM-dd HH:mm:ss）。
 *
 * @author mallcoo
 */
@Data
public class BzLogModel {

    /**
     * 主键ID
     */
    private String id;

    /**
     * 多张表关联ID
     */
    private String traceId;

    /**
     * 站点ID
     */
    private Long siteId;

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 商场名
     */
    private String mallName;

    /**
     * 业务类型ID
     */
    private Integer bzTypeId;

    /**
     * 业务类型名称
     */
    private String bzTypeName;

    /**
     * 实体名称
     */
    private String entityName;

    /**
     * 业务类型dll文件
     */
    private String dllPath;

    /**
     * 表名
     */
    private String tableName;

    /**
     * 表中文名
     */
    private String tableNameCn;

    /**
     * 关联业务实体ID
     */
    private String bzRefId;

    /**
     * DB整条数据Bson格式
     */
    private String jsonDoc;

    /**
     * 根据业务反射、解析结果
     */
    private String content;

    /**
     * 操作人ID
     */
    private Long operatorId;

    /**
     * 操作人账号名称
     */
    private String operator;

    /**
     * 操作时间
     */
    private LocalDateTime operateTime;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    /**
     * 操作时间格式化字符串（yyyy-MM-dd HH:mm:ss）
     */
    private String strOperaTime;
}
