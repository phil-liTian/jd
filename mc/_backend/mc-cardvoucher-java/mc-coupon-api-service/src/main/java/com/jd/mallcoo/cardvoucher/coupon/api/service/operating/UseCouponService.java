package com.jd.mallcoo.cardvoucher.coupon.api.service.operating;

import com.jd.mallcoo.cardvoucher.client.user.ClientUserClient;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.GetUserBatchModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.GetUserBatchRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.UserBatchCModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.UserBatchDicCModel;
import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.core.ApolloApplicationConfig;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CardVoucherInfoMapping;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.UseCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.ChangeCouponFollowUpTaskRepository;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 券核销 Service
 * 对应 C#: Mc.Coupon.API.Service.Operating.UseCouponService
 */
@Slf4j
@Service
public class UseCouponService {

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2Repository;

    @Autowired
    private CouponAffiliateV2Repository couponAffiliateV2Repository;

    @Autowired
    private CardVoucherRuleOrgRepository cardVoucherRuleOrgRepository;

    @Autowired
    private ChangeCouponFollowUpTaskRepository changeCouponFollowUpTaskRepository;

    @Autowired
    private ClientUserClient userClient;

    /**
     * 券核销
     *
     * @param param 核销参数
     * @return 核销结果
     */
    public APIResponse<UseCouponModel> useCoupon(UseCouponParam param) {
        // 核销方 NodeID（必传，不再回退 UseShopID/MallID）
        long nodeID = param.getNodeID() == null ? 0 : param.getNodeID();

        // 参数验证
        if (nodeID <= 0
                || param.getChangeChannel() == CouponChangeChannelV2.None.getCode()
                || param.getOperatorID() == null || param.getOperatorID() < 0
                || param.getOperatorName() == null || param.getOperatorName().isEmpty()
                || param.getUseInfoList() == null || param.getUseInfoList().isEmpty()
                || param.getChangePlatform() == CouponChangePlatformV2.None.getCode()
                /* OrderAmount 为废弃字段，不再校验 || (param.getOrderAmount() != null && param.getOrderAmount() < 0) */) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 通过券码获取券相关数据（V2 只按 VCode 查，权限靠 NodeID+CardVoucherRuleOrg 校验）
        List<String> vCodes = param.getUseInfoList().stream().map(UseCoupon_Input::getVCode).collect(Collectors.toList());
        List<CardVoucherInfoV2> cviList = cardVoucherInfoV2Repository.getListForUse(vCodes);
        if (cviList == null || cviList.size() != param.getUseInfoList().size()) {
            return APIResponse.fail(APIClientCode.ParamError_Use.getCode(), APIClientCode.ParamError_Use.getDesc());
        }

        // 获取券对应的券附属规则数据（V2）
        List<Long> couponIDs = cviList.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
        List<CouponAffiliateV2> affiliateList = couponAffiliateV2Repository.getListForUse(couponIDs);
        if (affiliateList.size() != couponIDs.size()) {
            return APIResponse.fail(APIClientCode.DataError.getCode(), APIClientCode.DataError.getDesc() + "【券附属模板数据有问题】");
        }

        // 获取要核销的券上的用户（无用户券 UserID<=0 不参与查询）
        APIResponse<Map<String, UserBatchCModel>> batchUserResult = getUsersByUseCoupons(cviList, nodeID);
        if (batchUserResult.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.fail(batchUserResult.getCode(), batchUserResult.getMessage());
        }
        // 仅当存在有用户券时，才要求用户查询有结果；全为无用户券时映射为空是正常的
        boolean hasUserBoundCoupon = cviList.stream().anyMatch(x -> x.getUserID() > 0);
        if (hasUserBoundCoupon && (batchUserResult.getData() == null || batchUserResult.getData().size() == 0)) {
            return APIResponse.fail(APIClientCode.UseUserStatusError.getCode(), "用户状态异常，无法核销");
        }

        // 核销方组织架构：一次性查出 NodeID 在各核销版本下的可核销方节点，循环内按 VrID 匹配
        List<Long> vrIDs = cviList.stream().map(CardVoucherInfoV2::getVerifiRuleVersionID).distinct().collect(Collectors.toList());
        Map<Long, CardVoucherRuleOrg> verifyOrgMap = cardVoucherRuleOrgRepository.getVerifyNodesByNodeID(nodeID, vrIDs)
                .stream()
                .collect(Collectors.toMap(CardVoucherRuleOrg::getVrID, org -> org, (a, b) -> a));

        // 循环核销
        List<UseCoupon_Out> successList = new ArrayList<>();
        List<UseCoupon_Out> failureList = new ArrayList<>();
        List<CardVoucherInfoV2> cviListSuccess = new ArrayList<>();
        LocalDateTime nowTime = LocalDateTime.now();

        for (UseCoupon_Input item : param.getUseInfoList()) {
            // 判断是否还需要继续执行
            if (param.getIsAllSuccess() && !failureList.isEmpty()) {
                break;
            }

            // 获取当前券码对应的券相关信息
            CardVoucherInfoV2 cvi = cviList.stream().filter(x -> x.getVCode().equals(item.getVCode())).findFirst().orElse(null);
            if (cvi == null) {
                failureList.add(createFailureOut(item.getVCode(), APIClientCode.ParamError, APIClientCode.ParamError.getDesc() + "【此券码没有对应的券数据】"));
                continue;
            }

            CardVoucherInfoV2 finalCvi = cvi;
            CouponAffiliateV2 affiliate = affiliateList.stream().filter(x -> x.getCouponID() == finalCvi.getId()).findFirst().orElse(null);
            if (affiliate == null) {
                failureList.add(createFailureOut(cvi.getVCode(), APIClientCode.DataError, APIClientCode.DataError.getDesc() + "【券模板数据不存在或者状态异常】"));
                continue;
            }

            // 获取券对应的用户信息
            UserBatchCModel user = batchUserResult.getData().get(String.valueOf(cvi.getUserID()));

            // 核销前的数据验证（不含核销方校验，核销方校验依赖 NodeID+org）
            // OrderAmount 为废弃字段，固定传 null
            UseCoupon_Out checkUseRestrictModel = checkUseRestrict(null, param.getChangeChannel(),
                    cvi, affiliate, user);
            if (checkUseRestrictModel.getCode() != APIClientCode.Success.getCode()) {
                failureList.add(checkUseRestrictModel);
                continue;
            }

            // 核销方组织架构校验：NodeID 必须在该券当前核销版本的可核销方中
            CardVoucherRuleOrg org = verifyOrgMap.get(cvi.getVerifiRuleVersionID());
            if (org == null) {
                failureList.add(createFailureOut(cvi.getVCode(), APIClientCode.UseShopError, APIClientCode.UseShopError.getDesc() + "【NodeID 非该券可核销方】"));
                continue;
            }

            // 核销
            cvi = getUseCouponOperatorInfo(cvi, param, org, nodeID);
            CardVoucherInfoV2 useResult = cardVoucherInfoV2Repository.use(cvi);
            if (useResult == null) {
                failureList.add(createFailureOut(cvi.getVCode(), APIClientCode.UseFailure, APIClientCode.UseFailure.getDesc()));
                continue;
            }
            cvi.setUseState(UseCouponState.Used.getCode());
            cviListSuccess.add(cvi);

            // 组装核销成功结果
            UseCoupon_Out successModel = CardVoucherInfoMapping.INSTANCE.toUseCouponOut(cvi);
            successModel.setOperatorTime(nowTime);
            successModel.setCode(APIClientCode.Success.getCode());
            successModel.setCodeMsg(APIClientCode.Success.getDesc());
            successModel.setCvrID(cvi.getCardVoucherRuleID());
            successModel.setCvrNo(affiliate.getCouponCenterRuleNo());
            successModel.setVCode(item.getVCode());
            successList.add(successModel);
        }

        // 判断是否需要进行回滚核销
        if (param.getIsAllSuccess() && !failureList.isEmpty()) {
            // 获取所有成功的券ID
            List<Long> cviIDList = cviListSuccess.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
            // 撤销已经核销掉的券（同时清空 UseNode* 三字段）
            cardVoucherInfoV2Repository.cancelUse(cviIDList);

            UseCouponModel model = new UseCouponModel();
            model.setNodeID(nodeID);
            model.setMallID(nodeID);
            model.setUseInfoList(new ArrayList<>());
            model.getUseInfoList().addAll(failureList);
            APIResponse<UseCouponModel> res = new APIResponse<>();
            res.setCode(APIClientCode.PartOfTheSuccessOfTheFailure.getCode());
            res.setMessage("整体核销失败（" + failureList.get(0).getCodeMsg() + "）");
            res.setData(model);
            return res;
        }

        // 核销成功后续流程补全任务保存
        savenUseFollowUp(cviListSuccess, param.getChangeChannel(), param.getChangePlatform(),
                param.getOperatorID(), param.getOperatorName());

        // 组装成功返回结果
        UseCouponModel resultData = new UseCouponModel();
        resultData.setNodeID(nodeID);
        resultData.setMallID(nodeID);
        resultData.setUseInfoList(new ArrayList<>());
        resultData.getUseInfoList().addAll(successList);
        if (!param.getIsAllSuccess().equals(true) && !failureList.isEmpty()) {
            resultData.getUseInfoList().addAll(failureList);
        }

        return APIResponse.success(resultData);
    }

