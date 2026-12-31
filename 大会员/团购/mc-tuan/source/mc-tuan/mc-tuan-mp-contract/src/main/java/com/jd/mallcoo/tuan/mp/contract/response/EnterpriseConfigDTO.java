package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

/**
 * 企业微信配置
 */
@Schema(description = "企业微信配置")
public class EnterpriseConfigDTO extends BaseDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "商场ID")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "渠道，微信传1")
    @JsonProperty("Channel")
    private Integer channel;

    @Schema(description = "主标题")
    @JsonProperty("MainTitle")
    private String mainTitle;

    @Schema(description = "副标题")
    @JsonProperty("SubTitle")
    private String subTitle;

    @Schema(description = "允许展示页面")
    @JsonProperty("AllowShowPages")
    private List<Integer> allowShowPages;

    @Schema(description = "企微二维码配置Id")
    @JsonProperty("BusinessConfigId")
    private long businessConfigId;

    @Schema(description = "业务编码")
    @JsonProperty("BusinessCode")
    private int businessCode;

    @Schema(description = "有效期类型")
    @JsonProperty("PeriodType")
    private Integer periodType;

    @Schema(description = "展示开始时间")
    @JsonProperty("ShowBeginTime")
    private LocalDateTime showBeginTime;

    @Schema(description = "展示结束时间")
    @JsonProperty("ShowEndTime")
    private LocalDateTime showEndTime;

    @Schema(description = "商品参与类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "版本号")
    @JsonProperty("Version")
    private int version;

    @JsonProperty("Extended")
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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}