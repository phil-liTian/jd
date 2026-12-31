package com.jd.mallcoo.cardvoucher.coupon.api.service.operating;

import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequest;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequestItem;
import com.jd.mallcoo.cardvoucher.client.hangfire.TSPService;
import com.jd.mallcoo.cardvoucher.client.mall.MallClient;
import com.jd.mallcoo.cardvoucher.client.mall.dto.request.GetMallInfoRequest;
import com.jd.mallcoo.cardvoucher.client.mall.dto.response.GetMallInfoResponse;
import com.jd.mallcoo.cardvoucher.client.user.ClientUserProxyClient;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.NodeUserGetRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.NodeUserCModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model.CreateDonationModel;
import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponAffiliateRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponDonationInfoRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CouponAffiliateMapping;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CouponDonationInfoMapping;
import com.jd.mallcoo.cardvoucher.coupon.api.service.redis.CouponDonationInfoRedis;
import com.jd.mallcoo.cardvoucher.coupon.api.service.rule.CardVoucherRuleOrgService;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.DonationCouponInfoModel;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.GetDonationInfoByNoModel;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.CreateDonationRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.GetDonationInfoByNoRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.ReceiveDonationRequest;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Info.DonationState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Service
public class DonationService {

    private static final Logger logger = LoggerFactory.getLogger(DonationService.class);

    @Autowired
    private CardVoucherInfoV2Repository cviV2Rep;

    @Autowired
    private CardVoucherRuleOrgRepository orgRep;

    @Autowired
    private CardVoucherRuleOrgService cardVoucherRuleOrgService;

    @Autowired
    private CouponAffiliateRepository cviAffiliateRep;

    @Autowired
    private CouponAffiliateV2Repository cviAffiliateV2Rep;

    @Autowired
    private CouponLifeCycleRepository cviLifeCycleRep;

    @Autowired
    private CouponDonationInfoRepository donationRep;

    @Autowired
    private CouponDonationInfoRedis couponDonationInfoRedis;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private ClientUserProxyClient clientUserClient;

    @Autowired
    private TSPService tspService;