    /**
     * 核销信息拼接（V2）
     * <p>
     * V2 无 OperatorMallID/OperatorShopID/ShopCompenScale/POSID/TradeSerialNo/OrderNo/ThirdOperator/OrderAmount 列，
     * 核销方信息以 UseNodeType/UseNodeID/UseNodeName 落库；核销渠道以 UseChannelID1-4 落库。
     */
    private CardVoucherInfoV2 getUseCouponOperatorInfo(CardVoucherInfoV2 cvi, UseCouponParam param, CardVoucherRuleOrg org, long nodeID) {
        cvi.setOperatorID(param.getOperatorID());
        cvi.setOperatorName(param.getOperatorName());
        cvi.setVerificationSource(param.getChangeChannel());
        cvi.setUseNodeType(org.getNodeType() == null ? 0 : org.getNodeType());
        cvi.setUseNodeId(nodeID);
        cvi.setUseNodeName(org.getNodeName());
        cvi.setUseChannelID1(param.getUseChannelID1());
        cvi.setUseChannelID2(param.getUseChannelID2());
        cvi.setUseChannelID3(param.getUseChannelID3());
        cvi.setUseChannelID4(param.getUseChannelID4());
        return cvi;
    }

    /**
     * 核销成功后续流程补全任务保存
     */
    private void savenUseFollowUp(List<CardVoucherInfoV2> cviListSuccess, int changeChannel,
                                  int changePlatform, Long changePeopleID, String changePeople) {
        if (cviListSuccess == null || cviListSuccess.isEmpty()) {
            return;
        }

        List<Long> couponIDList = cviListSuccess.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
        CardVoucherInfoV2 sample = cviListSuccess.get(0);

        ChangeCouponFollowUpTask task = new ChangeCouponFollowUpTask();
        task.setChangeChannel(changeChannel);
        task.setChangePlatform(changePlatform);
        task.setChangePeople(changePeople);
        task.setChangePeopleID(changePeopleID);
        task.setCouponIDList(couponIDList);
        task.setChangeType(CouponChangeType.Use.getCode());
        task.setNodeType(sample.getUseNodeType());
        task.setNodeId(sample.getUseNodeId());
        task.setNodeName(sample.getUseNodeName());

        changeCouponFollowUpTaskRepository.add(task);
    }

