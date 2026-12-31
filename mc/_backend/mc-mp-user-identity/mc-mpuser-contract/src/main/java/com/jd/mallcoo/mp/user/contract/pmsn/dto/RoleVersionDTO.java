package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 角色变更记录，用于变更记录列表展示
 *
 * @Date: 2026/10/08
 */
@Data
public class RoleVersionDTO {

    /**
     * 变更记录id
     */
    private long id;

    /**
     * 角色id
     */
    private long roleId;

    /**
     * 版本号
     */
    private int version;

    /**
     * 是否为角色当前版本，true 时前端展示“当前版本”且不可操作
     */
    private boolean current;

    /**
     * 是否为虚拟版本（存量角色尚未产生任何变更记录时，由当前角色实时构建，未落库）
     */
    private boolean virtual;

    /**
     * 是否为存量角色补录的基线版本
     */
    private boolean baseline;

    /**
     * 变更动作：1-创建了角色，2-编辑了角色，3-还原了角色
     */
    private Integer action;

    /**
     * 变更动作文案：创建了角色 / 编辑了角色 / 还原了角色
     */
    private String actionText;

    /**
     * 还原操作的来源版本号，仅还原记录有值
     */
    private Integer sourceVersion;

    /**
     * 操作人id
     */
    private long operatorId;

    /**
     * 操作人账号
     */
    private String operatorName;

    /**
     * 操作人真实姓名
     */
    private String operatorRealName;

    /**
     * 操作时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime operateTime;
}
