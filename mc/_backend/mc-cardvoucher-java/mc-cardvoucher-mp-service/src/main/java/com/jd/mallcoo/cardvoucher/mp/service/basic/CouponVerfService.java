package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpverification.CouponVerfPageListViewModel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.business.DataPermissionType;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponAffiliateRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.es.CardVoucherInfoESRepository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 券核销服务
 * 对应 C#: CouponVerfService
 */
@Slf4j
@Service
public class CouponVerfService {

//    @Autowired
//    private CardVoucherInfoESRepository cardVoucherInfoESRepository;
//
//    @Autowired
//    private CouponAffiliateRepository couponAffiliateRepository;

//    /**
//     * 后台分页查询[券核销集合]
//     *
//     * @param param   券核销分页参数
//     * @return 券核销分页列表响应
//     */
//    public MPResponse<List<CouponVerfPageListViewModel>> getByCouponVerfPageList(VoucherDetailsListView param) throws IOException {
//        if (param.getOperatorTimeEnd() != null) {
//            param.setOperatorTimeEnd(param.getOperatorTimeEnd().plusHours(23).plusMinutes(59).plusSeconds(59));
//        }
//        CMSUserDTO cmsUser= AuthContextUtil.getCurrentUser();
//
//        Tuple<List<CardVoucherInfo>, Long> data = cardVoucherInfoESRepository.getMPVerificationPageList(param);
//
//        // 获取其对应的券附属信息
//        List<CouponAffiliate> affiliateList = null;
//        if (data.getItem2() > 0) {
//            List<Long> couponIDs = data.getItem1().stream()
//                    .map(CardVoucherInfo::getId)
//                    .collect(Collectors.toList());
//            affiliateList = couponAffiliateRepository.getPageList(couponIDs);
//        }
//        if (affiliateList == null) {
//            affiliateList = new ArrayList<>();
//        }
//
//        List<CouponVerfPageListViewModel> mpverlst = new ArrayList<>();
//        for (CardVoucherInfo item : data.getItem1()) {
//            CouponAffiliate ruleEntity = affiliateList.stream()
//                    .filter(x -> x.getCouponID() == item.getId())
//                    .findFirst()
//                    .orElse(null);
//
//            CouponVerfPageListViewModel cvplModel = new CouponVerfPageListViewModel();
//            cvplModel.setMallID(param.getMallID());
//            cvplModel.setGroupID(item.getGroupID());
//            cvplModel.setId(item.getId());
//            cvplModel.setCvrid(item.getCardVoucherRuleID());
//            cvplModel.setName(item.getName());
//            cvplModel.setOperatorTime(item.getOperatorTime() == null ? "" : item.getOperatorTime().toString());
//            cvplModel.setOperatorName(item.getOperatorName());
//            cvplModel.setVCode(item.getVCode());
//            cvplModel.setOperatorObjName(getOperatorObjName(item));
//            cvplModel.setType(item.getType());
//            cvplModel.setTypeName(CommonEnum.getEnum(item.getType(), CardVoucherType.class).getDesc());
//            cvplModel.setRuleNO(ruleEntity != null ? ruleEntity.getCouponCenterRuleNo() : null);
//            cvplModel.setGroupRuleNo(ruleEntity != null ? ruleEntity.getGroupRuleNo() : null);
//            cvplModel.setVerification(item.getVerification());
//            cvplModel.setPlatformType(item.getPlatformType());
//            cvplModel.setPlatformTypeDesc(CommonEnum.getEnum(item.getPlatformType(), PlatformType.class).getDesc());
//            cvplModel.setLevelType(item.getLevelType());
//            cvplModel.setLevelTypeDesc(CommonEnum.getEnum(item.getLevelType(), LevelType.class).getDesc());
//
//            // 敏感数据处理
//            if (item.getMobile() == null || item.getMobile().isEmpty()) {
//                cvplModel.setMobile("---");
//            } else {
//                cvplModel.setMobile(PrivacyDataBusiness.replaceMobile(cmsUser, item.getMobile(), DataPermissionType.QUERY));
//            }
//
//            if (item.getNickName() == null || item.getNickName().isEmpty()) {
//                cvplModel.setNickName("---");
//            } else {
//                cvplModel.setNickName(PrivacyDataBusiness.replaceNickName(cmsUser, item.getNickName(), DataPermissionType.QUERY));
//            }
//
//            mpverlst.add(cvplModel);
//        }
//
//        return new MPResponse<>(mpverlst, Code.Success.getCode(), Code.Success.getDesc(), data.getItem2());
//    }

    private String getOperatorObjName(CardVoucherInfo item) {
        if (item.getVerification() == VerificationType.MallVerification.getCode()) {
            return item.getOperatorMallName();
        } else if (item.getVerification() == VerificationType.ShopVerification.getCode()) {
            return item.getOperatorShopName();
        }
        return "";
    }














    public static class PrivacyDataBusiness {
        public static String replaceMobile(CMSUserDTO user, String mobile, DataPermissionType type) {
            return mobile;
        }

        public static String replaceNickName(CMSUserDTO user, String nickName, DataPermissionType type) {
            return nickName;
        }
    }
}
