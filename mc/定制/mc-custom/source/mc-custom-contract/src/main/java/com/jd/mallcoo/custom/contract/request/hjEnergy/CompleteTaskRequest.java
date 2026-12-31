package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CompleteTaskRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "任务ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "任务形式：3：步行； 6：计时阅读；8：拍照上传；9：扫码打卡；10：绿色消费；11：签到; 12:自带杯；")
    private Integer taskForm;

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
    }

    @ApiModelProperty(value = "照片地址【拍照任务、自带杯、绿色消费任务必传】")
    private String imgUrl;

    @ApiModelProperty(value = "商户ID【绿色消费任务必填】")
    private long shopId;

    @ApiModelProperty(value = "打卡点ID【打卡任务必传】")
    private String pointId;

    @ApiModelProperty(value = "打卡点校验参数【打卡任务必传】")
    private long timeStamp;

    @ApiModelProperty(value = "页面ID【阅读任务必填】")
    private long pageId;

    @ApiModelProperty(value = "步数【步行任务必填】")
    private long stepNumber;

    //region 获取运动步数
    @ApiModelProperty(value = "小程序AppId",name = "AppId")
    @JsonProperty("AppId")
    private String appId;

    @ApiModelProperty(value = "包括敏感数据在内的完整用户信息的加密数据",name = "encryptedData")
    @JsonProperty("EncryptedData")
    private String encryptedData;

    @ApiModelProperty(value = "加密算法的初始向量",name = "IV")
    @JsonProperty("IV")
    private String iv;

    @ApiModelProperty(value = "解密code",name = "Code")
    @JsonProperty("Code")
    private String code;
    //endregion


    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getEncryptedData() {
        return encryptedData;
    }

    public void setEncryptedData(String encryptedData) {
        this.encryptedData = encryptedData;
    }

    public String getIv() {
        return iv;
    }

    public void setIv(String iv) {
        this.iv = iv;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getImgUrl() {
        return imgUrl;
    }

    public void setImgUrl(String imgUrl) {
        this.imgUrl = imgUrl;
    }

    public long getStepNumber() {
        return stepNumber;
    }

    public void setStepNumber(long stepNumber) {
        this.stepNumber = stepNumber;
    }

    public long getPageId() {
        return pageId;
    }

    public void setPageId(long pageId) {
        this.pageId = pageId;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    public long getTimeStamp() {
        return timeStamp;
    }

    public void setTimeStamp(long timeStamp) {
        this.timeStamp = timeStamp;
    }
}