    private UseCoupon_Out createFailureOut(String vCode, APIClientCode code, String message) {
        UseCoupon_Out out = new UseCoupon_Out();
        out.setVCode(vCode);
        out.setCode(code.getCode());
        out.setCodeMsg(message);
        return out;
    }

    private UseCoupon_Out createSuccessOut(String vCode) {
        UseCoupon_Out out = new UseCoupon_Out();
        out.setVCode(vCode);
        out.setCode(APIClientCode.Success.getCode());
        out.setCodeMsg(APIClientCode.Success.getDesc());
        return out;
    }

    private int getDayOfWeek() {
        return LocalDateTime.now().getDayOfWeek().getValue();
    }


    // 废弃，不需要此功能。
    /**
     * 口令核销
     */
    /*public APIResponse<PasswordUseModel> passwordUse(PasswordUseParam param) {
        // 参数验证
        if (param.getChangeChannel() == null || param.getChangeChannel().equals(CouponChangeChannelV2.None.getCode())
                || param.getMallID() == null || param.getMallID() < 1
                || param.getMallName() == null || param.getMallName().trim().isEmpty()
                || param.getPassword() == null || param.getPassword().trim().isEmpty()
                || param.getUserID() == null || param.getUserID() < 1
                || param.getVCode() == null || param.getVCode().trim().isEmpty()) {
            return APIResponse.error(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        LocalDateTime nowTime = LocalDateTime.now();

        // 通过券码获取券相关数据
        List<CardVoucherInfo> cviList = cardVoucherInfoRepository.getListForUse(param.getMallID(),
                Collections.singletonList(param.getVCode().trim()));
        CardVoucherInfo cvi = cviList.isEmpty() ? null : cviList.get(0);

        if (cvi == null || cvi.getUserID() != param.getUserID()) {
            return APIResponse.error(APIClientCode.ParamError_Use.getCode(), APIClientCode.ParamError_Use.getDesc());
        }

        List<CouponAffiliate> affiliateList = couponAffiliateRepository.getListForUse(
                Collections.singletonList(cvi.getId()));
        CouponAffiliate affiliate = affiliateList.isEmpty() ? null : affiliateList.get(0);

        if (affiliate == null) {
            return APIResponse.error(APIClientCode.DataError.getCode(),
                    APIClientCode.DataError.getDesc() + "【券附属模板数据异常】");
        }

        VerificationRule vr = verificationRuleRepository.getByVersionID(cvi.getVerifiRuleVersionID());

        // 商场核销检查
        com.jd.mallcoo.cardvoucher.contract.APIResponse<?> checkMallUseResult = checkMallUse(param, affiliate);
        if (checkMallUseResult.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.error(checkMallUseResult.getCode(), checkMallUseResult.getMessage());
        }

        // 商户核销检查
        APIResponse<Shop> checkShopUseResult =
                checkShopUse(param, affiliate, cvi, vr);
        if (checkShopUseResult.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.error(checkShopUseResult.getCode(), checkShopUseResult.getMessage());
        }
        Shop shop = checkShopUseResult.getData() != null ?
                checkShopUseResult.getData() : new Shop();

        // 核销前的数据验证
        com.jd.mallcoo.cardvoucher.contract.APIResponse<?> checkUseResponse =
                checkPasswordUseRestrict(param.getMallID(), CommonEnum.getEnum(param.getChangeChannel(), CouponChangeChannelV2.class), shop.getId(), cvi, affiliate, vr);
        if (checkUseResponse.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.error(checkUseResponse.getCode(), checkUseResponse.getMessage());
        }

        String operatorName = cvi.getNickName();

        // 赋值核销数据
        cvi.setOperatorMallID(param.getMallID());
        cvi.setOperatorMallName(param.getMallName());
        cvi.setOperatorShopID(shop.getId());
        cvi.setOperatorShopName(shop.getName());
        cvi.setOperatorID(cvi.getUserID());
        cvi.setOperatorName(operatorName);
        cvi.setVerificationSource(param.getChangeChannel());

        // 设置商户优惠金额补差
        setUseCouponShopCompenScale(cvi, vr);

        // 核销
        CardVoucherInfo useResult = cardVoucherInfoRepository.use(cvi);
        // 判断是否核销成功
        if (useResult == null) {
            return APIResponse.error(APIClientCode.UseFailure.getCode(), APIClientCode.UseFailure.getDesc());
        }
        cvi.setUseState(useResult.getUseState());
        cvi.setOperatorTime(useResult.getOperatorTime());

        // 核销成功后续流程补全任务保存
        saveUseFollowUp(Collections.singletonList(cvi),
                CommonEnum.getEnum(param.getChangeChannel(), CouponChangeChannelV2.class),
                CommonEnum.getEnum(param.getChangePlatform(), CouponChangePlatformV2.class),
                cvi.getUserID(), operatorName);

        // 组装返回结果
        APIResponse<PasswordUseModel> result = new APIResponse<>();
        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(APIClientCode.Success.getDesc());
        result.setData(CardVoucherInfoMapping.INSTANCE.toPasswordUseModel(cvi));
        return result;
    }

    // 废弃，不需要此功能。口令核销（passwordUse）已整体注释，以下为其专用辅助方法，一并注释。
    /*
    /**
     * 口令核销 - 商场核销校验
     *
     * @param param     口令核销接口入参
     * @param affiliate 券附属信息实体
     * @return APIResponse
     *\/
    private com.jd.mallcoo.cardvoucher.contract.APIResponse<?> checkMallUse(PasswordUseParam param, CouponAffiliate affiliate) {
        com.jd.mallcoo.cardvoucher.contract.APIResponse<?> response =
                new com.jd.mallcoo.cardvoucher.contract.APIResponse<>();

        // 判断是否为商场核销
        if (affiliate.getVerification() != VerificationType.MallVerification.getCode()) {
            return response;
        }

        // 查询商场核销口令
        MallConfig mc =
                mallConfigRepository.getForPasswordUse(param.getMallID());

        if (mc == null || mc.getPasswordForVerify() == null || mc.getPasswordForVerify().trim().isEmpty()) {
            return com.jd.mallcoo.cardvoucher.contract.APIResponse.fail(
                    APIClientCode.VerifyPasswordDisable.getCode(),
                    APIClientCode.VerifyPasswordDisable.getDesc() + ".3");
        }

        // 验证核销口令
        if (!param.getPassword().equals(mc.getPasswordForVerify())) {
            return com.jd.mallcoo.cardvoucher.contract.APIResponse.fail(
                    APIClientCode.VerifyPasswordError.getCode(),
                    APIClientCode.VerifyPasswordError.getDesc() + ".1");
        }

        return response;
    }

    /**
     * 口令核销 - 商户核销校验
     *
     * @param param     口令核销接口入参
     * @param affiliate 券附属信息实体
     * @param cvi       券实体
     * @param vr        券核销信息实体
     * @return APIResponse
     *\/
    private APIResponse<Shop> checkShopUse(
            PasswordUseParam param, CouponAffiliate affiliate, CardVoucherInfo cvi, VerificationRule vr) {
        APIResponse<Shop> response =
                new APIResponse<>();

        // 判断是否为商户核销
        if (affiliate.getVerification() != VerificationType.ShopVerification.getCode()) {
            return response;
        }

        ShopConfig sc = shopConfigRepository.getForPasswordUse(param.getMallID(), param.getPassword());
        if (sc == null) {
            return com.jd.mallcoo.cardvoucher.contract.APIResponse.fail(
                    APIClientCode.VerifyPasswordError.getCode(),
                    APIClientCode.VerifyPasswordError.getDesc() + ".2");
        }

        if (vr == null || vr.getJoinShopList() == null || vr.getJoinShopList().stream()
                .noneMatch(shop -> shop.getId() == sc.getShopID())) {
            return com.jd.mallcoo.cardvoucher.contract.APIResponse.fail(
                    APIClientCode.VerifyPasswordError.getCode(),
                    APIClientCode.VerifyPasswordError.getDesc() + ".3");
        }

        // 获取商户信息
        Shop shop = shopRepository.getByID(sc.getShopID());
        response.setData(shop);

        if (response.getData() == null) {
            return com.jd.mallcoo.cardvoucher.contract.APIResponse.fail(
                    APIClientCode.UseShopError.getCode(),
                    APIClientCode.UseShopError.getDesc());
        }

        return response;
    }

    /**
     * 口令核销前数据检查
     *
     * @param mallID        商场ID
     * @param changeChannel 操作渠道
     * @param useShopID     核销商户ID
     * @param cvi           要核销的券信息实体
     * @param affiliate     券对应附属信息实体
     * @param vr            券核销方信息实体
     * @return APIResponse
     *\/
    private APIResponse<?> checkPasswordUseRestrict(
            Long mallID, CouponChangeChannelV2 changeChannel, Long useShopID, CardVoucherInfo cvi,
            CouponAffiliate affiliate, VerificationRule vr) {
        APIResponse<?> response =
                new APIResponse<>();

        // 获取要核销的券上的用户
        APIResponse<Map<String, UserBatchCModel>> batchUserResult =
                getUsersByUseCoupons(Collections.singletonList(cvi));
        if (batchUserResult.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.fail(
                    batchUserResult.getCode(), batchUserResult.getMessage());
        }
        if (batchUserResult.getData() == null || batchUserResult.getData().isEmpty()) {
            return APIResponse.fail(
                    APIClientCode.UseUserStatusError.getCode(), "用户状态异常，无法核销");
        }

        // 判断当前券模板是否启用口令核销
        if (!affiliate.getIsPwdForVerify()) {
            return APIResponse.fail(
                    APIClientCode.VerifyPasswordDisable.getCode(),
                    APIClientCode.VerifyPasswordDisable.getDesc() + ".1");
        }

        // 获取券系统对当前商场的配置信息
        CouponConfig cc = couponConfigRepository.get(mallID);
        // 判断当前券类型是否启用口令核销
        if (cc == null || cc.getTypeList() == null || cc.getTypeList().isEmpty()
                || !cc.getTypeList().contains(affiliate.getType())) {
            return APIResponse.fail(
                    APIClientCode.VerifyPasswordDisable.getCode(),
                    APIClientCode.VerifyPasswordDisable.getDesc() + ".2");
        }

        // 获取券对应的用户信息
        Map<String, UserBatchCModel> userData = batchUserResult.getData();
        UserBatchCModel user = userData != null ? userData.get(String.valueOf(cvi.getUserID())) : null;

        // 核销前的数据验证
        UseCoupon_Out checkUseRestrictModel = checkUseRestrict(null, changeChannel.getCode(), useShopID, cvi, affiliate, vr, user);
        if (checkUseRestrictModel.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkUseRestrictModel.getCode());
            response.setMessage(checkUseRestrictModel.getCodeMsg());
            return response;
        }

        return response;
    }
    */

