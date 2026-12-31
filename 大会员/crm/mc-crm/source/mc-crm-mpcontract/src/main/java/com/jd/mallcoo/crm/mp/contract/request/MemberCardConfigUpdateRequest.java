package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 更新会员等级参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-31
 */
@ApiModel("更新会员等级参数")
public class MemberCardConfigUpdateRequest {
    /**
     * 会员等级id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员等级id")
    private Long id;

    /**
     * 卡样名称
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "卡样名称")
    private String title;

    /**
     * 卡样类别代码
     */
    @Length(max = 20)
    @ApiModelProperty(value = "卡样类别代码")
    private String code;

    /**
     * 卡样等级
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "卡样等级")
    private Integer cardLevel;

    /**
     * 是否默认等级
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否默认等级，0-否，1-是", allowableValues = "0,1")
    private Integer isDefault;

    /**
     * 卡样图片地址
     */
    @ApiModelProperty(value = "卡样图片地址")
    private String photo;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getIsDefault() {
        return isDefault;
    }

    public void setIsDefault(Integer isDefault) {
        this.isDefault = isDefault;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }
}
