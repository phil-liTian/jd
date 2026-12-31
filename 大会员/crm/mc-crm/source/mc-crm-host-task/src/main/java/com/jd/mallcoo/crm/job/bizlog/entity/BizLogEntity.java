package com.jd.mallcoo.crm.job.bizlog.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "CrmBizLog")
public class BizLogEntity {

    public BizLogEntity() {

    }

    @Id
    public String ID;

    @Field("GroupId")
    public long GroupId;

    /**
     * 商场ID
     */
    @Field("ProjectId")
    public long ProjectId;

    /**
     * 商场名
     */
    @Field("ProjectName")
    public String ProjectName;

    /**
     * 业务类型名称
     */
    @Field("BizTypeName")
    public String BizTypeName;

    /**
     * 表名
     */
    @Field("TableName")
    public String TableName;

    /**
     * 表中文名
     */
    @Field("TableNameCN")
    public String TableNameCN;

    /**
     * 关联业务实体ID
     */
    @Field("BizRefID")
    public String BizRefID;

    @Field("JsonDoc")
    public String JsonDoc;
    /**
     * 根据业务反射 解析结果
     */
    @Field("Content")
    public String Content;

    /**
     * 操作人ID
     */
    @Field("OperatorID")
    public long OperatorID;

    /**
     * 操作人账号名称
     */
    @Field("Operator")
    public String Operator;
    /**
     * 操作时间
     */
    @Field("OperateTime")
    public LocalDateTime OperateTime;
    /**
     * 创建时间
     */
    @Field("CreateTime")
    public LocalDateTime CreateTime;

}
