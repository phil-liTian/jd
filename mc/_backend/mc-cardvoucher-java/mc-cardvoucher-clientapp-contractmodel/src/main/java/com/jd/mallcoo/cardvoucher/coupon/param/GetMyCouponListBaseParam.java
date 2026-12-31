package com.jd.mallcoo.cardvoucher.coupon.param;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参基础类
 */
public class GetMyCouponListBaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【已废弃，请使用NodeIDList】
     */
    @Deprecated
    private long MallID;

    /**
     * 组织架构节点ID集合【选填】
     */
    private List<Long> NodeIDList;

    /**
     * 用户ID【必填】
     */
    private long UserID;

    /**
     * 查询类别【选填】
     * 1：可用券（与券包"可用券"列表一致），
     * 2：当前有效券（此时此刻该用户可以使用的券），
     * 3：历史券（不可用的券，已过期、已使用、已作废、已删除等），
     * 注：若此类别有值，则所有选填的查询条件，全部基于此类别下做查询
     */
    private Integer SearchType;

    /**
     * 券模板ID集合【选填，不传默认查所有类别】
     */
    private List<Long> CVRIDList;

    /**
     * 券类别集合【选填，不传默认查所有类别】
     */
    private List<Integer> CouponTypeList;

    /**
     * 券过期开始时间【选填】
     */
    private LocalDateTime OverdueTimeBegin;

    /**
     * 券过期结束时间【选填】
     */
    private LocalDateTime OverdueTimeEnd;

    /**
     * 券使用状态【选填】
     */
    private Integer UseState;

    /**
     * 券使用状态集合【选填】
     */
    private List<Integer> UseStateList;

    /**
     * 投放ID集合【选填】
     */
    private List<Long> PICMIDList;

    /**
     * 一级渠道ID集合【选填】
     */
    private List<String> ThirdPartyIDList;

    /**
     * 二级渠道ID集合【选填】
     */
    private List<String> ThirdPartyItemIDList;

    /**
     * 三级渠道ID集合【选填】
     */
    private List<String> BusinessIDList;

    /**
     * 业务来源【选填（当"SearchType = 2"时，才会使用此列，筛选能被当前业务来源核销的券）】
     */
    private Integer ChangeChannel;

    /**
     * 核销方【选填】【当"SearchType = 2"时，才会使用此列查询数据】【已废弃】
     */
    @Deprecated
    private Integer Verification;

    /**
     * 可核销商户ID集合【选填，当Verification为ShopVerification时，此列才有效】【当"SearchType = 2"时，才会使用此列查询数据】【已废弃】
     */
    @Deprecated
    private List<Long> JoinShopIDList;

    /**
     * 券平台集合【选填，指定要显示哪些平台的券，如果不填，则表示全平台】
     */
    private List<Integer> PlatformTypeList;

    /**
     * 券码集合【选填、此列有值时，建议其它选填列都别传入】
     */
    private List<String> VCodeList;

    /**
     * 是否第三方券（true：第三方券，false：非第三方券）
     */
    private Boolean IsThirdVCode;

    /**
     * 关键字（模糊搜索，支持券名称或者适用商户名称）
     */
    private String Keyword;

    /**
     * 根据券领取时间排序（1|正序，2|倒序）
     */
    private int ReceiveTimeSort;

    /**
     * 根据券过期时间排序（1|正序，2|倒序）
     */
    private int OverdueTimeSort;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public List<Long> getNodeIDList() {
        return NodeIDList;
    }

    public void setNodeIDList(List<Long> nodeIDList) {
        NodeIDList = nodeIDList;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public Integer getSearchType() {
        return SearchType;
    }

    public void setSearchType(Integer searchType) {
        SearchType = searchType;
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

    public void setCouponTypeList(List<Integer> couponTypeList) {
        CouponTypeList = couponTypeList;
    }

    public LocalDateTime getOverdueTimeBegin() {
        return OverdueTimeBegin;
    }

    public void setOverdueTimeBegin(LocalDateTime overdueTimeBegin) {
        OverdueTimeBegin = overdueTimeBegin;
    }

    public LocalDateTime getOverdueTimeEnd() {
        return OverdueTimeEnd;
    }

    public void setOverdueTimeEnd(LocalDateTime overdueTimeEnd) {
        OverdueTimeEnd = overdueTimeEnd;
    }

    public Integer getUseState() {
        return UseState;
    }

    public void setUseState(Integer useState) {
        UseState = useState;
    }

    public List<Integer> getUseStateList() {
        return UseStateList;
    }

    public void setUseStateList(List<Integer> useStateList) {
        UseStateList = useStateList;
    }

    public List<Long> getPICMIDList() {
        return PICMIDList;
    }

    public void setPICMIDList(List<Long> pICMIDList) {
        PICMIDList = pICMIDList;
    }

    public List<String> getThirdPartyIDList() {
        return ThirdPartyIDList;
    }

    public void setThirdPartyIDList(List<String> thirdPartyIDList) {
        ThirdPartyIDList = thirdPartyIDList;
    }

    public List<String> getThirdPartyItemIDList() {
        return ThirdPartyItemIDList;
    }

    public void setThirdPartyItemIDList(List<String> thirdPartyItemIDList) {
        ThirdPartyItemIDList = thirdPartyItemIDList;
    }

    public List<String> getBusinessIDList() {
        return BusinessIDList;
    }

    public void setBusinessIDList(List<String> businessIDList) {
        BusinessIDList = businessIDList;
    }

    public Integer getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(Integer changeChannel) {
        ChangeChannel = changeChannel;
    }

    public Integer getVerification() {
        return Verification;
    }

    public void setVerification(Integer verification) {
        Verification = verification;
    }

    public List<Long> getJoinShopIDList() {
        return JoinShopIDList;
    }

    public void setJoinShopIDList(List<Long> joinShopIDList) {
        JoinShopIDList = joinShopIDList;
    }

    public List<Integer> getPlatformTypeList() {
        return PlatformTypeList;
    }

    public void setPlatformTypeList(List<Integer> platformTypeList) {
        PlatformTypeList = platformTypeList;
    }

    public List<String> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<String> vCodeList) {
        VCodeList = vCodeList;
    }

    public Boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(Boolean isThirdVCode) {
        IsThirdVCode = isThirdVCode;
    }

    public String getKeyword() {
        return Keyword;
    }

    public void setKeyword(String keyword) {
        Keyword = keyword;
    }

    public int getReceiveTimeSort() {
        return ReceiveTimeSort;
    }

    public void setReceiveTimeSort(int receiveTimeSort) {
        ReceiveTimeSort = receiveTimeSort;
    }

    public int getOverdueTimeSort() {
        return OverdueTimeSort;
    }

    public void setOverdueTimeSort(int overdueTimeSort) {
        OverdueTimeSort = overdueTimeSort;
    }
}