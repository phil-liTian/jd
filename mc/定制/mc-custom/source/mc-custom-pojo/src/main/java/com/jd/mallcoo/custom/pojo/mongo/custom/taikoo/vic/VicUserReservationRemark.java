package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * 用户预约备注信息表
 * 用于存储该用户的所有预约备注
 */
@Document(collection = "VicUserReservationRemark")
public class VicUserReservationRemark extends BaseMallIdEntity {

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 预约ID
     */
    private long reservationId;

    /**
     * 预约类型 (1:临时预约, 2:提前预约, 3:免费下午茶)
     */
    private Integer reservationType;

    /**
     * 备注内容
     */
    private String remarkContent;

    /**
     * 备注类型 (1:用户备注, 2:客服台备注)
     */
    private Integer remarkType=2;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public long getReservationId() {
        return reservationId;
    }

    public void setReservationId(long reservationId) {
        this.reservationId = reservationId;
    }

    public Integer getReservationType() {
        return reservationType;
    }

    public void setReservationType(Integer reservationType) {
        this.reservationType = reservationType;
    }

    public String getRemarkContent() {
        return remarkContent;
    }

    public void setRemarkContent(String remarkContent) {
        this.remarkContent = remarkContent;
    }

    public Integer getRemarkType() {
        return remarkType;
    }

    public void setRemarkType(Integer remarkType) {
        this.remarkType = remarkType;
    }
}