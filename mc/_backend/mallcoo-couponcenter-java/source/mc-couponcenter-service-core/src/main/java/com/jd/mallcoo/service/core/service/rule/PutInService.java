package com.jd.mallcoo.service.core.service.rule;

import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.*;
import com.jd.mallcoo.pojo.basic.PlatformConfig;
import com.jd.mallcoo.pojo.basic.PutInChannel;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.modul.CardVoucherRule;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInEntity;
import com.jd.mallcoo.service.contract.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.service.contract.dto.v1.putin.model.PutInCouponBatchModel;
import com.jd.mallcoo.service.contract.dto.v1.putin.param.GetPutListByIDsParam;
import com.jd.mallcoo.service.contract.dto.v1.putin.param.PutInCouponsParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.QueryPutInChannelModel;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.QueryPutInChannelParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.PlatformConfigRepository;
import com.jd.mallcoo.service.core.repository.rule.*;
import com.jd.mallcoo.service.core.repository.taskz.ShopRelationTaskRepository;
import com.jd.mallcoo.service.core.service.othersys.ShopRelationService;
import com.jd.mallcoo.service.inner.contract.v1.put.model.PutInRuleModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 券投放
 */
@Service
public class PutInService {

    /**
     * 券模板表 - 仓储
     */
    @Autowired
    private CouponRuleRepository ruleRepo;

    /**
     * 投放表 - 仓储
     */
    @Autowired
    private PutInCouponManageRepository picmRepo;

    /**
     * 投放渠道表 - 仓储
     */
    @Autowired
    private PutInChannelRepository picRepo;

    /**
     * 券模块的券模板仓储
     */
    @Autowired
    private CouponRuleGeneralRepository ruleGeneralRepo;

    /**
     * 商户关系操作 service
     */
    @Autowired
    private ShopRelationService shopRelationService;

    /**
     * 券模块配置
     */
    @Autowired
    private PlatformConfigRepository platformConfigRepo;

    /**
     * 核销规则表仓储
     */
    @Autowired
    private VerificationRuleRepository verificationRuleRepository;

    /**
     * 商户与业务绑定关系变更表仓储
     */
    @Autowired
    private ShopRelationTaskRepository shopRelationTaskRepo;

