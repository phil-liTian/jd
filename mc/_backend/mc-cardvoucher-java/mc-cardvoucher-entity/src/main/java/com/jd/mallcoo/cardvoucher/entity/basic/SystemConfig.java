package com.jd.mallcoo.cardvoucher.entity.basic;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

/**
 * 系统相关配置
 */
@Data
@TableName("SystemConfig")
public class SystemConfig {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 系统ID
     */
    @TableField("SystemID")
    private long systemID;

    /**
     * 配置Key
     */
    @TableField("ConfigKey")
    private String configKey;

    /**
     * 配置Value
     */
    @TableField("ConfigValue")
    private String configValue;
}