package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 新增开放平台配置参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-01
 */
@ApiModel("新增开放平台配置参数")
public class OpenConfigInsertRequest {
    /**
     * 集团id
     */
    @Min(1)
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 项目id
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * appId
     */
    @NotBlank
    @Length(max = 50)
    @ApiModelProperty(value = "appId，不超过50个字符")
    private String appId;
    /**
     * 公钥
     */
    @NotBlank
    @Length(max = 50)
    @ApiModelProperty(value = "公钥，不超过50个字符")
    private String publicKey;
    /**
     * 私钥
     */
    @NotBlank
    @Length(max = 50)
    @ApiModelProperty(value = "私钥，不超过50个字符")
    private String privateKey;
    /**
     * apiUrl
     */
    @Length(max = 50)
    @ApiModelProperty(value = "apiUrl，不超过50个字符")
    private String apiUrl;
    /**
     * 描述
     */
    @Length(max = 150)
    @ApiModelProperty(value = "描述，不超过150个字符")
    private String desc;
    /**
     * 平台类型
     */
    @NotNull
    @InList(value = {1})
    @ApiModelProperty(value = "平台类型，1-猫酷")
    private Integer platformType;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }
}