    /**
     * 投放批量接口，支持新增投放、修改投放、删除投放
     */
    public APIResponse<PutInCouponBatchModel> putInCouponBatch(PutInCouponsParam putinList) {
        APIResponse<PutInCouponBatchModel> result = new APIResponse<>();
        result.setData(new PutInCouponBatchModel());
        String failMessage = null;


        APIResponse checkParamResponse = checkParamByPutIn(putinList);
        if (checkParamResponse.getCode() != APIClientCode.Success.getCode()) {
            return result.setResponse(checkParamResponse);
        }

        APIResponse<List<PutInCouponEntity>> checkPutListResponse = checkPutListByPutIn(putinList);
        if (checkPutListResponse.getCode() != APIClientCode.Success.getCode()) {
            return result.setResponse(checkPutListResponse);
        }
        List<PutInCouponEntity> allPutInList = checkPutListResponse.getData();

        Map<Long, Integer> dictCoupon = new HashMap<>();
        List<Long> ruleIDlist = allPutInList.stream().map(PutInCouponEntity::getCardVoucherRuleID).distinct().collect(Collectors.toList());
        List<CouponRule> centerRuleList = ruleRepo.getListByIDs(ruleIDlist);
        APIResponse<List<PutInRuleModel>> cvrListResponse = getRuleList(putinList.getMallID(), putinList.getGroupID(), putinList.getShopID(), centerRuleList);
        if (cvrListResponse.getCode() != APIClientCode.Success.getCode()) {
            return result.setResponse(cvrListResponse);
        }
        List<PutInRuleModel> cvrList = cvrListResponse.getData();

        for (PutInRuleModel item : cvrList) {
            if (item.getState() != State.Normal.getCode()) {
                PutInCouponEntity tempFailItem = allPutInList.stream()
                        .filter(l -> Objects.equals(l.getCardVoucherRuleID(), item.getID()))
                        .findFirst()
                        .orElse(null);
                if (tempFailItem != null) {
                    result.getData().setFailKey(String.valueOf(tempFailItem.getThirdPartyID())
                            + (tempFailItem.getThirdPartyItemID() != null ? tempFailItem.getThirdPartyItemID() : ""));
                }
                return result.setResponse(APIClientCode.CouponDelete);
            }
            dictCoupon.put(item.getID(), item.getStoreOverCount());
        }

        if (putinList.getAddPutInCoupon().stream().anyMatch(l -> l.getStoreCount() < 1)) {
            PutInCouponEntity tempFailItem = putinList.getAddPutInCoupon().stream().filter(l -> l.getStoreCount() < 1).findFirst().orElse(null);
            if (tempFailItem != null) {
                result.getData().setFailKey(String.valueOf(tempFailItem.getThirdPartyID())
                        + (tempFailItem.getThirdPartyItemID() != null ? tempFailItem.getThirdPartyItemID() : ""));
            }
            return result.setResponse(APIClientCode.ParamError, "新增投放库存不能为负数");
        }

        if ((putinList.getAddPutInCoupon() != null && !putinList.getAddPutInCoupon().isEmpty())
                || (putinList.getUpdatePutInCoupon() != null && !putinList.getUpdatePutInCoupon().isEmpty())) {
            PutInRuleModel pirModel = cvrList.stream().filter(x -> x.getActiveStatus() != ActiveStatus.Activated.getCode()).findFirst().orElse(null);
            if (pirModel != null) {
                return result.setResponse(APIClientCode.HasExecpCoupon,
                        "券模板编号：" + pirModel.getRuleNo() + " 处于 " + CommonEnum.getEnum(pirModel.getActiveStatus(), ActiveStatus.class).getDesc() + " 状态，无法新增或编辑");
            }
        }

        if (putinList.getDeletePutInCoupon() != null && !putinList.getDeletePutInCoupon().isEmpty()) {
            List<Long> deleteRuleIds = putinList.getDeletePutInCoupon().stream().map(PutInCouponEntity::getID).collect(Collectors.toList());
            List<PutInCouponManage> picmList = picmRepo.getListByPutInDelete(putinList.getMallID(), putinList.getGroupID(), deleteRuleIds);
            for (PutInCouponEntity item : putinList.getDeletePutInCoupon()) {
                PutInCouponManage m = picmList.stream().filter(l -> Objects.equals(l.getId(), item.getID())).findFirst().orElse(null);
                if (m != null) {
                    item.setStoreCount(-m.getStoreOverGount());
                }
            }
        }

        for (PutInCouponEntity item : allPutInList) {
            dictCoupon.put(item.getCardVoucherRuleID(), dictCoupon.getOrDefault(item.getCardVoucherRuleID(), 0) + (-item.getStoreCount()));
        }

        Long notEnoughRuleId = dictCoupon.entrySet().stream().filter(e -> e.getValue() < 0).map(Map.Entry::getKey).findFirst().orElse(null);
        if (notEnoughRuleId != null) {
            PutInCouponEntity tempFailItem = allPutInList.stream().filter(l -> Objects.equals(l.getCardVoucherRuleID(), notEnoughRuleId)).findFirst().orElse(null);
            if (tempFailItem != null) {
                result.getData().setFailKey(String.valueOf(tempFailItem.getThirdPartyID())
                        + (tempFailItem.getThirdPartyItemID() != null ? tempFailItem.getThirdPartyItemID() : ""));
            }
            return result.setResponse(APIClientCode.StockNotEnough);
        }

        //执行结果
        PutInCouponsParam successPutInList = new PutInCouponsParam();
        successPutInList.setGroupID(putinList.getGroupID());
        successPutInList.setMallID(putinList.getMallID());
        successPutInList.setShopID(putinList.getShopID());
        successPutInList.setUserID(putinList.getUserID());
        successPutInList.setUserName(putinList.getUserName());

        APIClientCode operatingReult = APIClientCode.Success;

        //1、执行删除

        for (PutInCouponEntity item : putinList.getDeletePutInCoupon()) {
            APIResponse<PutInCouponManage> resettingPutInResponse = resettingPutInStock(item, putinList.getMallID(), putinList.getGroupID(), putinList.getUserID(), putinList.getUserName());
            String thirdKey = String.valueOf(item.getThirdPartyID()) + (item.getThirdPartyItemID() != null ? item.getThirdPartyItemID() : "");
            if (resettingPutInResponse.getCode() != APIClientCode.Success.getCode()) {
                result.getData().setFailKey(thirdKey);
                operatingReult = CommonEnum.getEnum(resettingPutInResponse.getCode(), APIClientCode.class);
                failMessage = operatingReult.getDesc();
                break;
            }
            PutInEntity thirdEntity = CouponMapping.INSTANCE.mapPutInCouponManageToPutInEntity(resettingPutInResponse.getData());
            result.getData().getItemResult().put(thirdKey, thirdEntity);
            successPutInList.getDeletePutInCoupon().add(item);
        }

        //2、执行更新
        if (operatingReult.getCode() == APIClientCode.Success.getCode()) {
            //查询出当前投放信息
            List<PutInCouponManage> putManeList = new ArrayList<>();
            if (putinList.getUpdatePutInCoupon() != null && !putinList.getUpdatePutInCoupon().isEmpty()) {
                List<Long> putIdList = putinList.getUpdatePutInCoupon().stream().map(PutInCouponEntity::getID).collect(Collectors.toList());
                putManeList = picmRepo.getListByIDs(putIdList);
            }

            List<PutInCouponEntity> updateList = new ArrayList<>(putinList.getUpdatePutInCoupon());
            updateList.sort(Comparator.comparingInt(PutInCouponEntity::getStoreCount));
            for (PutInCouponEntity item : updateList) {
                PutInRuleModel cvr = cvrList.stream().filter(l -> Objects.equals(l.getID(), item.getCardVoucherRuleID())).findFirst().orElse(null);
                PutInCouponManage putManage = putManeList.stream().filter(x -> Objects.equals(x.getId(), item.getID())).findFirst().orElse(null);
                if (cvr == null || putManage == null) {
                    operatingReult = APIClientCode.DataError;
                    break;
                }

                APIResponse<PutInCouponManage> operatingPutInResponse = operatingPutIn(
                        cvr.getPlatformType(),
                        cvr.getPlatformID(),
                        item,
                        putinList.getMallID(),
                        putinList.getGroupID(),
                        putinList.getUserID(),
                        putinList.getUserName());

                String thirdKey = String.valueOf(item.getThirdPartyID()) + (item.getThirdPartyItemID() != null ? item.getThirdPartyItemID() : "");
                if (operatingPutInResponse.getCode() != APIClientCode.Success.getCode()) {
                    result.getData().setFailKey(thirdKey);
                    operatingReult = CommonEnum.getEnum(operatingPutInResponse.getCode(), APIClientCode.class);
                    failMessage = operatingReult.getDesc();
                    break;
                }

                PutInEntity thirdEntity = CouponMapping.INSTANCE.mapPutInCouponManageToPutInEntity(operatingPutInResponse.getData());
                result.getData().getItemResult().put(thirdKey, thirdEntity);

                item.setIsEDMaxGetInfinite(putManage.getIsEDMaxGetInfinite());
                item.setIsEPMaxGetInfinite(putManage.getIsEPMaxGetInfinite());
                item.setIsEPEDMaxGetInfinite(putManage.getIsEPEDMaxGetInfinite());
                item.setEPMaxGet(putManage.getEPMaxGet());
                item.setEDMaxGet(putManage.getEDMaxGet());
                item.setEPEDMaxGet(putManage.getEPEDMaxGet());
                successPutInList.getUpdatePutInCoupon().add(item);
            }
        }

        List<PutInCouponManage> picmAddList = new ArrayList<>();
        if (operatingReult.getCode() == APIClientCode.Success.getCode()) {
            for (PutInCouponEntity item : putinList.getAddPutInCoupon()) {
                PutInRuleModel cvr = cvrList.stream().filter(l -> Objects.equals(l.getID(), item.getCardVoucherRuleID())).findFirst().orElse(null);
                if (cvr == null) {
                    operatingReult = APIClientCode.DataError;
                    break;
                }

                item.setType(cvr.getType());
                APIResponse<PutInCouponManage> initPutResponse = initPutInCoupon(item, cvr, putinList.getMallID(), putinList.getGroupID(), putinList.getShopID(), putinList.getUserID(), putinList.getUserName());
                String thirdKey = String.valueOf(item.getThirdPartyID()) + (item.getThirdPartyItemID() != null ? item.getThirdPartyItemID() : "");
                if (initPutResponse.getCode() != APIClientCode.Success.getCode()) {
                    result.getData().setFailKey(thirdKey);
                    operatingReult = CommonEnum.getEnum(initPutResponse.getCode(), APIClientCode.class);
                    failMessage = operatingReult.getDesc();
                    break;
                }

                PutInEntity thirdEntity = CouponMapping.INSTANCE.mapPutInCouponManageToPutInEntity(initPutResponse.getData());
                result.getData().getItemResult().put(thirdKey, thirdEntity);
                picmAddList.add(initPutResponse.getData());
                item.setID(initPutResponse.getData().getId());
                successPutInList.getAddPutInCoupon().add(item);
            }
        }

        if (operatingReult.getCode() != APIClientCode.Success.getCode()) {
            rollBack(successPutInList);
        }

        shopRelation(putinList, cvrList, operatingReult);
        manageIncludeSupport(result.getData());

        result.setCode(operatingReult.getCode());
        result.setMessage(failMessage != null ? failMessage : operatingReult.getDesc());
        return result;
    }

