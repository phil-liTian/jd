package com.jd.mallcoo.cardvoucher.dto.v1.donation.model;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinShop;

/**
 * 获取指定转赠信息 接口回参
 */
public class GetDonationInfoByNoModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 转赠标识号
     */
    private String DonationNo;

    /**
     * 赠与人UID
     */
    private long BestowUserID;

    /**
     * 赠与人姓名[CardVoucherInfo.UserName]
     */
    private String BestowName;

    /**
     * 赠与人手机号[CardVoucherInfo.Mobile]
     */
    private String BestowMobile;

    /**
     * 受赠人UID
     */
    private long AcceptUserID;

    /**
     * 受赠人姓名
     */
    private String AcceptName;

    /**
     * 受赠人手机号
     */
    private String AcceptMobile;

    /**
     * 受赠领取时间
     */
    private LocalDateTime AcceptTime;

    /**
     * 转赠状态
     */
    private Integer DonationState;

    /**
     * 用户头像
     */
    private String BestowLogo;

    /**
     * 组织架构节点ID
     */
    private long NodeID;

    /**
     * 组织架构节点名
     */
    private String NodeName;

    /**
     * 对应券相关信息
     */
    private DonationCouponInfoModel DonationCouponInfo;

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }

    public long getBestowUserID() {
        return BestowUserID;
    }

    public void setBestowUserID(long bestowUserID) {
        BestowUserID = bestowUserID;
    }

    public String getBestowName() {
        return BestowName;
    }

    public void setBestowName(String bestowName) {
        BestowName = bestowName;
    }

    public String getBestowMobile() {
        return BestowMobile;
    }

    public void setBestowMobile(String bestowMobile) {
        BestowMobile = bestowMobile;
    }

    public long getAcceptUserID() {
        return AcceptUserID;
    }

    public void setAcceptUserID(long acceptUserID) {
        AcceptUserID = acceptUserID;
    }

    public String getAcceptName() {
        return AcceptName;
    }

    public void setAcceptName(String acceptName) {
        AcceptName = acceptName;
    }

    public String getAcceptMobile() {
        return AcceptMobile;
    }

    public void setAcceptMobile(String acceptMobile) {
        AcceptMobile = acceptMobile;
    }

    public LocalDateTime getAcceptTime() {
        return AcceptTime;
    }

    public void setAcceptTime(LocalDateTime acceptTime) {
        AcceptTime = acceptTime;
    }

    public Integer getDonationState() {
        return DonationState;
    }

    public void setDonationState(Integer donationState) {
        DonationState = donationState;
    }

    public String getBestowLogo() {
        return BestowLogo;
    }

    public void setBestowLogo(String bestowLogo) {
        BestowLogo = bestowLogo;
    }

    public long getNodeID() {
        return NodeID;
    }

    public void setNodeID(long nodeID) {
        NodeID = nodeID;
    }

    public String getNodeName() {
        return NodeName;
    }

    public void setNodeName(String nodeName) {
        NodeName = nodeName;
    }

    public DonationCouponInfoModel getDonationCouponInfo() {
        return DonationCouponInfo;
    }

    public void setDonationCouponInfo(DonationCouponInfoModel donationCouponInfo) {
        DonationCouponInfo = donationCouponInfo;
    }
}