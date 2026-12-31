package com.jd.mallcoo.crm.pojo.information;

import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableName;

@TableName("COLUMNS")
public class ColumnConfigEntity {
    @TableField("COLUMN_NAME")
    public String columnName;// 列名
    @TableField("ORDINAL_POSITION")
    public int ordinalPosition;
    @TableField("DATA_TYPE")
    public String dataType; // 类型
    @TableField("CHARACTER_MAXIMUM_LENGTH")
    public String maxLength;
    @TableField("COLUMN_COMMENT")
    public String comment;
    @TableField("COLUMN_KEY")
    public String columnKey;

    public ColumnConfigEntity() {

    }
}

