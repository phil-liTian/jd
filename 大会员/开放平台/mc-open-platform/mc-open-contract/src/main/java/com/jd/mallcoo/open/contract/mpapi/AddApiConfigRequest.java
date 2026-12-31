package com.jd.mallcoo.open.contract.mpapi;

import com.jd.mallcoo.open.contract.mpapi.pojo.CallbackParam;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.contract.mpapi.pojo.ReturnCode;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;


@ApiModel
public class AddApiConfigRequest {

    @ApiModelProperty("业务ID")
    @NotNull(message = "业务ID不能为空")
    private Integer bizId;

    @ApiModelProperty("业务")
    @NotNull(message = "业务名称不能为空")
    private String bizName;

    @ApiModelProperty("使用属性 1：标准；2：定制")
    @NotNull(message = "使用属性不能为空")
    private Integer useType;

    @ApiModelProperty("接口名称")
    @NotNull(message = "接口名称不能为空")
    private String apiName;

    @ApiModelProperty("接口描述")
    @NotNull(message = "接口描述不能为空")
    private String desc;

    @ApiModelProperty("内部接口地址")
    @NotNull(message = "内部接口不能为空")
    private String innerApiUrl;

    @ApiModelProperty("内部接口版本")
    @NotNull(message = "内部接口版本不能为空")
    private String innerApiVersion;

    @ApiModelProperty("超时时间")
    @NotNull(message = "超时时间不能为空")
    private Integer readTimeout;

    @ApiModelProperty("外部请求地址")
    @NotNull(message = "外部请求地址不能为空")
    private String apiUrl;

    @ApiModelProperty("业务路径")
    @NotNull(message = "业务路径不能为空")
    private String bizPath;

    @ApiModelProperty("版本路径")
    private String versionPath="V1";

    @ApiModelProperty("接口名路径")
    private String actPath;

    @ApiModelProperty("请求类型 1:Post;2:Get")
    @NotNull(message = "请求类型不能为空")
    private Integer requestType;

    @ApiModelProperty("参数类型 1:Json")
    @NotNull(message = "参数类型不能为空")
    private Integer paramType;

    @ApiModelProperty("应用来源 0 内部接口 1魔方接口")
    private  Integer source;


    @ApiModelProperty("方法名称")
    private  String method;

    @ApiModelProperty("数据格式")
    @NotNull(message = "数据格式不能为空")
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

    @ApiModelProperty("热更新关联原始数据id")
    private Long refConfigID;

    @ApiModelProperty("是否从json文件导入 1-是")
    private Integer importFromJson;
    /**
     * 是否存在回调
     */
    @ApiModelProperty("是否存在回调")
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
    public Integer getSource() {
        return source;
    }

    public void setSource(Integer source) {
        this.source = source;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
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
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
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

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
    }

    public Integer getImportFromJson() {
        return importFromJson;
    }

    public void setImportFromJson(Integer importFromJson) {
        this.importFromJson = importFromJson;
    }

    public boolean getIsNeedCallback() {
        return this.isNeedCallback;
    }

    public void setIsNeedCallback(boolean needCallback) {
        this.isNeedCallback = needCallback;
    }

    public String getCallbackDesc() {
        return this.callbackDesc;
    }

    public void setCallbackDesc(String callbackDesc) {
        this.callbackDesc = callbackDesc;
    }

    public String getDecryptDesc() {
        return this.decryptDesc;
    }

    public void setDecryptDesc(String decryptDesc) {
        this.decryptDesc = decryptDesc;
    }

    public List<CallbackParam> getCallbackParamList() {
        return this.callbackParamList;
    }

    public void setCallbackParamList(List<CallbackParam> callbackParamList) {
        this.callbackParamList = callbackParamList;
    }
}