    /**
     * 投放接口检查入参
     */
    private APIResponse checkParamByPutIn(PutInCouponsParam putinList) {
        APIResponse result = new APIResponse();
        if(putinList.getAddPutInCoupon()==null){
            putinList.setAddPutInCoupon(new ArrayList<>());
        }
        if(putinList.getDeletePutInCoupon()==null){
            putinList.setDeletePutInCoupon(new ArrayList<>());
        }
        if(putinList.getUpdatePutInCoupon()==null){
            putinList.setUpdatePutInCoupon(new ArrayList<>());
        }
        if (putinList == null) {
            return result.setResponse(APIClientCode.DataIsNull, "入参不能为null");
        }

        if (putinList.getAddPutInCoupon().isEmpty() && putinList.getUpdatePutInCoupon().isEmpty() && putinList.getDeletePutInCoupon().isEmpty()) {
            return result.setResponse(APIClientCode.DataIsNull, "新增、修改、删除的投放集合不能为null");
        }

        if ((putinList.getMallID() < 1 && putinList.getGroupID() < 0) || putinList.getUserID() < 1 || putinList.getUserName() == null || putinList.getUserName().isEmpty()) {
            return result.setResponse(APIClientCode.ParamError, "用户或商场信息不完整");
        }

        if (putinList.getMallID() >= 1 && putinList.getGroupID() >= 1) {
            return result.setResponse(APIClientCode.MallWithGroupError, "不支持商场和集团业务一起操作");
        }

        if (putinList.getShopID() >= 1 && putinList.getMallID() < 1) {
            return result.setResponse(APIClientCode.ParamError, "商户券必须要传MallID");
        }

        boolean invalidId = (putinList.getUpdatePutInCoupon() != null && putinList.getUpdatePutInCoupon().stream().anyMatch(l -> l.getID() < 1))
                || (putinList.getDeletePutInCoupon() != null && putinList.getDeletePutInCoupon().stream().anyMatch(l -> l.getID() < 1));
        if (invalidId) {
            return result.setResponse(APIClientCode.ParamError, "修改投放时必须要有投放ID");
        }

        return result;
    }

