package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-20
 */
public class ArticleRecordRequest extends BaseMallIDRequest {
    /**
     * 帖子ID
     */
    @JsonProperty(value = "ArticleId")
    @ApiModelProperty(name = "ArticleId",value = "帖子ID")
    private long articleId;
    /**
     * 类型
     * 1：添加
     * 2：取消
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(name = "Type",value = "类型（1：添加；2：取消）")
    private int type;

    /**
     * 业务类型
     * 1：点赞
     * 2：收藏
     * 3:分享
     * 4:阅读
     */
    @JsonProperty(value = "BusinessType")
    @ApiModelProperty(name = "BusinessType",value = "类型（ 1：点赞；2：收藏;3:分享）")
    private int businessType;

    /**
     * 业务类型名称
     * 1：点赞
     * 2：收藏
     * 3:分享
     * 4:阅读
     */
    @JsonProperty(value = "BusinessTypeStr")
    @ApiModelProperty(name = "BusinessTypeStr",value = "类型（ 1：点赞；2：收藏;3:分享;4:阅读）")
    private String businessTypeStr;

    public int getBusinessType() {
        return businessType;
    }

    public void setBusinessType(int businessType) {
        this.businessType = businessType;
    }

    public String getBusinessTypeStr() {
        switch (this.businessType){
            case  1:
                return  "点赞";
            case 2:
                return  "收藏";
            case 3:
                return  "分享";
            case 4:
                return  "阅读";
            default:
                return "";
        }
    }

    public long getArticleId() {
        return articleId;
    }

    public void setArticleId(long articleId) {
        this.articleId = articleId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