    /// <summary>
    /// 券核销限制验证
    /// </summary>
    /// <param name="orderAmount">订单门槛金额</param>
    /// <param name="changeChannel">核销渠道</param>
    /// <param name="cvi">核销券实体</param>
    /// <param name="affiliate">券对应附属信息实体</param>
    /// <param name="user">核销券上的用户信息</param>
    /// <returns></returns>
    private UseCoupon_Out checkUseRestrict(Double orderAmount, int changeChannel, CardVoucherInfoV2 cvi,
            CouponAffiliateV2 affiliate, UserBatchCModel user) {
        // 核销用户校验（无用户券 UserID<=0 跳过用户状态校验）
        if (cvi.getUserID() > 0 && (user == null || user.getUserID() <= 0)) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.UseUserStatusError.getCode());
            result.setCodeMsg(APIClientCode.UseUserStatusError.getDesc());
            return result;
        }

        // OrderAmount 为废弃字段，订单门槛金额校验已废弃
        /*
        // 订单门槛金额
        //有传入订单门槛金额时，才会做相关校验
        if (orderAmount != null && orderAmount > 0) {
            //目前只有代金券才有门槛金额
            if ((cvi.getType() == CardVoucherType.Vouchers.getCode() || cvi.getType() == CardVoucherType.DiscountCoupon.getCode())
                    && affiliate.getDeductible() != null && orderAmount < affiliate.getDeductible()) {
                UseCoupon_Out result = new UseCoupon_Out();
                result.setVCode(cvi.getVCode());
                result.setCode(APIClientCode.UseOrderAmountError.getCode());
                result.setCodeMsg(APIClientCode.UseOrderAmountError.getDesc());
                return result;
            }
        }
        */

        // 核销渠道限制：useChannelList 非空且不含 changeChannel → 拒绝
        if (affiliate.getUseChannelList() != null && !affiliate.getUseChannelList().isEmpty()
                && !affiliate.getUseChannelList().contains(changeChannel)) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.UseChangeChannelError.getCode());
            result.setCodeMsg(APIClientCode.UseChangeChannelError.getDesc());
            return result;
        }

        // 券当前状态验证
        if (cvi.getState() == State.Deleted.getCode()) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.CouponDelete.getCode());
            result.setCodeMsg(APIClientCode.CouponDelete.getDesc());
            return result;
        }
        if (cvi.getState() == State.Freezed.getCode()) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.CouponFreezed.getCode());
            result.setCodeMsg(APIClientCode.CouponFreezed.getDesc());
            return result;
        }

        // 验证券的领券状态
        if (cvi.getReceiveState() != ReceiveState.Receive.getCode()) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.NotReceive.getCode());
            result.setCodeMsg(APIClientCode.NotReceive.getDesc());
            return result;
        }

        // 验证券是否已经被核销过
        if (cvi.getUseState() == UseCouponState.Used.getCode()) {
            UseCoupon_Out model = CardVoucherInfoMapping.INSTANCE.toUseCouponOut(cvi);
            model.setCvrID(cvi.getCardVoucherRuleID());
            model.setCvrNo(affiliate.getCouponCenterRuleNo());

            model.setCode(APIClientCode.Used.getCode());
            model.setCodeMsg(APIClientCode.Used.getDesc());
            return model;
        }

        // 验证券是否已经过期
        if (cvi.getUseState() == UseCouponState.Expire.getCode()) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.Expire.getCode());
            result.setCodeMsg(APIClientCode.Expire.getDesc());
            return result;
        }

        // 验证券的使用状态是否为正常
        if (cvi.getUseState() != UseCouponState.Normal.getCode()) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.UseStateException.getCode());
            result.setCodeMsg(APIClientCode.UseStateException.getDesc());
            return result;
        }

        // 验证券是否在使用时间范围之内
        int currentDayOfWeek = CouponBusiness.getDayOfWeek();
        if ((affiliate.getPartTimeList() != null && affiliate.getPartTimeList().size() > 0 && !affiliate.getPartTimeList().contains(currentDayOfWeek))
                || (cvi.getEnableTime() != null && cvi.getEnableTime().isAfter(LocalDateTime.now()))
                || (cvi.getOverdueTime() != null && cvi.getOverdueTime().isBefore(LocalDateTime.now()))) {
            UseCoupon_Out result = new UseCoupon_Out();
            result.setVCode(cvi.getVCode());
            result.setCode(APIClientCode.NotWithinTheTimeOfUse.getCode());
            result.setCodeMsg(APIClientCode.NotWithinTheTimeOfUse.getDesc());
            return result;
        }

        // 验证每日可用时段
        if (affiliate.getDptList() != null && affiliate.getDptList().size() > 0) {
            StringBuilder msg = new StringBuilder();
            if (CouponBusiness.verifyPartTime(affiliate.getDptList(), msg)) {
                UseCoupon_Out result = new UseCoupon_Out();
                result.setVCode(cvi.getVCode());
                result.setCode(APIClientCode.NotWithinTheTimeOfUse.getCode());
                result.setCodeMsg(APIClientCode.NotWithinTheTimeOfUse.getDesc() + "，此券只能在" + msg.toString() + "时间范围内核销");
                return result;
            }
        }

        UseCoupon_Out successResult = new UseCoupon_Out();
        successResult.setVCode(cvi.getVCode());
        successResult.setCode(APIClientCode.Success.getCode());
        successResult.setCodeMsg(APIClientCode.Success.getDesc());
        return successResult;
    }

    // 废弃，不需要此功能。口令核销（passwordUse）专用辅助方法，一并注释。
    /*
    private void saveUseFollowUp(List<CardVoucherInfo> cviListSuccess, CouponChangeChannelV2 changeChannel,
                                 CouponChangePlatformV2 changePlatform, long changePeopleID, String changePeople) {
        if (cviListSuccess == null || cviListSuccess.isEmpty()) {
            return;
        }

        List<Long> couponIDList = cviListSuccess.stream()
                .map(CardVoucherInfo::getId)
                .collect(Collectors.toList());

        ChangeCouponFollowUpTask task = new ChangeCouponFollowUpTask();
        task.setChangeChannel(changeChannel.getCode());
        task.setChangePlatform(changePlatform.getCode());
        task.setChangePeople(changePeople);
        task.setChangePeopleID(changePeopleID);
        task.setCouponIDList(couponIDList);
        task.setChangeType(CouponChangeType.Use.getCode());

        changeCouponFollowUpTaskRepository.add(task);
    }
    */

    /**
     * 获取要核销的券对应的用户信息
     *
     * @param couponList 券列表
     * @return APIResponse<map>
     */
    private APIResponse<Map<String, UserBatchCModel>> getUsersByUseCoupons(List<CardVoucherInfoV2> couponList, long nodeID) {
        // 券核销是否校验用户，当关闭时（false），将不会再依赖用户中心服务去查询用户并做对应用户校验
        if (!ApolloApplicationConfig.COUPON_USE_CHECK_USER_SWITCH) {
            Map<String, UserBatchCModel> userDic = new HashMap<>();
            for (CardVoucherInfoV2 coupon : couponList) {
                // 无用户券（UserID<=0）不参与用户查询与校验
                if (coupon.getUserID() <= 0) {
                    continue;
                }
                if (userDic.containsKey(String.valueOf(coupon.getUserID()))) {
                    continue;
                }

                UserBatchCModel userModel = new UserBatchCModel();
                userModel.setUserID(coupon.getUserID());
                userModel.setMallID(nodeID);
                userDic.put(String.valueOf(coupon.getUserID()), userModel);
            }
            APIResponse<Map<String, UserBatchCModel>> response = new APIResponse<>();
            response.setData(userDic);
            return response;
        }

        GetUserBatchRequest getUserBatchRequest = new GetUserBatchRequest();
        getUserBatchRequest.setGetList(new ArrayList<>());
        for (CardVoucherInfoV2 coupon : couponList) {
            // 无用户券（UserID<=0）不参与用户查询与校验
            if (coupon.getUserID() <= 0) {
                continue;
            }
            // 避免重复添加
            boolean userExists = getUserBatchRequest.getGetList().stream()
                    .anyMatch(x -> x.getRefID().equals(String.valueOf(coupon.getUserID())));
            if (userExists) {
                continue;
            }

            GetUserBatchModel userModel = new GetUserBatchModel();
            userModel.setMallID(nodeID);
            userModel.setParaType(1); // 1|用户ID
            userModel.setParaValue(String.valueOf(coupon.getUserID()));
            userModel.setRefID(String.valueOf(coupon.getUserID()));
            getUserBatchRequest.getGetList().add(userModel);
        }

        // 全部为无用户券时无需调用用户中心，直接返回空映射
        if (getUserBatchRequest.getGetList().isEmpty()) {
            APIResponse<Map<String, UserBatchCModel>> response = new APIResponse<>();
            response.setData(new HashMap<>());
            return response;
        }

        // 获取对应用户信息
        ResultVO<UserBatchDicCModel> getUserBatchResponse = userClient.getUserBatch(getUserBatchRequest);
        if (getUserBatchResponse.getData() == null) {
            getUserBatchResponse.setData(new UserBatchDicCModel());
        }
        if (getUserBatchResponse.getData().getUserBatchDic() == null) {
            getUserBatchResponse.getData().setUserBatchDic(new HashMap<>());
        }
        APIResponse<Map<String, UserBatchCModel>> response = new APIResponse<>();
        response.setCode(getUserBatchResponse.getCode());
        response.setMessage(getUserBatchResponse.getMessage());
        response.setData(getUserBatchResponse.getData().getUserBatchDic());
        return response;
    }
}
