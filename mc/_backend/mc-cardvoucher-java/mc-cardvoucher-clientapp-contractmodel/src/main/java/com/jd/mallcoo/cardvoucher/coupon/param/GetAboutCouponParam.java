package com.jd.mallcoo.cardvoucher.coupon.param;


import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 我的券包列表查询（getAboutCoupon 专用） 入参
 */
@Tag(name = "我的券包列表查询（getAboutCoupon 专用） 入参")
public class GetAboutCouponParam extends LappBaseParam {

    private static final long serialVersionUID = 1L;

    @Schema(description = "用户ID【必填】", required = true)
    private long UserID;

    @Schema(description = "查询类别【选填】1：可用券 2：当前有效券 3：历史券", required = false)
    private Integer SearchType;

    @Schema(description = "券模板ID集合【选填，不传默认查所有类别】", required = false)
    private List<Long> CVRIDList;

    @Schema(description = "券类别集合【选填，不传默认查所有类别】", required = false)
    private List<Integer> CouponTypeList;

    @Schema(description = "券过期开始时间【选填】", required = false)
    private LocalDateTime OverdueTimeBegin;

    @Schema(description = "券过期结束时间【选填】", required = false)
    private LocalDateTime OverdueTimeEnd;

    @Schema(description = "券使用状态【选填】", required = false)
    private Integer UseState;

    @Schema(description = "券使用状态集合【选填】", required = false)
    private List<Integer> UseStateList;

    @Schema(description = "投放ID集合【选填】", required = false)
    private List<Long> PICMIDList;

    @Schema(description = "一级渠道ID集合【选填】", required = false)
    private List<String> ThirdPartyIDList;

    @Schema(description = "二级渠道ID集合【选填】", required = false)
    private List<String> ThirdPartyItemIDList;

    @Schema(description = "三级渠道ID集合【选填】", required = false)
    private List<String> BusinessIDList;

    @Schema(description = "业务来源【选填（当SearchType=2时，才会使用此列，筛选能被当前业务来源核销的券）】", required = false)
    private Integer ChangeChannel;

    @Schema(description = "核销方【选填】【当SearchType=2时，才会使用此列查询数据】", required = false)
    private Integer Verification;

    @Schema(description = "可核销商户ID集合【选填，当Verification为ShopVerification时，此列才有效】", required = false)
    private List<Long> JoinShopIDList;

    @Schema(description = "券平台集合【选填，指定要显示哪些平台的券，如果不填，则表示全平台】", required = false)
    private List<Integer> PlatformTypeList;

    @Schema(description = "券码集合【选填、此列有值时，建议其它选填列都别传入】", required = false)
    private List<String> VCodeList;

    @Schema(description = "是否第三方券（true：第三方券，false：非第三方券）", required = false)
    private Boolean IsThirdVCode;

    @Schema(description = "关键字（模糊搜索，支持券名称或者适用商户名称）", required = false)
    private String Keyword;

    @Schema(description = "根据券领取时间排序（1|正序，2|倒序）", required = false)
    private int ReceiveTimeSort;

    @Schema(description = "根据券过期时间排序（1|正序，2|倒序）", required = false)
    private int OverdueTimeSort;

    @Schema(description = "每页展示条数【必填，最多每页展示 200 条】", required = true)
    private int PageSize;

    @Schema(description = "当前页码【根据页码分页方式】【当PageType为2时必填】", required = false)
    private int PageIndex;

    @Schema(description = "当前页最小ID【根据ID分页方式】【当PageType为1时必填】[因为是倒序](首页则填写0)", required = false)
    private long MinID;

    @Schema(description = "分页方式（1：按照ID分页，2：按照页码分页）【必填】", required = true)
    private int PageType;

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public Integer getSearchType() {
        return SearchType;
    }

    public void setSearchType(Integer SearchType) {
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

    public List<Integer> getUseStateList() {
        return UseStateList;
    }

    public void setUseStateList(List<Integer> UseStateList) {
        this.UseStateList = UseStateList;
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

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int PageSize) {
        this.PageSize = PageSize;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int PageIndex) {
        this.PageIndex = PageIndex;
    }

    public long getMinID() {
        return MinID;
    }

    public void setMinID(long MinID) {
        this.MinID = MinID;
    }

    public int getPageType() {
        return PageType;
    }

    public void setPageType(int PageType) {
        this.PageType = PageType;
    }

    public GetAboutCouponParam() {
        this.PageSize = 20;
        this.MinID = 0;
    }
}