    /**
     * 检查要投放的投放数据
     */
    private APIResponse<List<PutInCouponEntity>> checkPutListByPutIn(PutInCouponsParam putinList) {
        APIResponse<List<PutInCouponEntity>> result = new APIResponse<>();
        List<PutInCouponEntity> allPutInList = new ArrayList<>();
        if (putinList.getUpdatePutInCoupon() != null) {
            allPutInList.addAll(putinList.getUpdatePutInCoupon());
        }
        if (putinList.getDeletePutInCoupon() != null) {
            allPutInList.addAll(putinList.getDeletePutInCoupon());
        }

        Set<Long> seen = new HashSet<>();
        boolean hasDup = allPutInList.stream().map(PutInCouponEntity::getID).anyMatch(id -> !seen.add(id));
        if (hasDup) {
            return result.setResponse(APIClientCode.ParamError, "删除和修改不能存在相同数据");
        }

        List<Long> allPutIDs = allPutInList.stream().map(PutInCouponEntity::getID).collect(Collectors.toList());
        List<PutInCouponManage> tempPicmList = picmRepo.getListByIDs(putinList.getMallID(), putinList.getGroupID(), allPutIDs);
        boolean hasInvalidState = tempPicmList.stream().anyMatch(l -> l.getState() != State.Normal.getCode());
        if (hasInvalidState) {
            return result.setResponse(APIClientCode.ParamError, "传入的投放数据包含状态异常的投放数据");
        }

        for (PutInCouponEntity putIn : allPutInList) {
            PutInCouponManage tempPicm = tempPicmList.stream().filter(x -> Objects.equals(x.getId(), putIn.getID())).findFirst().orElse(null);
            if (tempPicm == null) {
                continue;
            }
            if (putIn.getCardVoucherRuleID() > 0 && !Objects.equals(putIn.getCardVoucherRuleID(), tempPicm.getCouponCenterRuleID())) {
                return result.setResponse(APIClientCode.ParamError, "传入的投放数据与券模板对应异常");
            }
            putIn.setCardVoucherRuleID(tempPicm.getCouponCenterRuleID());
        }

        allPutInList.addAll(putinList.getAddPutInCoupon());
        if (allPutInList.isEmpty()) {
            return result.setResponse(APIClientCode.ParamError, "传入投放数据全部为无效数据");
        }

        boolean invalidAddData = putinList.getAddPutInCoupon().stream().anyMatch(l -> l.getCardVoucherRuleID() < 1 || l.getStoreCount() < 1);
        if (invalidAddData) {
            return result.setResponse(APIClientCode.ParamError, "券模板标识或投放库存异常");
        }

        if (putinList.getAddPutInCoupon() != null && !putinList.getAddPutInCoupon().isEmpty()) {
            long picID = putinList.getAddPutInCoupon().get(0).getPutInChannelID();
            PutInChannel pic = picRepo.getChannelValue(picID);
            if (pic == null) {
                return result.setResponse(APIClientCode.ParamError, "投放渠道ID错误");
            }
        }

        result.setData(allPutInList);
        return result;
    }

