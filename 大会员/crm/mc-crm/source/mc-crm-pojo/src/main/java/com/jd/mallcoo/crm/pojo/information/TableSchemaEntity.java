package com.jd.mallcoo.crm.pojo.information;

import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableName;

@TableName("TABLE_SCHEMA")
public class TableSchemaEntity {
    @TableField("TABLE_NAME")
    private String tableName;
    @TableField("TABLE_COMMENT")
    private String tableComment;

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public String getTableComment() {
        return tableComment;
    }

    public void setTableComment(String tableComment) {
        this.tableComment = tableComment;
    }
}