    public APIResponse<CreateDonationModel> createDonation(CreateDonationRequest request) {
        APIResponse<CreateDonationModel> response = new APIResponse<>();

        if (request == null) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        if (request.getNodeID() <= 0 || request.getUserID() <= 0
                || (request.getCouponID() <= 0 && (request.getVCode() == null || request.getVCode().trim().isEmpty()))) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        if (request.getCouponID() <= 0) {
            long couponID = cviV2Rep.getIDByVCode(request.getVCode());
            if (couponID <= 0) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }
            request.setCouponID(couponID);

            // 校验 NodeID 权限：查 CardVoucherInfoV2 获取 VrID → 查 CardVoucherRuleOrg 可核销方
            CardVoucherInfoV2 info = cviV2Rep.getByUserAndIdOrVCode(request.getUserID(), couponID, null);
            if (info == null) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }
            CardVoucherRuleOrg org = orgRep.getVerifyNodeByNodeID(
                    request.getNodeID(), info.getVerifiRuleVersionID());
            if (org == null) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }
        }

        boolean lockResult = couponDonationInfoRedis.lockTake(request.getUserID(), request.getCouponID());
        if (!lockResult) {
            response.setCode(APIClientCode.DataProcessing.getCode());
            response.setMessage(APIClientCode.DataProcessing.getDesc());
            return response;
        }

        try {
            response = create(request);
        } catch (Exception ex) {
            logger.error("创建转赠异常", ex);
            response.setCode(APIClientCode.Failure.getCode());
            response.setMessage(ex.getMessage());
        } finally {
            couponDonationInfoRedis.lockRelease(request.getUserID(), request.getCouponID());
        }

        return response;
    }

    private APIResponse<CreateDonationModel> create(CreateDonationRequest request) {
        APIResponse<CreateDonationModel> response = new APIResponse<>();

        CouponDonationInfo donationProcessing = donationRep.getProcessingByCouponID(
                request.getNodeID(), request.getUserID(), request.getCouponID());
        if (donationProcessing != null) {
            CreateDonationModel model = new CreateDonationModel();
            model.setDonationNo(donationProcessing.getDonationNo());
            response.setData(model);
            return response;
        }

        APIResponse<CardVoucherInfoV2> checkDonationResponse = checkDonationCreate(request);
        if (checkDonationResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkDonationResponse.getCode());
            response.setMessage(checkDonationResponse.getMessage());
            return response;
        }

        CardVoucherInfoV2 coupon = checkDonationResponse.getData();
        CouponDonationInfo donationInfo = CouponDonationInfoMapping.INSTANCE.toInfo(coupon);
        donationInfo.setCviid(coupon.getId());
        donationInfo.setCvrid(coupon.getCouponCenterRuleID());
        donationInfo.setBestowUserID(coupon.getUserID());
        donationInfo.setBestowName(coupon.getNickName());
        donationInfo.setBestowMobile(coupon.getMobile());
        donationInfo.setNodeId(request.getNodeID());

        boolean addResult = donationRep.add(donationInfo);
        if (!addResult) {
            response.setCode(APIClientCode.Failure.getCode());
            response.setMessage("创建转赠失败[99]");
            return response;
        }

        CreateDonationModel model = new CreateDonationModel();
        model.setDonationNo(donationInfo.getDonationNo());
        response.setData(model);
        return response;
    }

    /**
     * 校验转赠创建条件（V2）：校验券状态 + 校验转赠次数
     * <p>
     * 数据源由 CardVoucherInfoV2 / CouponAffiliateV2 替代原 V1 的 CardVoucherInfo / CouponAffiliate
     */
    private APIResponse<CardVoucherInfoV2> checkDonationCreate(CreateDonationRequest request) {
        APIResponse<CardVoucherInfoV2> response = new APIResponse<>();

        // 查 CardVoucherInfoV2 + 校验券状态（V2）
        CardVoucherInfoV2 coupon = cviV2Rep.getByUserAndIdOrVCode(
                request.getUserID(), request.getCouponID(), request.getVCode());
        response.setData(coupon);

        APIResponse<CardVoucherInfoV2> checkCouponResponse = checkCoupon(coupon);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }

        long donationCount = donationRep.getReceiveCountByCouponID(
                request.getNodeID(), request.getUserID(), request.getCouponID());
        CouponAffiliateV2 affiliate = cviAffiliateV2Rep.getByCouponID(request.getCouponID());

        if (donationCount >= affiliate.getDonationCount()) {
            response.setCode(APIClientCode.DonationCountToMax.getCode());
            response.setMessage(APIClientCode.DonationCountToMax.getDesc());
            return response;
        }

        return response;
    }

    /**
     * 领取转赠（V2）
     * <p>
     * 数据源：CardVoucherInfoV2 + CardVoucherRuleOrg
     */
    public APIResponse<Void> receiveDonation(ReceiveDonationRequest request, String hangfireAppID, String hangfireRoute) {
        APIResponse<Void> response = new APIResponse<>();

        if (request == null) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        if (request.getNodeID() <= 0 || request.getUserID() <= 0
                || request.getDonationNo() == null || request.getDonationNo().trim().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 1. 校验转赠记录
        APIResponse<CouponDonationInfo> checkDonationResponse = checkDonationByReceive(request.getDonationNo());
        if (checkDonationResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkDonationResponse.getCode());
            response.setMessage(checkDonationResponse.getMessage());
            return response;
        }
        CouponDonationInfo donation = checkDonationResponse.getData();

        // 2. 查 CardVoucherInfoV2 + 校验券状态（V2）
        CardVoucherInfoV2 coupon = cviV2Rep.getByUserAndIdOrVCode(
                donation.getBestowUserID(), donation.getCviid(), null);
        APIResponse<CardVoucherInfoV2> checkCouponResponse = checkCoupon(coupon);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }

        // 3. 查 org（权限校验 + 供 lifecycle 赋值）
        CardVoucherRuleOrg org = orgRep.getVerifyNodeByNodeID(
                request.getNodeID(), coupon.getVerifiRuleVersionID());
        if (org == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 4. 领取转赠
        CouponDonationInfo result = donationRep.receive(request.getDonationNo(), request.getUserID());
        if (result == null) {
            response.setCode(APIClientCode.DonationReceived.getCode());
            response.setMessage(APIClientCode.DonationReceived.getDesc());
            return response;
        }

        // 5. 券转赠（原子更新持有人）
        CardVoucherInfoV2 updatedCoupon = cviV2Rep.donation(donation.getCviid(), request.getUserID());
        if (updatedCoupon == null) {
            receiveDonationRollback(donation.getId());
            response.setCode(APIClientCode.Failure.getCode());
            response.setMessage(APIClientCode.Failure.getDesc());
            return response;
        }

        // 6. 生命周期记录 + Hangfire 任务
        addLifeCycleForDonation(updatedCoupon, donation, org);
        putInHangfire(donation.getId(), hangfireAppID, hangfireRoute);

        return response;
    }

    private void receiveDonationRollback(Long id) {
        donationRep.receiveRollBack(id);
    }

    /**
     * 生命周期记录（V2）：操作方节点信息从 CardVoucherRuleOrg 赋值
     */
    private void addLifeCycleForDonation(CardVoucherInfoV2 coupon, CouponDonationInfo donation,
                                          CardVoucherRuleOrg org) {
        CouponLifeCycle couponLife = new CouponLifeCycle();
        couponLife.setCardVoucherInfoID(coupon.getId());
        couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
        couponLife.setChangeChannel(CouponChangeChannelV2.ClientUser.getCode());
        couponLife.setChangePeopleID(donation.getBestowUserID());
        couponLife.setChangePeople(donation.getBestowName());
        couponLife.setUserID(coupon.getUserID());
        couponLife.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        couponLife.setChangeTime(LocalDateTime.now());
        couponLife.setChangeType(CouponChangeType.Donation.getCode());
        // 操作方节点信息从 org 赋值
        couponLife.setOperateNodeType(org.getNodeType());
        couponLife.setOperateNodeId(org.getNodeId());
        couponLife.setOperateNodeName(org.getNodeName());

        cviLifeCycleRep.add(couponLife);
    }

    private void putInHangfire(Long donationID, String hangfireAppID, String hangfireRoute) {
        try {
            TaskScheduleRequest request = new TaskScheduleRequest();
            request.setAppId(hangfireAppID);
            request.setRouteUrl(hangfireRoute);
            List<TaskScheduleRequestItem> items = new ArrayList<>();
            TaskScheduleRequestItem item = new TaskScheduleRequestItem();
            item.setMallId(0L);
            item.setData(String.valueOf(donationID));
            items.add(item);
            request.setData(items);
            tspService.enqueue(request);
        } catch (Exception e) {
            logger.error("推送Hangfire任务失败", e);
        }
    }

    /**
     * 校验转赠记录：查询转赠记录 + 校验状态
     * <p>
     * 不按 MallID 过滤转赠记录（DonationNo 全表唯一），
     * 节点访问权限校验由调用方通过 CardVoucherRuleOrg 完成。
     *
     * @param donationNo 转赠标识号
     * @return 转赠记录（校验通过）
     */
    private APIResponse<CouponDonationInfo> checkDonationByReceive(String donationNo) {
        APIResponse<CouponDonationInfo> response = new APIResponse<>();

        CouponDonationInfo donation = donationRep.getByDonationNo(donationNo);
        response.setData(donation);

        if (donation == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        if (donation.getDonationState() == DonationState.Receive.getCode()) {
            response.setCode(APIClientCode.DonationReceived.getCode());
            response.setMessage(APIClientCode.DonationReceived.getDesc());
            return response;
        }

        return response;
    }

    /**
     * 校验券状态：接收已查询好的 CardVoucherInfoV2 做纯校验（避免重复查询）
     *
     * @param coupon 已查询好的券明细V2
     * @return 券明细V2（校验通过）
     */
    private APIResponse<CardVoucherInfoV2> checkCoupon(CardVoucherInfoV2 coupon) {
        APIResponse<CardVoucherInfoV2> response = new APIResponse<>();
        response.setData(coupon);

        if (coupon == null || coupon.getState() != State.Normal.getCode()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        if (!coupon.getIsDonation()) {
            response.setCode(APIClientCode.DoNotSupportDonation.getCode());
            response.setMessage(APIClientCode.DoNotSupportDonation.getDesc());
            return response;
        }

        if (coupon.getUseState() != UseCouponState.Normal.getCode()) {
            if (coupon.getUseState() == UseCouponState.Used.getCode()) {
                response.setCode(APIClientCode.Used.getCode());
                response.setMessage("券已被使用，无法转赠");
            } else if (coupon.getUseState() == UseCouponState.Expire.getCode()) {
                response.setCode(APIClientCode.Expire.getCode());
                response.setMessage("券已过期，无法转赠");
            } else {
                response.setCode(APIClientCode.UseStateException.getCode());
                response.setMessage("券使用状态异常，无法转赠");
            }
            return response;
        }

        return response;
    }

    /**
     * 获取指定转赠信息（V2）
     * <p>
     * 数据源：CardVoucherInfoV2 + CardVoucherRuleOrg
     */
    public APIResponse<GetDonationInfoByNoModel> getDonationInfoByNo(GetDonationInfoByNoRequest request) {
        APIResponse<GetDonationInfoByNoModel> response = new APIResponse<>();

        if (request == null || request.getNodeID() <= 0
                || request.getDonationNo() == null || request.getDonationNo().trim().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        long nodeID = request.getNodeID();

        // 1. 查转赠记录 + 状态校验
        APIResponse<CouponDonationInfo> checkDonationResponse = checkDonationByReceive(
                request.getDonationNo());
        if (checkDonationResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkDonationResponse.getCode());
            response.setMessage(checkDonationResponse.getMessage());
            return response;
        }
        CouponDonationInfo donation = checkDonationResponse.getData();

        // 2. 查 CardVoucherInfoV2（只查一次）
        CardVoucherInfoV2 coupon = cviV2Rep.getByUserAndIdOrVCode(
                donation.getBestowUserID(), donation.getCviid(), null);

        // 3. 校验券状态
        APIResponse<CardVoucherInfoV2> checkCouponResponse = checkCoupon(coupon);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }

        // 4. 查全部可核销方组织节点（一次查询，既用于权限校验，也作为 useNodeList 数据源）
        List<CardVoucherRuleOrg> allVerifyNodes = orgRep.getAllVerifyNodes(
                coupon.getCardVoucherRuleID(), coupon.getVerifiRuleVersionID());
        // 权限校验：入参 NodeID 需命中已选中的可核销方节点
        CardVoucherRuleOrg org = allVerifyNodes.stream()
                .filter(n -> Boolean.TRUE.equals(n.getSelected())
                        && n.getNodeId() != null && n.getNodeId() == nodeID)
                .findFirst()
                .orElse(null);
        if (org == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 5. 拼装结果
        GetDonationInfoByNoModel model = packageGetInfoResponse(donation, coupon, nodeID, org, allVerifyNodes);
        response.setData(model);
        return response;
    }

    /**
     * 拼装转赠信息回参（V2）
     * <p>
     * 入参由 V1 的 CardVoucherInfo 改为 CardVoucherInfoV2，新增 nodeID/org 用于节点信息装配。
     * org 与 allVerifyNodes 均由调用方查询（避免重复查询），此处直接使用。
     */
    private GetDonationInfoByNoModel packageGetInfoResponse(CouponDonationInfo donation,
                                                             CardVoucherInfoV2 coupon, long nodeID,
                                                             CardVoucherRuleOrg org,
                                                             List<CardVoucherRuleOrg> allVerifyNodes) {
        GetDonationInfoByNoModel getModel = CouponDonationInfoMapping.INSTANCE.toModel(donation);

        CouponAffiliateV2 affiliate = cviAffiliateV2Rep.getByCouponID(donation.getCviid());
        DonationCouponInfoModel model = CouponAffiliateMapping.INSTANCE.toModel(affiliate);
        model.setCouponID(coupon.getId());
        model.setName(coupon.getName());
        model.setRuleNo(affiliate.getCouponCenterRuleNo());
        model.setEnableTime(coupon.getEnableTime());
        model.setOverdueTime(coupon.getOverdueTime());
        model.setValidityPeriodDesc(CouponBusiness.getUseSpanDescList(coupon.getEnableTime(), coupon.getOverdueTime(), coupon.getState(), coupon.getUseState()));
        model.setVCode(CouponBusiness.getVCodeByShowType(coupon.getVCode(), CommonEnum.getEnum(affiliate.getShowType(), CouponShowType.class)));
        model.setUseState(coupon.getUseState());

        // 可核销方组织架构节点集合（复用调用方查询的全部节点，toSelectedNodeDtoList 内部筛选选中节点并拼接 nodeNameDesc）
        model.setUseNodeList(cardVoucherRuleOrgService.toSelectedNodeDtoList(allVerifyNodes));

        getModel.setDonationCouponInfo(model);

        // NodeID / NodeName 赋值
        getModel.setNodeID(nodeID);
        String nodeName = org != null ? org.getNodeName() : null;
        if (org != null) {
            getModel.setNodeName(nodeName);
        }

        packageUserInfo(getModel, nodeID, donation.getBestowUserID());

        return getModel;
    }

    private void packageUserInfo(GetDonationInfoByNoModel getModel, long nodeID, long userID) {
        //  调用用户服务获取用户信息（用 NodeID 替代 MallID）

        NodeUserGetRequest request = new NodeUserGetRequest();
        request.setNodeID(nodeID);
        request.setUID(userID);


        try {
            ResultVO<NodeUserCModel> res = clientUserClient.getUser(request);
            if (res.data != null) {
                getModel.setBestowLogo(res.getData().getAvatar());
            }
        } catch (Exception e) {

        }

    }
}