    /**
     * 获取投放操作的券模板数据
     */
    private APIResponse<List<PutInRuleModel>> getRuleList(long mallID, long groupID, long shopID, List<CouponRule> centerRuleList) {
        APIResponse<List<PutInRuleModel>> response = new APIResponse<>();

        if (centerRuleList == null || centerRuleList.isEmpty()) {
            return response.setResponse(APIClientCode.DataError, APIClientCode.DataError.getDesc() + "未获取到对应券模板信息");
        }
        response.setData(new ArrayList<>());

        Map<Integer, List<Long>> ruleLookup = centerRuleList.stream()
                .collect(Collectors.groupingBy(CouponRule::getPlatformType, Collectors.mapping(CouponRule::getPlatformID, Collectors.toList())));

        for (Map.Entry<Integer, List<Long>> item : ruleLookup.entrySet()) {
            List<CardVoucherRule> platformRuleList = ruleGeneralRepo.getListByIDs(item.getKey(), mallID, groupID, shopID, item.getValue());
            if (platformRuleList == null || platformRuleList.isEmpty()) {
                continue;
            }
            List<Long> verifiIds = platformRuleList.stream().map(CardVoucherRule::getVerifiRuleVersionID).collect(Collectors.toList());
            List<VerificationRule> verificationRuleList = verificationRuleRepository.getListByVersionIDs(verifiIds);

            for (CardVoucherRule platformRule : platformRuleList) {
                CouponRule centerRule = centerRuleList.stream()
                        .filter(x -> Objects.equals(x.getPlatformID(), platformRule.getId()) && x.getPlatformType() == item.getKey())
                        .findFirst()
                        .orElse(null);
                if (centerRule == null) {
                    continue;
                }

                VerificationRule verificationRule = verificationRuleList.stream()
                        .filter(x -> Objects.equals(x.getId(), platformRule.getVerifiRuleVersionID()))
                        .findFirst()
                        .orElse(null);

                PutInRuleModel ruleModel = CouponMapping.INSTANCE.mapCardVoucherRuleToPutInRuleModel(platformRule);
                ruleModel.setID(centerRule.getId());
                ruleModel.setRuleNo(centerRule.getRuleNo());
                ruleModel.setPlatformType(item.getKey());
                ruleModel.setJoinShopList(CouponMapping.INSTANCE.mapJoinShopModels(verificationRule == null ? null : verificationRule.getJoinShopList()));

                if (ruleModel.getLevelType() == LevelType.None.getCode()) {
                    ruleModel.setLevelType(LevelType.Mall.getCode());
                }
                if (ruleModel.getCreateLevelType() == CreateLevelType.None.getCode()) {
                    ruleModel.setCreateLevelType(CreateLevelType.OneSelf.getCode());
                }
                if (ruleModel.getActiveStatus() == ActiveStatus.None.getCode()) {
                    ruleModel.setActiveStatus(ActiveStatus.Activated.getCode());
                }

                response.getData().add(ruleModel);
            }
        }

        if (centerRuleList.size() != response.getData().size()) {
            return response.setResponse(APIClientCode.DataError, APIClientCode.DataError.getDesc() + "券模板对应异常");
        }

        return response;
    }

