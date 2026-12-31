package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.AutoListenerProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 绿色用户
 * @author liuxiaoqing45
 * @date 2022-08-02
 */
@Document(collection = "GreenUser")
public class GreenUser extends AutoListenerProperty {
     /**
      * 主键
      */
     @Id
     @AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
     private long id;
     /**
      * 集团ID
      */
     @Field(value = "GroupId")
     private Long groupId;
     //region 底层数据
     /**
      * 加入的时候的商场
      */
     @Field(value = "MallID")
     private long mallId;
     /**
      * 商场名称
      */
     @Field(value = "MallName")
     private String mallName;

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
     //region 用户信息
     /**
      * 用户ID
      */
     @Field(value = "UserId")
     private long userId;
     /**
      * 头像
      */
     @Field("Avatar")
     private String avatar;
     /**
      * 用户昵称
      */
     @Field(value = "NickName")
     private String nickName;
     /**
      * 更新用户信息
      */
     @Field(value = "UpdateUserInfoTime")
     private LocalDateTime updateUserInfoTime;

     /**
      * 手机号
      */
     @Field(value = "Mobile")
     private  String mobile;

     /**
      * 会员卡号
      */
     @Field(value = "CardNo")
     private  String cardNo;
     //endregion
     /**
      * 总积分
      */
     @Field(value = "Integral")
     private long integral;
     /**
      * 可用积分
      */
     @Field(value = "UsableIntegral")
     private long usableIntegral;
     /**
      * 证书
      */
     @Field(value = "Certificate")
     private long certificate;
     /**
      * 贡献积分
      */
     @Field(value = "DonateIntegral")
     private long donateIntegral;

     public String getMallName() {
          return mallName;
     }

     public void setMallName(String mallName) {
          this.mallName = mallName;
     }

     public String getMobile() {
          return mobile;
     }

     public void setMobile(String mobile) {
          this.mobile = mobile;
     }

     public String getCardNo() {
          return cardNo;
     }

     public void setCardNo(String cardNo) {
          this.cardNo = cardNo;
     }

     public LocalDateTime getUpdateUserInfoTime() {
          return updateUserInfoTime;
     }

     public void setUpdateUserInfoTime(LocalDateTime updateUserInfoTime) {
          this.updateUserInfoTime = updateUserInfoTime;
     }

     public GreenUser(long mallId, long userId) {
          this.mallId = mallId;
          this.userId = userId;
     }

     public GreenUser(long mallId, long userId, String avatar, String nickName) {
          this.mallId = mallId;
          this.userId = userId;
          this.avatar = avatar;
          this.nickName = nickName;
     }

     public GreenUser() {
     }
     public String getNickName() {
          return nickName;
     }

     public void setNickName(String nickName) {
          this.nickName = nickName;
     }

     public long getDonateIntegral() {
          return donateIntegral;
     }

     public void setDonateIntegral(long donateIntegral) {
          this.donateIntegral = donateIntegral;
     }

     public long getCertificate() {
          return certificate;
     }

     public void setCertificate(long certificate) {
          this.certificate = certificate;
     }

     public Long getGroupId() {
          return groupId;
     }

     public void setGroupId(Long groupId) {
          this.groupId = groupId;
     }

     public long getUserId() {
          return userId;
     }

     public void setUserId(long userId) {
          this.userId = userId;
     }

     public long getMallId() {
          return mallId;
     }

     public void setMallId(long mallId) {
          this.mallId = mallId;
     }

     public long getIntegral() {
          return integral;
     }

     public void setIntegral(long integral) {
          this.integral = integral;
     }

     public long getUsableIntegral() {
          return usableIntegral;
     }

     public void setUsableIntegral(long usableIntegral) {
          this.usableIntegral = usableIntegral;
     }

     public String getAvatar() {
          return avatar;
     }

     public void setAvatar(String avatar) {
          this.avatar = avatar;
     }
     public long getId() {
          return id;
     }

     public void setId(long id) {
          this.id = id;
     }

     public Boolean getDel() {
          return isDel;
     }

     public void setDel(Boolean del) {
          isDel = del;
     }

     public LocalDateTime getCreateTime() {
          return createTime;
     }

     public void setCreateTime(LocalDateTime createTime) {
          this.createTime = createTime;
     }

     public LocalDateTime getUpdateTime() {
          return updateTime;
     }

     public void setUpdateTime(LocalDateTime updateTime) {
          this.updateTime = updateTime;
     }


     public Boolean getIsDel() {
          return isDel;
     }

     public void setIsDel(Boolean isDel) {
          this.isDel = isDel;
     }
}
