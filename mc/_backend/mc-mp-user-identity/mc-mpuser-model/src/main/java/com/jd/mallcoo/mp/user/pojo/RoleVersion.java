package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 角色版本实体（角色变更记录）
 * <p>
 * 每一条记录保存的是变更完成后的角色全量快照，历史记录不随角色编辑而改变，直到角色被删除。
 *
 * @Date: 2026/10/08
 */
@Data
@Document(collection = "RoleVersion")
public class RoleVersion {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey(db = DBConsts.Mallcoo, sequenceTable = "Sequence")
    private long id;

    /**
     * 角色ID
     */
    @Field("RoleID")
    private long roleId;

    /**
     * 版本号，从 0 开始（0 为存量角色第一次编辑时补的基线版本）
     */
    @Field("Version")
    private int version;

    /**
     * 变更动作：1-创建了角色，2-编辑了角色，3-还原了角色
     */
    @Field("Action")
    private Integer action;

    /**
     * 还原操作的来源版本号，仅 action=3（还原）时有值
     */
    @Field("SourceVersion")
    private Integer sourceVersion;

    /**
     * 是否为存量角色补录的基线版本
     */
    @Field("Baseline")
    private boolean baseline;

    /**
     * 操作人ID
     */
    @Field("OperatorID")
    private long operatorId;

    /**
     * 操作人账号
     */
    @Field("OperatorName")
    private String operatorName;

    /**
     * 操作人真实姓名
     */
    @Field("OperatorRealName")
    private String operatorRealName;

    /**
     * 操作时间
     */
    @Field("OperateTime")
    private LocalDateTime operateTime;

    /**
     * 角色快照
     */
    @Field("Snapshot")
    private RoleVersionSnapshot snapshot;
}
