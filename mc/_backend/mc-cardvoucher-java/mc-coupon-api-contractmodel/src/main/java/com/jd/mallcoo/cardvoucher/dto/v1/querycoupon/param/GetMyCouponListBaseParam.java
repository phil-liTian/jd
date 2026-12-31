package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参基础类
 */
public class GetMyCouponListBaseParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private long MallID;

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

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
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
}