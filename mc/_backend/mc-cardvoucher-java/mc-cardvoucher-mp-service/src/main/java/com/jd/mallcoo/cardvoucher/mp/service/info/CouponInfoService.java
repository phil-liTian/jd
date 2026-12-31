package com.jd.mallcoo.cardvoucher.mp.service.info;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponDetailModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CouponInfoPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.GetCouponDetailRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponAffiliateRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.VerificationRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherInfoService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.PutInChannelService;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.JoinMallMapping;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.JoinShopMapping;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

/**
 * 券明细 service
 * 对应 C#: Mc.CardVoucher.MP.Service.Info.CouponInfoService
 */
@Service
public class CouponInfoService {

    @Autowired
    private CardVoucherInfoService cardVoucherInfoService;

    @Autowired
    private CardVoucherRuleService cardVoucherRuleService;

    @Autowired
    private PutInChannelService putInChannelService;

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    @Autowired
    private CouponAffiliateRepository couponAffiliateRepository;

    @Autowired
    private VerificationRuleRepository verificationRuleRepository;

    @Autowired
    private PutInChannelRepository putInChannelRepository;

    /**
     * 分页获取券明细列表
     *
     * @param param 参数
     * @return 结果
     */
    public Result<List<CouponInfoPageModel>> getCouponInfoPage(VoucherDetailsListView param) throws Exception {
        Result<List<CouponInfoPageModel>> result = new Result<>();
        result.setCode(Code.Success.getCode());

        // 获取对应一批券明细列表
        Result<List<CardVoucherInfo>> couponListResult = cardVoucherInfoService.getPageList(param);
        if (couponListResult.getCode() != Code.Success.getCode() || couponListResult.getData() == null
                || couponListResult.getData().isEmpty()) {
            result.setCode(couponListResult.getCode());
            result.setMessage(couponListResult.getMessage());
            return result;
        }

        List<Long> couponIDs = couponListResult.getData().stream()
                .map(CardVoucherInfo::getId)
                .toList();
        var cvrList = cardVoucherRuleService.getPageAffiliateList(couponIDs);
        List<PutInChannel> channelList = putInChannelService.getAllPutInChannel();

        // 结果集处理
        result.setCount(couponListResult.getCount());
        result.setData(handlePageResult(couponListResult.getData(), cvrList, channelList));
        return result;
    }

    /**
     * 获取券明细列表分页处理
     *
     * @param couponList  券列表
     * @param cvrList     券附属列表
     * @param channelList 渠道列表
     * @return 券信息分页模型列表
     */
    private List<CouponInfoPageModel> handlePageResult(List<CardVoucherInfo> couponList,
                                                       List<CouponAffiliate> cvrList,
                                                       List<PutInChannel> channelList) {
        List<CouponInfoPageModel> modelList = new ArrayList<>();

        for (CardVoucherInfo coupon : couponList) {
            CouponInfoPageModel info = convertToCouponInfoPageModel(coupon);
            modelList.add(info);

            // 发券渠道
            var channelItem = channelList.stream()
                    .filter(c -> c.getId() == coupon.getPutInChannelID())
                    .findFirst()
                    .orElse(null);
            if (channelItem != null) {
                info.setPicName(channelItem.getName());
            }

            // 券模板信息
            var ruleItem = cvrList.stream()
                    .filter(c -> c.getCouponID() == (coupon.getId()))
                    .findFirst()
                    .orElse(null);
            handlePageRuleResult(info, ruleItem);
        }

        return modelList;
    }

    /**
     * 券对应模板信息赋值
     *
     * @param info     信息模型
     * @param ruleItem 规则项
     */
    private void handlePageRuleResult(CouponInfoPageModel info, CouponAffiliate ruleItem) {
        if (ruleItem == null) {
            return;
        }

        info.setRuleNo(ruleItem.getCouponCenterRuleNo());
        info.setSubtitle(ruleItem.getSubtitle());
        info.setSingleCosts(ruleItem.getSingleCosts());
        info.setReduceMoney(ruleItem.getReduceMoney());
        info.setDeductible(ruleItem.getDeductible());
        info.setDiscountAmount(ruleItem.getDiscountAmount());
        info.setIsPwdForVerify(ruleItem.getIsPwdForVerify());
        info.setInsteadMoney(ruleItem.getInsteadMoney());
        info.setInsteadTime(ruleItem.getInsteadTime());
        info.setExchangeInfo(ruleItem.getExchangeInfo());
        info.setYouHuiInfo(ruleItem.getYouHuiInfo());
        info.setSubsidy(ruleItem.getSubsidy());
        info.setDonationCount(ruleItem.getDonationCount());
    }

