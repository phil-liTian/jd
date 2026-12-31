package com.jd.paas.custom.pojo.mongo.page;

import com.jd.paas.custom.pojo.mongo.base.AutoIncId;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 简单日志记录
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
@Data
public class OperateLog extends AutoIncId {

    @Field("MallID")
    public Long mallid;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 是否删除
     */
    @Field(value = "IsDel")
    private Boolean isDel;

    public OperateLog(){

    }
    public OperateLog(long operatorId,String operatorName,LocalDateTime operatorTime,String remarks){
        this.setOperatorID(operatorId);
        this.setOperatorName(operatorName);
        this.setOperatorTime(operatorTime);
        this.setRemarks(remarks);
    }
    /**
     * 操作人ID
     */
    @Field(value = "OperatorID")
    private long operatorID ;
    /**
     * 操作人名称
     */
    @Field(value = "OperatorName")
    private String operatorName;
    /**
     * 操作时间
     */
    @Field(value = "OperatorTime")
    private LocalDateTime operatorTime;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private  String remarks;
}
