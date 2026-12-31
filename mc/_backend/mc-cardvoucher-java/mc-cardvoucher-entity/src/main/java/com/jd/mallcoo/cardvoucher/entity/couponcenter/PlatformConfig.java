package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.baomidou.mybatisplus.extension.handlers.JacksonTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import lombok.Data;

import java.util.List;

/**
 * 券模块支持能力配置
 */
@Data
@TableName(value = "PlatformConfig", autoResultMap = true)
public class PlatformConfig {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 券平台类别
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 标准类型
     */
    @TableField("StandardType")
    private int standardType;

    /**
     * 支持的商场ID集合【仅定制台有值】
     */
    @Deprecated
    @TableField(value = "MallIDList", exist = false)
    private List<Long> mallIDList;

    /**
     * 组织架构节点ID集合
     */
    @TableField(value = "NodeIDList", typeHandler = LongListTypeHandler.class)
    private List<Long> nodeIDList;

    /**
     * 支持的能力集合
     * 注：原C#中为List<SupportAbility>类型，SupportAbility为枚举类型
     */
    @TableField(value = "IncludeSupportList", typeHandler = JacksonTypeHandler.class)
    private List<Integer> includeSupportList;

}