    /**
     * 根据券ID获取其明细信息
     *
     * @param request 请求
     * @return 结果
     */
    public Result<CouponDetailModel> getCouponDetail(GetCouponDetailRequest request) {
        Result<CouponDetailModel> result = new Result<>();
        result.setCode(Code.Success.getCode());

        if (request == null || (request.getGroupID() <= 0 && request.getMallID() <= 0 && request.getShopID() <= 0)
                || request.getCouponID() <= 0) {
            result.setCode(Code.ParameterError.getCode());
            result.setMessage(Code.ParameterError.getDesc());
            return result;
        }

        // 获取其对应券信息
        CardVoucherInfo coupon = cardVoucherInfoRepository.getDetailByID(request.getGroupID(),
                request.getMallID(), request.getShopID(), request.getCouponID());
        if (coupon == null) {
            result.setCode(Code.DataEmpty.getCode());
            result.setMessage(Code.DataEmpty.getDesc());
            return result;
        }

        // 券附属信息
        CouponAffiliate affiliate = couponAffiliateRepository.getDetailByCouponId(request.getCouponID());
        // 渠道信息
        PutInChannel channel = putInChannelService.getChannelByID(coupon.getPutInChannelID()).getData();
        // 核销信息
        VerificationRule veriRule = verificationRuleRepository.getByVersionID(coupon.getVerifiRuleVersionID());

        // 处理结果集
        result.setData(handleDetailResult(coupon, affiliate, channel, veriRule));
        return result;
    }

    /**
     * 处理结果集
     *
     * @param coupon    券
     * @param affiliate 附属信息
     * @param channel   渠道
     * @param veriRule  核销规则
     * @return 券详情模型
     */
    private CouponDetailModel handleDetailResult(CardVoucherInfo coupon, CouponAffiliate affiliate,
                                                 PutInChannel channel, VerificationRule veriRule) {
        CouponDetailModel detail = convertToCouponDetailModel(coupon);
        detail.setRuleID(coupon.getCouponCenterRuleID());
        CouponChangeChannelV2 channelV2 = CommonEnum.getEnum(detail.getVerificationSource(), CouponChangeChannelV2.class);
        detail.setVerificationSourceDesc(detail.getVerificationSource() != null
                ? channelV2.getDesc() : null);

        // 券附属信息赋值
        handleDetailAffiliateResult(detail, affiliate);

        // 券渠道名赋值
        if (channel != null) {
            detail.setChannelName(channel.getName());
        }

        // 核销信息赋值
        if (veriRule != null) {
            detail.setJoinMallList(JoinMallMapping.INSTANCE.toModelList(veriRule.getJoinMallList()));
            detail.setJoinShopList(JoinShopMapping.INSTANCE.toModelList(veriRule.getJoinShopList()));
        }

        return detail;
    }

    /**
     * 券明细的附属信息赋值
     *
     * @param detail    详情
     * @param affiliate 附属信息
     */
    private void handleDetailAffiliateResult(CouponDetailModel detail, CouponAffiliate affiliate) {
        if (affiliate == null) {
            return;
        }

        detail.setRuleNo(affiliate.getCouponCenterRuleNo());
        detail.setSubtitle(affiliate.getSubtitle());
        detail.setSingleCosts(affiliate.getSingleCosts());
        detail.setReduceMoney(affiliate.getReduceMoney());
        detail.setDeductible(affiliate.getDeductible());
        detail.setDiscountAmount(affiliate.getDiscountAmount());
        detail.setDesc(affiliate.getDesc());
        detail.setConsumerHotline(affiliate.getConsumerHotline());
        detail.setPartTimeDesc(CouponBusiness.getPartTime(affiliate.getPartTimeList(), affiliate.getDptList()));
        detail.setIsPwdForVerify(affiliate.getIsPwdForVerify());
        detail.setOperationTips(affiliate.getOperationTips());
        detail.setUseDesc(affiliate.getUseDesc());
        detail.setMallLogo(affiliate.getMallLogo());
        detail.setInsteadMoney(affiliate.getInsteadMoney());
        detail.setInsteadTime(affiliate.getInsteadTime());
        detail.setExchangeInfo(affiliate.getExchangeInfo());
        detail.setYouHuiInfo(affiliate.getYouHuiInfo());
        detail.setSubsidy(affiliate.getSubsidy());
        detail.setShowType(affiliate.getShowType());
        detail.setIsAllApplyBusiness(affiliate.getIsAllApplyBusiness());
        detail.setApplyChannelList(affiliate.getApplyChannelList());
        detail.setGroupRuleNo(affiliate.getGroupRuleNo());
        detail.setDonationCount(affiliate.getDonationCount());
    }