    /**
     * 回滚投放操作
     */
    private APIResponse rollBack(PutInCouponsParam successPutInList) {
        APIResponse response = new APIResponse();

        for (PutInCouponEntity item : successPutInList.getDeletePutInCoupon()) {
            resettingPutInStockRollBack(item, successPutInList.getMallID(), successPutInList.getGroupID(), successPutInList.getUserID(), successPutInList.getUserName());
        }
        for (PutInCouponEntity item : successPutInList.getUpdatePutInCoupon()) {
            operatingPutInRollBack(item, successPutInList.getMallID(), successPutInList.getGroupID(), successPutInList.getUserID(), successPutInList.getUserName());
        }
        for (PutInCouponEntity item : successPutInList.getAddPutInCoupon()) {
            initPutInCouponRollBack(item, successPutInList.getMallID(), successPutInList.getGroupID(), successPutInList.getUserID(), successPutInList.getUserName());
        }
        return response;
    }

    /**
     * 更新商户是否有相关 团购/优惠/活动
     */
    private void shopRelation(PutInCouponsParam putinList, List<PutInRuleModel> cvrList, APIClientCode operatingReult) {
        if (operatingReult.getCode() != APIClientCode.Success.getCode()) {
            return;
        }

        for (PutInCouponEntity item : putinList.getDeletePutInCoupon()) {
            shopRelationService.deleteRelation(item.getPutInChannelID(), item.getID());
            shopRelationTaskRepo.addForDelete(putinList.getMallID(), item.getID(), item.getPutInChannelID());
        }

        for (PutInCouponEntity item : putinList.getAddPutInCoupon()) {
            PutInRuleModel ruleModel = cvrList.stream().filter(x -> Objects.equals(x.getID(), item.getCardVoucherRuleID())).findFirst().orElse(null);
            if (ruleModel == null) {
                continue;
            }

            if (ruleModel.getVerification() != VerificationType.ShopVerification.getCode()
                    || ruleModel.getJoinShopList() == null
                    || ruleModel.getJoinShopList().isEmpty()) {
                continue;
            }

            List<Long> shopIDList = ruleModel.getJoinShopList().stream().map(JoinShopDto::getID).collect(Collectors.toList());
            if (shopIDList.isEmpty()) {
                continue;
            }

            switch ((int) item.getPutInChannelID()) {
                case 2:
                    shopRelationService.updateShopHasActivity(ruleModel, Long.parseLong(String.valueOf(item.getThirdPartyID())), item.getID());
                    break;
                case 3:
                    shopRelationService.updateShopHasPromotion(ruleModel, Long.parseLong(String.valueOf(item.getThirdPartyID())), item.getID());
                    break;
                case 4:
                    shopRelationService.updateShopHasGroupon(ruleModel, Long.parseLong(String.valueOf(item.getThirdPartyID())), item.getID());
                    break;
                default:
                    break;
            }

            shopRelationTaskRepo.add(ruleModel.getMallID(), ruleModel.getID(), ruleModel.getRuleNo(), item.getID(), String.valueOf(item.getThirdPartyID()), shopIDList, item.getPutInChannelID(), 2);
        }
    }

    /**
     * 重置投放库存
     */
    private APIResponse<PutInCouponManage> resettingPutInStock(PutInCouponEntity entity, long mallID, long groupID, long userID, String userName) {
        PutInCouponManage picm = picmRepo.resettingStock(entity, mallID, groupID, userID, userName);
        if (picm == null || picm.getId() < 1) {
            APIResponse<PutInCouponManage> fail = new APIResponse<>();
            fail.setCode(APIClientCode.Failure.getCode());
            fail.setMessage(APIClientCode.Failure.getDesc());
            return fail;
        }

        if (picm.getStoreOverGount() > 0) {
            ruleGeneralRepo.operatingStoreOverGount(picm.getPlatformType(), picm.getCardVoucherRuleID(), picm.getStoreOverGount(), mallID, groupID, userID, userName);
        }

        APIResponse<PutInCouponManage> success = new APIResponse<>();
        success.setCode(APIClientCode.Success.getCode());
        success.setMessage(APIClientCode.Success.getDesc());
        success.setData(picm);
        return success;
    }

