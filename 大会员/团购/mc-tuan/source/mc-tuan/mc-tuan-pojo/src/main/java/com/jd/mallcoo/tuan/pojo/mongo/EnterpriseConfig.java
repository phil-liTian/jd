package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

/**
 * 企业微信配置
 */
@Document(collection = "EnterpriseConfig")
public class EnterpriseConfig extends IncBaseEntity {

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     *
     */
    @Field("MallId")
    private long mallId;

    /**
     * 渠道，微信传1
     */
    @Field("Channel")
    private Integer channel;

    /**
     * 主标题
     */
    @Field("MainTitle")
    private String mainTitle;

    /**
     * 副标题
     */
    @Field("SubTitle")
    private String subTitle;

    /**
     * 允许展示页面
     */
    @Field("AllowShowPages")
    private List<Integer> allowShowPages;

    /**
     * 企微二维码配置Id
     */
    @Field("BusinessConfigId")
    private long businessConfigId;

    /**
     * 业务编码
     */
    @Field("BusinessCode")
    private int businessCode;

    /**
     * 有效期类型
     */
    @Field("PeriodType")
    private Integer periodType;

    /**
     * 展示开始时间
     */
    @Field("ShowBeginTime")
    private LocalDateTime showBeginTime;

    /**
     * 展示结束时间
     */
    @Field("ShowEndTime")
    private LocalDateTime showEndTime;

    /**
     * 商品参与类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 版本号
     */
    @Field("Version")
    private int version;

    @Field("Extended")
    private Map<String, Object> extended;

    public Map<String, Object> getExtended() {
        return extended;
    }

    public void setExtended(Map<String, Object> extended) {
        this.extended = extended;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public String getMainTitle() {
        return mainTitle;
    }

    public void setMainTitle(String mainTitle) {
        this.mainTitle = mainTitle;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public List<Integer> getAllowShowPages() {
        return allowShowPages;
    }

    public void setAllowShowPages(List<Integer> allowShowPages) {
        this.allowShowPages = allowShowPages;
    }

    public long getBusinessConfigId() {
        return businessConfigId;
    }

    public void setBusinessConfigId(long businessConfigId) {
        this.businessConfigId = businessConfigId;
    }

    public int getBusinessCode() {
        return businessCode;
    }

    public void setBusinessCode(int businessCode) {
        this.businessCode = businessCode;
    }

    public Integer getPeriodType() {
        return periodType;
    }

    public void setPeriodType(Integer periodType) {
        this.periodType = periodType;
    }

    public LocalDateTime getShowBeginTime() {
        return showBeginTime;
    }

    public void setShowBeginTime(LocalDateTime showBeginTime) {
        this.showBeginTime = showBeginTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }
}