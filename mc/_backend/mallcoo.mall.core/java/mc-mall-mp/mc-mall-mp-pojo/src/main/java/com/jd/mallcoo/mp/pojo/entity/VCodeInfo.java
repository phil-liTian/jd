package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 验证码信息
 */
@Data
@Document(collection = "VCodeInfo")
public class VCodeInfo implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;
    


    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 手机号或GUID
     */
    @Field("KeyWord")
    private String keyWord;

    /**
     * 验证码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 类型，短信：1,图形：2
     */
    @Field("Type")
    private Integer type;

    /**
     * 场景：注册，登录，找回密码等等
     */
    @Field("Scene")
    private Integer scene;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 过期时间
     */
    @Field("ExpiredTime")
    private LocalDateTime expiredTime;

    /**
     * 尝试次数
     */
    @Field("TryCount")
    private Integer tryCount;

    /**
     * 是否已验证
     */
    @Field("IsVerified")
    private Boolean isVerified;

    /**
     * 发送结果
     */
    @Field("Result")
    private Boolean result;

    public VCodeInfo() {
        this.createTime = LocalDateTime.now();
        this.expiredTime = LocalDateTime.now().plusMinutes(30);
        this.result = true;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getKeyWord() {
        return keyWord;
    }

    public void setKeyWord(String keyWord) {
        this.keyWord = keyWord;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getScene() {
        return scene;
    }

    public void setScene(Integer scene) {
        this.scene = scene;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getExpiredTime() {
        return expiredTime;
    }

    public void setExpiredTime(LocalDateTime expiredTime) {
        this.expiredTime = expiredTime;
    }

    public Integer getTryCount() {
        return tryCount;
    }

    public void setTryCount(Integer tryCount) {
        this.tryCount = tryCount;
    }

    public Boolean getIsVerified() {
        return isVerified;
    }

    public void setIsVerified(Boolean isVerified) {
        this.isVerified = isVerified;
    }

    public Boolean getResult() {
        return result;
    }

    public void setResult(Boolean result) {
        this.result = result;
    }
}