    /**
     * 重置投放库存回滚
     */
    public void resettingPutInStockRollBack(PutInCouponEntity entity, long mallID, long groupID, long userID, String userName) {
        PutInCouponManage picm = picmRepo.resettingStockRollBack(entity, mallID, groupID, userID, userName);
        ruleGeneralRepo.operatingStoreOverGount(picm.getPlatformType(), picm.getCardVoucherRuleID(), -entity.getStoreCount(), mallID, groupID, userID, userName);
    }

    /**
     * 修改券库存投放数据
     */
    private APIResponse<PutInCouponManage> operatingPutIn(int platformType, long platformRuleID, PutInCouponEntity entity,
                                                          long mallId, long groupID, long userId, String userName) {
        APIResponse<PutInCouponManage> result = new APIResponse<>();

        if (entity.getStoreCount() > 0) {
            if (ruleGeneralRepo.operatingStoreOverGount(platformType, platformRuleID, -entity.getStoreCount(), mallId, groupID, userId, userName) == null) {
                return result.setResponse(APIClientCode.StockNotEnough);
            }
            result.setData(picmRepo.modifyPutInCoupon(entity, mallId, groupID, userId, userName));
        } else if (entity.getStoreCount() < 0) {
            result.setData(picmRepo.modifyPutInCoupon(entity, mallId, groupID, userId, userName));
            if (result.getData() != null) {
                ruleGeneralRepo.operatingStoreOverGount(platformType, platformRuleID, Math.abs(entity.getStoreCount()), mallId, groupID, userId, userName);
            } else {
                return result.setResponse(APIClientCode.StockNotEnough);
            }
        } else {
            ruleGeneralRepo.operatingStoreOverGount(platformType, platformRuleID, Math.abs(entity.getStoreCount()), mallId, groupID, userId, userName);
            result.setData(picmRepo.modifyPutInCoupon(entity, mallId, groupID, userId, userName));
        }

        return result.setResponse(APIClientCode.Success);
    }

    /**
     * 修改券投放数据回滚
     */
    private void operatingPutInRollBack(PutInCouponEntity entity, long mallId, long groupID, long userId, String userName) {
        int cvrStoreCount = entity.getStoreCount();
        entity.setStoreCount(-entity.getStoreCount());

        PutInCouponManage picm = picmRepo.modifyPutInCoupon(entity, mallId, groupID, userId, userName);
        ruleGeneralRepo.operatingStoreOverGount(picm.getPlatformType(), picm.getCardVoucherRuleID(), cvrStoreCount, mallId, groupID, userId, userName);
    }

    /**
     * 初始化券库存投放
     */
    public APIResponse<PutInCouponManage> initPutInCoupon(PutInCouponEntity entity, PutInRuleModel cvr,
                                                          long mallId, long groupID, long shopID, long userId, String userName) {
        APIResponse<PutInCouponManage> result = new APIResponse<>();
        PutInCouponManage picm = CouponMapping.INSTANCE.mapPutInCouponEntityToPutInCouponManage(entity);
        picm.setCouponCenterRuleID(entity.getCardVoucherRuleID());
        picm.setCardVoucherRuleID(cvr.getPlatformID());

        if (ruleGeneralRepo.operatingStoreOverGount(cvr.getPlatformType(), picm.getCardVoucherRuleID(), -Math.abs(picm.getStoreCount()), mallId, groupID, userId, userName) == null) {
            result.setCode(APIClientCode.StockNotEnough.getCode());
            result.setMessage(APIClientCode.StockNotEnough.getDesc());
            return result;
        }

        picm.setCreateID(userId);
        picm.setCreateName(userName);
        picm.setCreateTime(LocalDateTime.now());
        picm.setState(State.Normal.getCode());
        picm.setUpdateTime(LocalDateTime.now());
        picm.setStoreOverGount(picm.getStoreCount());
        picm.setMallID(mallId);
        picm.setGroupID(cvr.getGroupID());
        picm.setShopID(cvr.getShopID());
        picm.setUpdateID(userId);
        picm.setUpdateName(userName);
        picm.setPlatformType(cvr.getPlatformType());

        picm.setLevelType(cvr.getLevelType());
        picm.setCreateLevelType(cvr.getCreateLevelType());
        picm.setGroupRuleID(cvr.getGroupRuleID());
        picm.setPutInLevelType(PutInLevelType.Mall.getCode());
        if (groupID > 0) {
            picm.setPutInLevelType(PutInLevelType.Group.getCode());
        }
        if (shopID > 0) {
            picm.setPutInLevelType(PutInLevelType.Shop.getCode());
        }

        picmRepo.addPutInCoupon(picm);
        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(APIClientCode.Success.getDesc());
        result.setData(picm);
        return result;
    }

