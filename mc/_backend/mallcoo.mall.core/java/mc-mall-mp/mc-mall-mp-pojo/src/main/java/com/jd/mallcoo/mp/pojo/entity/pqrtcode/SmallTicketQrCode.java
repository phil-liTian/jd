package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import com.jd.mallcoo.mp.pojo.entity.mall.JumpContent;

import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 小票二维码
 */
@Document(collection = "SmallTicketQrCode")
public class SmallTicketQrCode implements IAutoIncr<Long> {

    /**
     * 小票二维码ID
     */
    public static final String STQCID = "STQCID";

    /**
     * 小票二维码ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 场景名称
     */
    @Field("Name")
    private String name;

    /**
     * 投放点类型
     */
    @Field("DPType")
    private Integer dpType;

    /**
     * 失效时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 回复消息类型,兼容老数据【MessageType=0时 也当作是图文消息】，默认当作图文消息使用【1、图文消息；2、小程序卡片；3、小程序文本消息；】
     */
    @Field("MessageType")
    private Integer messageType;

    /**
     * 跳转小程序
     */
    @Field("JumpApplet")
    private String jumpApplet;

    /**
     * appId【第三方小程序时使用】
     */
    @Field("ThirdAppID")
    private String thirdAppID;

    /**
     * 回复标题
     */
    @Field("ReplyTitle")
    private String replyTitle;

    /**
     * 回复摘要
     */
    @Field("ReplyDesc")
    private String replyDesc;

    /**
     * 回复封面
     */
    @Field("ReplyImg")
    private String replyImg;

    /**
     * 跳转类型
     */
    @Field("JumpType")
    private Integer jumpType;

    /**
     * 第三方ID(暂时券与抽奖用到)
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称
     */
    @Field("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 游戏类型
     */
    @Field("ThirdPartyTypeID")
    private Integer thirdPartyTypeID;

    /**
     * 游戏抽奖地址
     */
    @Field("ThirdPartyUrl")
    private String thirdPartyUrl;

    /**
     * 卡券类型（选择券时用到）
     */
    @Field("CardType")
    private Integer cardType;

    /**
     * 跳转链接[对应跳转类型：外部链接]
     */
    @Field("JumpLink")
    private String jumpLink;

    /**
     * 积分[对应跳转类型：积分领取页面]
     */
    @Field("Points")
    private Integer points;

    /**
     * 跳转内容[对应跳转类型：优惠、活动]
     */
    @Field("JumpContent")
    private JumpContent jumpContent;

    /**
     * 小票模板ID
     */
    @Field("STTID")
    private Long smallTicketTemplateID;

    /**
     * 纸张模板ID
     */
    @Field("PTID")
    private Long paperTemplateID;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long putInCouponManageID;

    /**
     * 投放库存总数(投放可用库存从投放表查询)
     */
    @Field("StoreCount")
    private Integer storeCount;

    /**
     * 每人最多领取OR每人抽奖次数
     */
    @Field("EPCount")
    private Integer epCount;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 状态
     */
    @Field("State")
    private Integer state;

    /**
     * 模板内容
     */
    @Field("TemplateContent")
    private TemplateContent templateContent;

    /**
     * 默认构造函数
     */
    public SmallTicketQrCode() {
        this.state = 1; // State.Normal
        this.createTime = LocalDateTime.now();
        this.jumpContent = new JumpContent();
        this.templateContent = new TemplateContent();
    }

    // Getters and Setters
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getDpType() {
        return dpType;
    }

    public void setDpType(Integer dpType) {
        this.dpType = dpType;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getMessageType() {
        return messageType;
    }

    public void setMessageType(Integer messageType) {
        this.messageType = messageType;
    }

    public String getJumpApplet() {
        return jumpApplet;
    }

    public void setJumpApplet(String jumpApplet) {
        this.jumpApplet = jumpApplet;
    }

    public String getThirdAppID() {
        return thirdAppID;
    }

    public void setThirdAppID(String thirdAppID) {
        this.thirdAppID = thirdAppID;
    }

    public String getReplyTitle() {
        return replyTitle;
    }

    public void setReplyTitle(String replyTitle) {
        this.replyTitle = replyTitle;
    }

    public String getReplyDesc() {
        return replyDesc;
    }

    public void setReplyDesc(String replyDesc) {
        this.replyDesc = replyDesc;
    }

    public String getReplyImg() {
        return replyImg;
    }

    public void setReplyImg(String replyImg) {
        this.replyImg = replyImg;
    }

    public Integer getJumpType() {
        return jumpType;
    }

    public void setJumpType(Integer jumpType) {
        this.jumpType = jumpType;
    }

    public String getThirdPartyID() {
        return thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public Integer getThirdPartyTypeID() {
        return thirdPartyTypeID;
    }

    public void setThirdPartyTypeID(Integer thirdPartyTypeID) {
        this.thirdPartyTypeID = thirdPartyTypeID;
    }

    public String getThirdPartyUrl() {
        return thirdPartyUrl;
    }

    public void setThirdPartyUrl(String thirdPartyUrl) {
        this.thirdPartyUrl = thirdPartyUrl;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public String getJumpLink() {
        return jumpLink;
    }

    public void setJumpLink(String jumpLink) {
        this.jumpLink = jumpLink;
    }

    public Integer getPoints() {
        return points;
    }

    public void setPoints(Integer points) {
        this.points = points;
    }

    public JumpContent getJumpContent() {
        return jumpContent;
    }

    public void setJumpContent(JumpContent jumpContent) {
        this.jumpContent = jumpContent;
    }

    public Long getSmallTicketTemplateID() {
        return smallTicketTemplateID;
    }

    public void setSmallTicketTemplateID(Long smallTicketTemplateID) {
        this.smallTicketTemplateID = smallTicketTemplateID;
    }

    public Long getPaperTemplateID() {
        return paperTemplateID;
    }

    public void setPaperTemplateID(Long paperTemplateID) {
        this.paperTemplateID = paperTemplateID;
    }

    public Long getPutInCouponManageID() {
        return putInCouponManageID;
    }

    public void setPutInCouponManageID(Long putInCouponManageID) {
        this.putInCouponManageID = putInCouponManageID;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getEpCount() {
        return epCount;
    }

    public void setEpCount(Integer epCount) {
        this.epCount = epCount;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public TemplateContent getTemplateContent() {
        return templateContent;
    }

    public void setTemplateContent(TemplateContent templateContent) {
        this.templateContent = templateContent;
    }
}