    /**
     * 将CardVoucherInfo转换为CouponInfoPageModel
     */
    private CouponInfoPageModel convertToCouponInfoPageModel(CardVoucherInfo coupon) {
        CouponInfoPageModel model = new CouponInfoPageModel();
        model.setId(coupon.getId());
        model.setMallID(coupon.getMallID());
        model.setUserID(coupon.getUserID());
        model.setCouponCenterRuleID(coupon.getCouponCenterRuleID());
        model.setVCode(coupon.getVCode());
        model.setName(coupon.getName());
        model.setType(coupon.getType());
        model.setUseState(coupon.getUseState());
//        model.setReceiveState(coupon.getReceiveState());
        model.setState(coupon.getState());
        model.setEnableTime(coupon.getEnableTime());
        model.setOverdueTime(coupon.getOverdueTime());
        model.setReceiveTime(coupon.getReceiveTime());
        model.setOperatorTime(coupon.getOperatorTime());
        model.setOperatorID(coupon.getOperatorID());
        model.setOperatorName(coupon.getOperatorName());
//        model.setPutInChannelID(coupon.getPutInChannelID());
        model.setMobile(coupon.getMobile());
        model.setVerification(coupon.getVerification());
        model.setOperatorMallID(coupon.getOperatorMallID());
        model.setOperatorMallName(coupon.getOperatorMallName());
        model.setOperatorShopID(coupon.getOperatorShopID());
        model.setOperatorShopName(coupon.getOperatorShopName());
        model.setCreateTime(coupon.getCreateTime());
        model.setVerifiRuleVersionID(coupon.getVerifiRuleVersionID());
        return model;
    }

    /**
     * 将CardVoucherInfo转换为CouponDetailModel
     */
    private CouponDetailModel convertToCouponDetailModel(CardVoucherInfo coupon) {
        CouponDetailModel model = new CouponDetailModel();
        model.setId(coupon.getId());
        model.setMallID(coupon.getMallID());
        model.setUserID(coupon.getUserID());
//        model.setCouponCenterRuleID(coupon.getCouponCenterRuleID());
        model.setVCode(coupon.getVCode());
        model.setName(coupon.getName());
        model.setType(coupon.getType());
        model.setUseState(coupon.getUseState());
        model.setReceiveState(coupon.getReceiveState());
        model.setState(coupon.getState());
        model.setEnableTime(coupon.getEnableTime());
        model.setOverdueTime(coupon.getOverdueTime());
        model.setReceiveTime(coupon.getReceiveTime());
        model.setOperatorTime(coupon.getOperatorTime());
        model.setOperatorID(coupon.getOperatorID());
        model.setOperatorName(coupon.getOperatorName());
        model.setPutInChannelID(coupon.getPutInChannelID());
        model.setMobile(coupon.getMobile());
        model.setVerification(coupon.getVerification());
        model.setOperatorMallID(coupon.getOperatorMallID());
        model.setOperatorMallName(coupon.getOperatorMallName());
        model.setOperatorShopID(coupon.getOperatorShopID());
        model.setOperatorShopName(coupon.getOperatorShopName());
        model.setCreateTime(coupon.getCreateTime());
        model.setVerifiRuleVersionID(coupon.getVerifiRuleVersionID());
        return model;
    }
}
