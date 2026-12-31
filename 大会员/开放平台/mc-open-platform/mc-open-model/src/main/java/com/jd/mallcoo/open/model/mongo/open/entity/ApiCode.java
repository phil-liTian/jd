package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "ApiCode")
public class ApiCode extends EntityBase {

    //  返回值
    @Field("Code")
    private String code;

    // 接口描述
    @Field("Desc")
    private String desc;

    // 内部返回值
    @Field("InnerCode")
    private String innerCode;

    // 是否是公共字段
    @Field("IsPublic")
    private boolean isPublic;

    // 关联配置表ID
    @Field("RefConfigID")
    private Long refConfigID;

    // 多次热编辑时，如果此字段为true，则可以删除或编辑，否则代表是原接口字段
    @Field("HotEdit")
    private Boolean hotEditFlag;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getInnerCode() {
        return innerCode;
    }

    public void setInnerCode(String innerCode) {
        this.innerCode = innerCode;
    }

    public boolean getIsPublic() {
        return isPublic;
    }

    public void setIsPublic(boolean aPublic) {
        isPublic = aPublic;
    }

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
    }

    public Boolean getHotEditFlag() {
        return hotEditFlag;
    }

    public void setHotEditFlag(Boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }
}
