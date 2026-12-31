package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参基础类
 */
@ApiModel("我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参基础类")
public class GetMyCouponListBaseParam {
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "查询类别【选填】1：可用券（与券包\"可用券\"列表一致），2：当前有效券（此时此刻该用户可以使用的券），3：历史券（不可用的券，已过期、已使用、已作废、已删除等），4：更早历史券（更新时间在一年以前的历史券）注：若此类别有值，则所有选填的查询条件，全部基于此类别下做查询", required = false)
    private int SearchType;

    @ApiModelProperty(value = "券模板ID集合【选填，不传默认查所有类别】", required = false)
    private List<Long> CVRIDList;

    @ApiModelProperty(value = "券类别集合【选填，不传默认查所有类别】（枚举类型: CardVoucherType）", required = false)
    private List<Integer> CouponTypeList;

    @ApiModelProperty(value = "券过期开始时间【选填】", required = false)
    private LocalDateTime OverdueTimeBegin;

    @ApiModelProperty(value = "券过期结束时间【选填】", required = false)
    private LocalDateTime OverdueTimeEnd;

    @ApiModelProperty(value = "券使用状态【选填】（枚举类型: UseCouponState）", required = false)
    private Integer UseState;

    @ApiModelProperty(value = "投放ID集合【选填】", required = false)
    private List<Long> PICMIDList;

    @ApiModelProperty(value = "一级渠道ID集合【选填】", required = false)
    private List<String> ThirdPartyIDList;

    @ApiModelProperty(value = "二级渠道ID集合【选填】", required = false)
    private List<String> ThirdPartyItemIDList;

    @ApiModelProperty(value = "三级渠道ID集合【选填】", required = false)
    private List<String> BusinessIDList;

    @ApiModelProperty(value = "业务来源【选填（当“SearchType = 2”时，才会使用此列查询数据，筛选能被当前业务来源核销的券）】（枚举类型: CouponChangeChannelV2）", required = false)
    private Integer ChangeChannel;

    @ApiModelProperty(value = "核销方【选填】【当“SearchType = 2”时，才会使用此列查询数据】（枚举类型: VerificationType）", required = false)
    private Integer Verification;

    @ApiModelProperty(value = "可核销商户ID集合【选填，当Verification为ShopVerification时，此列才有效】【当“SearchType = 2”时，才会使用此列查询数据】", required = false)
    private List<Long> JoinShopIDList;

    @ApiModelProperty(value = "券平台集合【选填，指定要显示哪些平台的券，如果不填，则表示全平台】（枚举类型: PlatformType）", required = false)
    private List<Integer> PlatformTypeList;

    @ApiModelProperty(value = "券码集合【选填、此列有值时，建议其它选填列都别传入】", required = false)
    private List<String> VCodeList;

    @ApiModelProperty(value = "是否第三方券（true：第三方券，false：非第三方券）", required = false)
    private Boolean IsThirdVCode;

    @ApiModelProperty(value = "关键字（模糊搜索，支持券名称或者适用商户名称）", required = false)
    private String Keyword;

    @ApiModelProperty(value = "根据券领取时间排序（1|正序，2|倒序）", required = false)
    private int ReceiveTimeSort;

    @ApiModelProperty(value = "根据券过期时间排序（1|正序，2|倒序）", required = false)
    private int OverdueTimeSort;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public int getSearchType() {
        return SearchType;
    }

    public void setSearchType(int SearchType) {
        this.SearchType = SearchType;
    }

    public List<Long> getCVRIDList() {
        return CVRIDList;
    }

    public void setCVRIDList(List<Long> CVRIDList) {
        this.CVRIDList = CVRIDList;
    }

    public List<Integer> getCouponTypeList() {
        return CouponTypeList;
    }

    public void setCouponTypeList(List<Integer> CouponTypeList) {
        this.CouponTypeList = CouponTypeList;
    }

    public LocalDateTime getOverdueTimeBegin() {
        return OverdueTimeBegin;
    }

    public void setOverdueTimeBegin(LocalDateTime OverdueTimeBegin) {
        this.OverdueTimeBegin = OverdueTimeBegin;
    }

    public LocalDateTime getOverdueTimeEnd() {
        return OverdueTimeEnd;
    }

    public void setOverdueTimeEnd(LocalDateTime OverdueTimeEnd) {
        this.OverdueTimeEnd = OverdueTimeEnd;
    }

    public Integer getUseState() {
        return UseState;
    }

    public void setUseState(Integer UseState) {
        this.UseState = UseState;
    }

    public List<Long> getPICMIDList() {
        return PICMIDList;
    }

    public void setPICMIDList(List<Long> PICMIDList) {
        this.PICMIDList = PICMIDList;
    }

    public List<String> getThirdPartyIDList() {
        return ThirdPartyIDList;
    }

    public void setThirdPartyIDList(List<String> ThirdPartyIDList) {
        this.ThirdPartyIDList = ThirdPartyIDList;
    }

    public List<String> getThirdPartyItemIDList() {
        return ThirdPartyItemIDList;
    }

    public void setThirdPartyItemIDList(List<String> ThirdPartyItemIDList) {
        this.ThirdPartyItemIDList = ThirdPartyItemIDList;
    }

    public List<String> getBusinessIDList() {
        return BusinessIDList;
    }

    public void setBusinessIDList(List<String> BusinessIDList) {
        this.BusinessIDList = BusinessIDList;
    }

    public Integer getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(Integer ChangeChannel) {
        this.ChangeChannel = ChangeChannel;
    }

    public Integer getVerification() {
        return Verification;
    }

    public void setVerification(Integer Verification) {
        this.Verification = Verification;
    }

    public List<Long> getJoinShopIDList() {
        return JoinShopIDList;
    }

    public void setJoinShopIDList(List<Long> JoinShopIDList) {
        this.JoinShopIDList = JoinShopIDList;
    }

    public List<Integer> getPlatformTypeList() {
        return PlatformTypeList;
    }

    public void setPlatformTypeList(List<Integer> PlatformTypeList) {
        this.PlatformTypeList = PlatformTypeList;
    }

    public List<String> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<String> VCodeList) {
        this.VCodeList = VCodeList;
    }

    public Boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(Boolean IsThirdVCode) {
        this.IsThirdVCode = IsThirdVCode;
    }

    public String getKeyword() {
        return Keyword;
    }

    public void setKeyword(String Keyword) {
        this.Keyword = Keyword;
    }

    public int getReceiveTimeSort() {
        return ReceiveTimeSort;
    }

    public void setReceiveTimeSort(int ReceiveTimeSort) {
        this.ReceiveTimeSort = ReceiveTimeSort;
    }

    public int getOverdueTimeSort() {
        return OverdueTimeSort;
    }

    public void setOverdueTimeSort(int OverdueTimeSort) {
        this.OverdueTimeSort = OverdueTimeSort;
    }
}
