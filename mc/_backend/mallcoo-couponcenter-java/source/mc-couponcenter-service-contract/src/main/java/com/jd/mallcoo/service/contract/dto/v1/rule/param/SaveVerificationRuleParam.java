package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 保存券模板中推送的核销商户信息 入参
 */
@ApiModel("保存券模板中推送的核销商户信息 入参")
public class SaveVerificationRuleParam {

    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    @ApiModelProperty(value = "券模板的模板ID", required = true)
    private long PlatformID;

    @ApiModelProperty(value = "适用商场", required = true)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "核销商户", required = true)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "是否全部变更（true：全部变更，false：以后新发出去的券变更）", required = true)
    private boolean IsApplyToAll;

    @ApiModelProperty(value = "券平台类别", required = true)
    private int PlatformType;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getPlatformID() {
        return PlatformID;
    }

    public void setPlatformID(long PlatformID) {
        this.PlatformID = PlatformID;
    }

    public List<JoinMallDto> getJoinMallList() {
        return JoinMallList;
    }

    public void setJoinMallList(List<JoinMallDto> JoinMallList) {
        this.JoinMallList = JoinMallList;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> JoinShopList) {
        this.JoinShopList = JoinShopList;
    }

    public boolean getIsApplyToAll() {
        return IsApplyToAll;
    }

    public void setIsApplyToAll(boolean IsApplyToAll) {
        this.IsApplyToAll = IsApplyToAll;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }
}
