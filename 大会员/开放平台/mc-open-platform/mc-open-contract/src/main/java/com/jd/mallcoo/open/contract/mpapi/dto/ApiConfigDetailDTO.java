package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.contract.mpapi.pojo.CallbackParam;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.contract.mpapi.pojo.ReturnCode;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

@ApiModel
public class ApiConfigDetailDTO {

    @ApiModelProperty("主键ID")
    private Long id;

    @ApiModelProperty("业务ID")
    private Integer bizId;

    @ApiModelProperty("业务")
    private String bizName;

    @ApiModelProperty("使用属性 1：标准；2：定制")
    private Integer useType;

    @ApiModelProperty("接口名称")
    private String apiName;

    @ApiModelProperty("接口描述")
    private String Desc;

    @ApiModelProperty("内部接口地址")
    private String innerApiUrl;

    @ApiModelProperty("内部接口版本")
    private String innerApiVersion;

    @ApiModelProperty("外部请求地址")
    private String apiUrl;

    @ApiModelProperty("业务路径")
    private String bizPath;

    @ApiModelProperty("版本路径")
    private String versionPath;

    @ApiModelProperty("接口名路径")
    private String actPath;

    @ApiModelProperty("请求类型 1:Post;2:Get")
    private Integer requestType;

    @ApiModelProperty("参数类型 1:Json")
    private Integer paramType;

    @ApiModelProperty("数据格式")
    private String contentType;

    @ApiModelProperty("请求示例")
    private String requestStr;

    @ApiModelProperty("返回示例")
    private String returnStr;

    @ApiModelProperty("异常示例")
    private String exceptionStr;

    @ApiModelProperty("备注")
    private String remark;

    @ApiModelProperty("请求参数")
    private List<Param> requestParamsList;

    @ApiModelProperty("返回参数")
    private List<Param> responseParamsList;

    @ApiModelProperty("返回码")
    private List<ReturnCode> returnCodeList;

    @ApiModelProperty("超时时间")
    private Integer readTimeout;

    @ApiModelProperty("文档中心id")
    private Long docId;

    @ApiModelProperty("数据状态 0：待发布；1：预发布；2：已下架；3：已上线")
    private int status;

    @ApiModelProperty("热更新关联原始数据id")
    private Long refConfigID;

    @ApiModelProperty("接口来源：0内部接口，1魔方平台")
    private int source;
    @ApiModelProperty("方法")
    private String method;

    /**
     * 是否存在回调
     */
    @ApiModelProperty("是否存在回调")
    @JsonProperty("isNeedCallback")
    private boolean isNeedCallback;

    /**
     * 回调场景
     */
    @ApiModelProperty("回调场景")
    private String callbackDesc;

    /**
     * 回调消息体解密后示例
     */
    @ApiModelProperty("回调消息体解密后示例")
    private String decryptDesc;

    /**
     * 回调参数列表
     */
    @ApiModelProperty("回调参数列表")
    private List<CallbackParam> callbackParamList;


    public boolean isNeedCallback() {
        return isNeedCallback;
    }

    public void setNeedCallback(boolean needCallback) {
        isNeedCallback = needCallback;
    }

    public String getCallbackDesc() {
        return callbackDesc;
    }

    public void setCallbackDesc(String callbackDesc) {
        this.callbackDesc = callbackDesc;
    }

    public String getDecryptDesc() {
        return decryptDesc;
    }

    public void setDecryptDesc(String decryptDesc) {
        this.decryptDesc = decryptDesc;
    }

    public List<CallbackParam> getCallbackParamList() {
        return callbackParamList;
    }

    public void setCallbackParamList(List<CallbackParam> callbackParamList) {
        this.callbackParamList = callbackParamList;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBizId() {
        return bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public String getBizName() {
        return bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }

    public Integer getUseType() {
        return useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public String getInnerApiUrl() {
        return innerApiUrl;
    }

    public void setInnerApiUrl(String innerApiUrl) {
        this.innerApiUrl = innerApiUrl;
    }

    public String getInnerApiVersion() {
        return innerApiVersion;
    }

    public void setInnerApiVersion(String innerApiVersion) {
        this.innerApiVersion = innerApiVersion;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getBizPath() {
        return bizPath;
    }

    public void setBizPath(String bizPath) {
        this.bizPath = bizPath;
    }

    public String getVersionPath() {
        return versionPath;
    }

    public void setVersionPath(String versionPath) {
        this.versionPath = versionPath;
    }

    public String getActPath() {
        return actPath;
    }

    public void setActPath(String actPath) {
        this.actPath = actPath;
    }

    public Integer getRequestType() {
        return requestType;
    }

    public void setRequestType(Integer requestType) {
        this.requestType = requestType;
    }

    public Integer getParamType() {
        return paramType;
    }

    public void setParamType(Integer paramType) {
        this.paramType = paramType;
    }

    public String getContentType() {
        return contentType;
    }

    public void setContentType(String contentType) {
        this.contentType = contentType;
    }

    public String getRequestStr() {
        return requestStr;
    }

    public void setRequestStr(String requestStr) {
        this.requestStr = requestStr;
    }

    public String getReturnStr() {
        return returnStr;
    }

    public void setReturnStr(String returnStr) {
        this.returnStr = returnStr;
    }

    public String getExceptionStr() {
        return exceptionStr;
    }

    public void setExceptionStr(String exceptionStr) {
        this.exceptionStr = exceptionStr;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<Param> getRequestParamsList() {
        return requestParamsList;
    }

    public void setRequestParamsList(List<Param> requestParamsList) {
        this.requestParamsList = requestParamsList;
    }

    public List<Param> getResponseParamsList() {
        return responseParamsList;
    }

    public void setResponseParamsList(List<Param> responseParamsList) {
        this.responseParamsList = responseParamsList;
    }

    public List<ReturnCode> getReturnCodeList() {
        return returnCodeList;
    }

    public void setReturnCodeList(List<ReturnCode> returnCodeList) {
        this.returnCodeList = returnCodeList;
    }

    public Integer getReadTimeout() {
        return readTimeout;
    }

    public void setReadTimeout(Integer readTimeout) {
        this.readTimeout = readTimeout;
    }

    public Long getDocId() {
        return docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
    }
}
