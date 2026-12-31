package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 业务日志实体
 * 对应 .NET: Mallcoo.BzLog.MP.Entity.BzLog
 * <p>
 * 主键为 ObjectId 字符串，不继承 BaseCommonEntity（ID 类型与审计字段均不同）。
 * Java 字段名遵循小驼峰命名，@Field / @JsonProperty 注解值映射到 MongoDB 中 .NET 存储的 PascalCase 字段名。
 *
 * @author mallcoo
 */
@Data
@Document(collection = "BzLog")
public class BzLog {

    /**
     * 主键ID（ObjectId 字符串）
     */
    @Id
    @JsonProperty("ID")
    private String id;

    /**
     * 多张表关联ID
     */
    @Field("TraceID")
    @JsonProperty("TraceID")
    private String traceId;

    /**
     * 站点ID
     */
    @Field("SiteID")
    @JsonProperty("SiteID")
    private Long siteId;

    /**
     * 商场ID
     */
    @Field("MallID")
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 商场名
     */
    @Field("MallName")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 业务类型ID
     */
    @Field("BzTypeID")
    @JsonProperty("BzTypeID")
    private Integer bzTypeId;

    /**
     * 业务类型名称
     */
    @Field("BzTypeName")
    @JsonProperty("BzTypeName")
    private String bzTypeName;

    /**
     * 实体名称（全命名空间）
     */
    @Field("EntityName")
    @JsonProperty("EntityName")
    private String entityName;

    /**
     * 业务类型dll文件
     */
    @Field("DllPath")
    @JsonProperty("DllPath")
    private String dllPath;

    /**
     * 表名
     */
    @Field("TableName")
    @JsonProperty("TableName")
    private String tableName;

    /**
     * 表中文名
     */
    @Field("TableNameCN")
    @JsonProperty("TableNameCN")
    private String tableNameCn;

    /**
     * 关联业务实体ID
     */
    @Field("BzRefID")
    @JsonProperty("BzRefID")
    private String bzRefId;

    /**
     * DB整条数据Bson格式
     */
    @Field("JsonDoc")
    @JsonProperty("JsonDoc")
    private String jsonDoc;

    /**
     * 根据业务反射、解析结果
     */
    @Field("Content")
    @JsonProperty("Content")
    private String content;

    /**
     * 操作人ID
     */
    @Field("OperatorID")
    @JsonProperty("OperatorID")
    private Long operatorId;

    /**
     * 操作人账号名称
     */
    @Field("Operator")
    @JsonProperty("Operator")
    private String operator;

    /**
     * 操作时间
     */
    @Field("OperateTime")
    @JsonProperty("OperateTime")
    private LocalDateTime operateTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造函数
     */
    public BzLog() {
        this.operateTime = LocalDateTime.now();
        this.createTime = LocalDateTime.now();
    }
}