    /**
     * 初始化投放回滚
     */
    public void initPutInCouponRollBack(PutInCouponEntity entity, long mallId, long groupID, long userId, String userName) {
        PutInCouponManage picm = picmRepo.resettingStock(entity, mallId, groupID, userId, userName);
        ruleGeneralRepo.operatingStoreOverGount(picm.getPlatformType(), picm.getCardVoucherRuleID(), Math.abs(entity.getStoreCount()), mallId, groupID, userId, userName);
    }

    /**
     * 券模块支持能力处理
     */
    private void manageIncludeSupport(PutInCouponBatchModel responseModel) {
        if (responseModel == null || responseModel.getItemResult() == null || responseModel.getItemResult().isEmpty()) {
            return;
        }

        List<Integer> platformTypes = responseModel.getItemResult().values().stream().map(PutInEntity::getPlatformType).collect(Collectors.toList());
        List<PlatformConfig> pConfigList = platformConfigRepo.getListByPlatformTypes(platformTypes);
        if (pConfigList == null || pConfigList.isEmpty()) {
            return;
        }

        for (PutInEntity putIn : responseModel.getItemResult().values()) {
            PlatformConfig pConfig = pConfigList.stream().filter(x -> x.getPlatformType() == putIn.getPlatformType()).findFirst().orElse(null);
            if (pConfig != null) {
                putIn.setIncludeSupportList(pConfig.getIncludeSupportList());
            }
        }
    }

    /**
     * 查询投放渠道信息
     */
    public APIResponse<List<QueryPutInChannelModel>> getPutInChannelList(QueryPutInChannelParam request) {
        APIResponse<List<QueryPutInChannelModel>> response = new APIResponse<>();
        List<QueryPutInChannelModel> putChannelList = new ArrayList<>();
        CouponChangeChannelV2 channel = CouponChangeChannelV2.None;

        if (request.getChannelEnumValue() > 0) {
            if (!CommonEnum.isValidEnum(request.getChannelEnumValue(), CouponChangeChannelV2.class)) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }
            channel = CommonEnum.getEnum(request.getChannelEnumValue(), CouponChangeChannelV2.class);
        }

        List<PutInChannel> putInChannelList = picRepo.getListByChannel(channel);
        if (putInChannelList != null && !putInChannelList.isEmpty()) {
            for (PutInChannel item : putInChannelList) {
                QueryPutInChannelModel putInChannel = new QueryPutInChannelModel();
                putInChannel.setChannelEnumValue(item.getChannelEnumValue());
                putInChannel.setChannelNo(item.getChannelNo());
                putInChannel.setID(item.getId());
                putInChannel.setName(item.getName());
                putChannelList.add(putInChannel);
            }
        }

        response.setCode(APIClientCode.Success.getCode());
        response.setData(putChannelList);
        return response;
    }

    /**
     * 根据投放 ID 集合，获取对应的投放信息集合
     */
    public APIResponse<List<GetPutListByIDsModel>> getPutListByIDs(GetPutListByIDsParam request) {
        APIResponse<List<GetPutListByIDsModel>> response = new APIResponse<>();

        if (request == null || (request.getMallID() <= 0 && request.getGroupID() <= 0)
                || request.getPICMIDList() == null || request.getPICMIDList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        if (request.getMallID() > 0 && request.getGroupID() > 0) {
            response.setCode(APIClientCode.MallWithGroupError.getCode());
            response.setMessage(APIClientCode.MallWithGroupError.getDesc());
            return response;
        }

        List<PutInCouponManage> picmList = picmRepo.getListByIDs(request.getMallID(), request.getGroupID(), request.getPICMIDList());
        if (picmList == null || picmList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        response.setData(CouponMapping.INSTANCE.mapPutInCouponManageListToGetPutListByIDsModelList(picmList));
        return response;
    }
}
