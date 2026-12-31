package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 吾悦月租车申请单日志信息
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车申请单日志信息
 */
public class WYApplicationFormLogInfo extends BaseEntity {
    public WYApplicationFormLogInfo(){

    }
    public  WYApplicationFormLogInfo(String formId,String process,String userName,Long userId) {
        setFormId(formId);
        setProcess(process);
        setCreateTime(LocalDateTime.now());
        setUpdateTime(LocalDateTime.now());
        setCreator(userName);
        setUpdator(userName);
        setCreatorId(userId);
        setUpdatorId(userId);
        setIsDel(false);
    }
    /**
     * 申请单编号
     */
    @Field(value = "FormId")
    private String formId;

    /**
     * 订单流程
     */
    @Field(value = "Process")
    private String process;

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public String getProcess() {
        return process;
    }

    public void setProcess(String process) {
        this.process = process;
    }
}
