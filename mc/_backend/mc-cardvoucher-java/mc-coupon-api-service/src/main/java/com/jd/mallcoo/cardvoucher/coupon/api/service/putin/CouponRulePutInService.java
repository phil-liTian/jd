package com.jd.mallcoo.cardvoucher.coupon.api.service.putin;

import com.jd.mallcoo.cardvoucher.clientcode.common.CommonEnum;
import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.common.vo.ResponseBuilder;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys.ShopActivityRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys.ShopGrouponRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys.ShopPromotionRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.PutInCouponManageMapping;
import com.jd.mallcoo.cardvoucher.coupon.api.service.othersys.OtherSysService;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.PutInCouponsParam;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.PutInCouponBatchModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.mysql.cj.util.StringUtils;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.math.NumberUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 券模板投放服务
 * 对应 C#: Mc.Coupon.API.Service.PutIn.CouponRulePutInService
 */
@Slf4j
@Service
public class CouponRulePutInService {

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRepository;

    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

//    @Autowired
//    private ShopPromotionRepository shopPromotionRepository;
//
//    @Autowired
//    private ShopGrouponRepository shopGrouponRepository;
//
//    @Autowired
//    private ShopActivityRepository shopActivityRepository;

    @Autowired
    private OtherSysService otherSysService;

    /**
     * 投放批量接口，支持新增投放，修改投放，删除投放
     *
     * @param putinList 投放参数
     * @return 投放结果
     */
    public APIResponse<PutInCouponBatchModel> putInCouponBatch(PutInCouponsParam putinList) {
        // 校验模型
        if (putinList == null) {
            return APIResponse.fail(APIClientCode.DataIsNull.getCode(), APIClientCode.DataIsNull.getDesc());
        }

        // 数据为空
        if ((putinList.getAddPutInCoupon() == null || putinList.getAddPutInCoupon().isEmpty())
                && (putinList.getUpdatePutInCoupon() == null || putinList.getUpdatePutInCoupon().isEmpty())
                && (putinList.getDeletePutInCoupon() == null || putinList.getDeletePutInCoupon().isEmpty())) {
            return APIResponse.fail(APIClientCode.DataIsNull.getCode(), APIClientCode.DataIsNull.getDesc());
        }

        // 用户或者商场信息不完整
        if (putinList.getMallID() < 1 || putinList.getUserID() < 1
                || putinList.getUserName() == null || putinList.getUserName().isEmpty()) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 修改数据，必须有putinid
        if (putinList.getUpdatePutInCoupon() != null &&
                putinList.getUpdatePutInCoupon().stream().anyMatch(l -> l.getId() < 1)) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }
        if (putinList.getDeletePutInCoupon() != null &&
                putinList.getDeletePutInCoupon().stream().anyMatch(l -> l.getId() < 1)) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 检查数据
        List<PutInCouponEntity> allPutInList = new ArrayList<>();
        if (putinList.getUpdatePutInCoupon() != null) {
            allPutInList.addAll(putinList.getUpdatePutInCoupon());
        }
        if (putinList.getDeletePutInCoupon() != null) {
            allPutInList.addAll(putinList.getDeletePutInCoupon());
        }

        // 删除和修改存在重复数据
        Set<Long> ids = allPutInList.stream().map(PutInCouponEntity::getId).collect(Collectors.toSet());
        if (ids.size() < allPutInList.size()) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 判断投放数据及其对应券模板数据是否正常
        List<Long> putInIds = allPutInList.stream()
                .map(PutInCouponEntity::getId)
                .collect(Collectors.toList());

        List<PutInCouponManage> tempPicmList = putInCouponManageRepository.getList(putinList.getMallID(), putInIds);

        // 检查是否有状态异常的数据
        boolean hasInvalidState = tempPicmList.stream()
                .anyMatch(l -> l.getState() != State.Normal.getCode());

        if (hasInvalidState) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), "传入的投放数据包含状态异常的投放数据");
        }

        // 构建ID到投放数据的映射，提高查询效率
        Map<Long, PutInCouponManage> picmMap = tempPicmList.stream()
                .collect(Collectors.toMap(
                        PutInCouponManage::getId,
                        picm -> picm,
                        (existing, replacement) -> existing
                ));

        // 判断投放跟券模板所属关系是否正确
        for (PutInCouponEntity putIn : allPutInList) {
            PutInCouponManage tempPicm = picmMap.get(putIn.getId());
            if (tempPicm == null) {
                continue;
            }
            // 如果传入券模板ID，则判断是否匹配，如果没传入，则自动赋值券模板ID
            if (putIn.getCardVoucherRuleID() > 0 && putIn.getCardVoucherRuleID() != tempPicm.getCardVoucherRuleID()) {
                return APIResponse.fail(APIClientCode.ParamError.getCode(), "传入的投放数据与券模板对应异常");
            }
            putIn.setCardVoucherRuleID(tempPicm.getCardVoucherRuleID());
        }

        allPutInList.addAll(putinList.getAddPutInCoupon());

        // 数据基本格式校验
        if (putinList.getAddPutInCoupon() != null &&
                putinList.getAddPutInCoupon().stream().anyMatch(l -> l.getCardVoucherRuleID() < 1 || l.getStoreCount() < 1)) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        //检验库存操作是否可能成功

        //先取出所有需要操作的券模板ID和库存信息
        Map<Long, Integer> dictCoupon = new HashMap<>();//储存的是卡券ID和当前库存

        List<Long> rulelist = allPutInList.stream()
                .map(l -> l.getCardVoucherRuleID())
                .collect(Collectors.toList());

        List<CardVoucherRule> cvrList = cardVoucherRuleRepository.getListForPutIn(rulelist, putinList.getMallID());
        var result = new APIResponse<PutInCouponBatchModel>();
        PutInCouponBatchModel putInCouponBatchModel = new PutInCouponBatchModel();
        putInCouponBatchModel.setItemResult(new HashMap<>());
        result.setData(putInCouponBatchModel);
        //遍历，初始化dictCoupon
        for (CardVoucherRule item : cvrList) {
            PutInCouponEntity tempFailItem = allPutInList.stream()
                    .filter(l -> l.getCardVoucherRuleID().equals(item.getId()))
                    .findFirst()
                    .orElse(null);
            tempFailItem.setType(item.getType());
            if (item.getState() != State.Normal.getCode()) {//出现已被删除的券模板
                result.getData().setFailKey(tempFailItem.getThirdPartyID().toString() +
                        (tempFailItem.getThirdPartyItemID() != null ? tempFailItem.getThirdPartyItemID().toString() : null));
                result.setCode(APIClientCode.CouponDelete.getCode());
                result.setMessage(APIClientCode.CouponDelete.getDesc());
                return result;
            }
            dictCoupon.put(item.getId(), item.getStoreOverCount());
        }

        //如果是新增，不支持新增库存为负数
        if (putinList.getAddPutInCoupon().stream().anyMatch(l -> l.getStoreCount() < 1)) {//出现新增为负的库存
            var tempFailItem = putinList.getAddPutInCoupon().stream()
                    .filter(l -> l.getStoreCount() < 1)
                    .findFirst()
                    .orElse(null);
            result.getData().setFailKey(tempFailItem.getThirdPartyID().toString() +
                    (tempFailItem.getThirdPartyItemID() != null ? tempFailItem.getThirdPartyItemID().toString() : null));
            result.setCode(APIClientCode.ParamError.getCode());
            result.setMessage("新增投放库存不能为负数");
            return result;
        }

        //计算删除回收的当前库存
        if (putinList.getDeletePutInCoupon().size() > 0) {//存在删除的
            List<Long> deleteRuleIds = putinList.getDeletePutInCoupon().stream()
                    .map(l -> l.getId())
                    .collect(Collectors.toList());
            List<PutInCouponManage> picmList = putInCouponManageRepository.getListForDeletePutIn(deleteRuleIds, putinList.getMallID());
            for (PutInCouponEntity item : putinList.getDeletePutInCoupon()) {//附加剩余库存，放入模型中
                PutInCouponManage picmItem = picmList.stream()
                        .filter(l -> item.getId().equals(l.getId()))
                        .findFirst()
                        .orElse(null);
                item.setStoreCount(-picmItem.getStoreOverGount());
            }
        }

        for (PutInCouponEntity item : allPutInList) {
            dictCoupon.put(item.getCardVoucherRuleID(),
                    dictCoupon.getOrDefault(item.getCardVoucherRuleID(), 0) - item.getStoreCount());
        }

        //判断投放之后是否会出现库存不足的情况
        if (dictCoupon.entrySet().stream().anyMatch(entry -> entry.getValue() < 0)) {
            //经过本次投放之后，当前会出现库存不足
            Long negativeKey = dictCoupon.entrySet().stream()
                    .filter(entry -> entry.getValue() < 0)
                    .findFirst()
                    .get()
                    .getKey();
            PutInCouponEntity tempFailItem = allPutInList.stream()
                    .filter(l -> l.getCardVoucherRuleID().equals(negativeKey))
                    .findFirst()
                    .orElse(null);
            result.getData().setFailKey(tempFailItem.getThirdPartyID().toString() +
                    (tempFailItem.getThirdPartyItemID() != null ? tempFailItem.getThirdPartyItemID().toString() : null));
            result.setCode(APIClientCode.StockNotEnough.getCode());
            result.setMessage(APIClientCode.StockNotEnough.getDesc());
            return result;
        }


        // 执行结果
        PutInCouponsParam successPutInList = new PutInCouponsParam();
        successPutInList.setMallID(putinList.getMallID());
        successPutInList.setUserID(putinList.getUserID());
        successPutInList.setUserName(putinList.getUserName());
        successPutInList.setAddPutInCoupon(new ArrayList<>());
        successPutInList.setUpdatePutInCoupon(new ArrayList<>());
        successPutInList.setDeletePutInCoupon(new ArrayList<>());

        int operatingResult = APIClientCode.Success.getCode();
        String failMessage = null;

        // 1、执行删除
        if (putinList.getDeletePutInCoupon() != null) {
            for (PutInCouponEntity item : putinList.getDeletePutInCoupon()) {
                APIResponse<PutInCouponManage> resettingPutInResponse = resettingPutInStock(
                        item, putinList.getMallID(), putinList.getUserID(), putinList.getUserName());
                String thirdKey = item.getThirdPartyID().toString() + (item.getThirdPartyItemID() != null ? item.getThirdPartyItemID().toString() : null);
                if (resettingPutInResponse.getCode() != APIClientCode.Success.getCode()) {
                    result.getData().setFailKey(thirdKey);
                    failMessage = resettingPutInResponse.getMessage();
                    operatingResult = resettingPutInResponse.getCode();
                    break;
                } else {
                    var thirdEntity = PutInCouponManageMapping.INSTANCE.toPutInEntity(resettingPutInResponse.getData());
                    thirdEntity.setPutInID(resettingPutInResponse.getData().getId());
                    result.getData().getItemResult().put(thirdKey, thirdEntity);//增加数据
                }
                successPutInList.getDeletePutInCoupon().add(item);
            }
        }

        // 2、执行更新
        if (operatingResult == APIClientCode.Success.getCode()) {

            //查询出当前投放信息
            List<PutInCouponManage> putManeList = new ArrayList<>();
            if (putinList.getUpdatePutInCoupon() != null && putinList.getUpdatePutInCoupon().size() > 0) {
                var putIdList = putinList.getUpdatePutInCoupon().stream().map(o -> o.getId()).toList();
                putManeList = putInCouponManageRepository.getListByIDs(putIdList);
            }
            for (PutInCouponEntity item : putinList.getUpdatePutInCoupon().stream()
                    .sorted(Comparator.comparingInt(PutInCouponEntity::getStoreCount))
                    .collect(Collectors.toList())) {
                var putManage = putManeList.stream().filter(x -> x.getId() == item.getId().longValue()).findFirst().orElse(null);

                APIResponse<PutInCouponManage> operatingPutInResponse = operatingPutIn(
                        item, putinList.getMallID(), putinList.getUserID(), putinList.getUserName());
                String thirdKey = item.getThirdPartyID().toString() + (item.getThirdPartyItemID() != null ? item.getThirdPartyItemID().toString() : null);
                if (operatingPutInResponse.getCode() != APIClientCode.Success.getCode()) {
                    result.getData().setFailKey(thirdKey);
                    failMessage = operatingPutInResponse.getMessage();
                    operatingResult = operatingPutInResponse.getCode();
                    break;
                } else {
                    var thirdEntity = PutInCouponManageMapping.INSTANCE.toPutInEntity(operatingPutInResponse.getData());
                    thirdEntity.setPutInID(operatingPutInResponse.getData().getId());
                    result.getData().getItemResult().put(thirdKey, thirdEntity);//增加数据
                }
                item.setIsEDMaxGetInfinite(putManage.isEDMaxGetInfinite());
                item.setIsEPMaxGetInfinite(putManage.isEPMaxGetInfinite());
                item.setIsEPEDMaxGetInfinite(putManage.getIsEPEDMaxGetInfinite());
                item.setEPMaxGet(putManage.getEpMaxGet());
                item.setEDMaxGet(putManage.getEdMaxGet());
                item.setEPEDMaxGet(putManage.getEpedMaxGet());
                successPutInList.getUpdatePutInCoupon().add(item);
            }
        }

        // 3、执行新增
        if (operatingResult == APIClientCode.Success.getCode()) {
            for (PutInCouponEntity item : putinList.getAddPutInCoupon()) {
                CardVoucherRule cvr = cvrList.stream().filter(l -> l.getId() == item.getCardVoucherRuleID().longValue()).findFirst().orElse(null);
                if (item.getType().equals(CardVoucherType.None.getCode())) {
                    item.setType(cvr.getType());
                }

                APIResponse<PutInCouponManage> initPutResponse = initPutInCoupon(
                        item, putinList.getMallID(), putinList.getUserID(), putinList.getUserName());
                String thirdKey = item.getThirdPartyID().toString() + (item.getThirdPartyItemID() != null ? item.getThirdPartyItemID().toString() : null);
                if (initPutResponse.getCode() != APIClientCode.Success.getCode()) {
                    result.getData().setFailKey(thirdKey);
                    failMessage = initPutResponse.getMessage();
                    operatingResult = initPutResponse.getCode();
                    break;
                }else{
                    var thirdEntity = PutInCouponManageMapping.INSTANCE.toPutInEntity(initPutResponse.getData());
                    thirdEntity.setPutInID(initPutResponse.getData().getId());
                    result.getData().getItemResult().put(thirdKey, thirdEntity);//增加数据
                }
                item.setId(initPutResponse.getData().getId());
                successPutInList.getAddPutInCoupon().add(item);
            }
        }

        // 回滚投放操作（前面有投放失败的）
        if (operatingResult != APIClientCode.Success.getCode()) {
            rollBack(successPutInList);
        }

        // 更新商户是否有相关团购/优惠/活动
        shopRelation(putinList, operatingResult);


        result.setCode(operatingResult);
        result.setMessage(StringUtils.isNullOrEmpty(failMessage)? CommonEnum.getEnum(operatingResult,APIClientCode.class).getDesc() :failMessage);
        return result;
    }

    /**
     * 回滚投放操作
     */
    private ResultVO<Void> rollBack(PutInCouponsParam successPutInList) {
        // 执行逆操作
        if (successPutInList.getDeletePutInCoupon() != null) {
            for (PutInCouponEntity item : successPutInList.getDeletePutInCoupon()) {
                resettingPutInStockRollBack(item, successPutInList.getMallID(),
                        successPutInList.getUserID(), successPutInList.getUserName());
            }
        }

        if (successPutInList.getUpdatePutInCoupon() != null) {
            for (PutInCouponEntity item : successPutInList.getUpdatePutInCoupon()) {
                operatingPutInRollBack(item, successPutInList.getMallID(),
                        successPutInList.getUserID(), successPutInList.getUserName());
            }
        }

        if (successPutInList.getAddPutInCoupon() != null) {
            for (PutInCouponEntity item : successPutInList.getAddPutInCoupon()) {
                initPutInCouponRollBack(item, successPutInList.getMallID(),
                        successPutInList.getUserID(), successPutInList.getUserName());
            }
        }

        return ResponseBuilder.success();
    }

    /**
     * 更新商户是否有相关团购/优惠/活动
     */
    private void shopRelation(PutInCouponsParam putinList, int operatingResult) {
        if (operatingResult != APIClientCode.Success.getCode()) {
            return;
        }

        if (putinList.getDeletePutInCoupon() != null) {
            for (PutInCouponEntity item : putinList.getDeletePutInCoupon()) {
                switch ((int) item.getPutInChannelID()) {
                    case 3:
                        // 通过投放ID删除优惠与商户的关系数据
//                        shopPromotionRepository.deleteByPICMID(item.getId());
                        break;
                    case 4:
                        // 通过投放ID删除团购与商户的关系数据
//                        shopGrouponRepository.deleteByPICMID(item.getId());
                        break;
                    case 2:
                        // 通过投放ID删除活动与商户的关系数据
//                        shopActivityRepository.deleteByPICMID(item.getId());
                        break;
                }
            }
        }

        if (putinList.getAddPutInCoupon() != null) {
            for (PutInCouponEntity item : putinList.getAddPutInCoupon()) {
                // 更新商户是否存在优惠及团购
                long thirdPartyID = NumberUtils.toLong(item.getThirdPartyID().toString(), 0L);
                switch ((int) item.getPutInChannelID()) {
                    case 2:
                        otherSysService.updateShopHasActivity(putinList.getMallID(),
                                item.getCardVoucherRuleID(), true,
                                thirdPartyID, item.getId());
                        break;
                    case 3:
                        otherSysService.updateShopHasPromotion(putinList.getMallID(),
                                item.getCardVoucherRuleID(), true,
                                thirdPartyID, item.getId());
                        break;
                    case 4:
                        otherSysService.updateShopHasGroupon(putinList.getMallID(),
                                item.getCardVoucherRuleID(), true,
                                thirdPartyID, item.getId());
                        break;
                }
            }
        }
    }

    /**
     * 重置投放的库存
     */
    public APIResponse<PutInCouponManage> resettingPutInStock(PutInCouponEntity entity, long mallID, long userID, String userName) {
        // 重置库存
        PutInCouponManage data = putInCouponManageRepository.resettingStock(entity, mallID, userID, userName);

        // 判断是否重置成功
        if (data == null || data.getId() < 1) {
            return APIResponse.fail(APIClientCode.Failure.getCode(), APIClientCode.Failure.getDesc());
        }

        if (data.getStoreOverGount() > 0) {
            cardVoucherRuleRepository.operatingStoreOverGount(data.getCardVoucherRuleID(),
                    data.getStoreOverGount(), mallID, userID, userName);
        }

        return APIResponse.success(data);
    }

    /**
     * 重置投放的库存回滚
     */
    public void resettingPutInStockRollBack(PutInCouponEntity entity, long mallID, long userID, String userName) {
        // 重置库存回滚
        putInCouponManageRepository.resettingStockRollBack(entity, mallID, userID, userName);
        cardVoucherRuleRepository.operatingStoreOverGount(entity.getCardVoucherRuleID(),
                -entity.getStoreCount(), mallID, userID, userName);
    }

    /**
     * 修改券库存投放数据
     */
    public APIResponse<PutInCouponManage> operatingPutIn(PutInCouponEntity entity, long mallID, long userID, String userName) {
        APIResponse<PutInCouponManage> result = new APIResponse<>();

        // 循环操作投放库存
        if (entity.getStoreCount() > 0) {
            // 对模板数据中的可用库存进行操作，并判断是否操作成功
            if (cardVoucherRuleRepository.operatingStoreOverGount(entity.getCardVoucherRuleID(),
                    -entity.getStoreCount().intValue(), mallID, userID, userName) == null) {
                result.setCode(APIClientCode.StockNotEnough.getCode());
                result.setMessage(APIClientCode.StockNotEnough.getDesc());
                return result;
            }

            // 操作投放库存
            result.setData(putInCouponManageRepository.modifyPutInCoupon(entity, mallID, userID, userName));
        } else if (entity.getStoreCount() < 0) {
            // 操作投放库存
            result.setData(putInCouponManageRepository.modifyPutInCoupon(entity, mallID, userID, userName));
            if (result.getData() != null) {
                // 对模板数据中的可用库存进行操作
                cardVoucherRuleRepository.operatingStoreOverGount(entity.getCardVoucherRuleID(),
                        Math.abs(entity.getStoreCount()), mallID, userID, userName);
            } else {
                result.setCode(APIClientCode.StockNotEnough.getCode());
                result.setMessage(APIClientCode.StockNotEnough.getDesc());
                return result;
            }
        } else if (entity.getStoreCount() == 0) {
            // 操作投放库存
            cardVoucherRuleRepository.operatingStoreOverGount(entity.getCardVoucherRuleID(),
                    Math.abs(entity.getStoreCount()), mallID, userID, userName);
            result.setData(putInCouponManageRepository.modifyPutInCoupon(entity, mallID, userID, userName));
        }

        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(APIClientCode.Success.getDesc());
        return result;
    }

    /**
     * 修改券投放数据回滚
     */
    public void operatingPutInRollBack(PutInCouponEntity entity, long mallID, long userID, String userName) {
        // 对模板数据中的可用库存进行操作
        cardVoucherRuleRepository.operatingStoreOverGount(entity.getCardVoucherRuleID(),
                entity.getStoreCount(), mallID, userID, userName);

        entity.setStoreCount(-entity.getStoreCount().intValue());
        // 操作投放库存
        putInCouponManageRepository.modifyPutInCoupon(entity, mallID, userID, userName);
    }

    /**
     * 初始化券库存投放
     */
    public APIResponse<PutInCouponManage> initPutInCoupon(PutInCouponEntity entity, long mallID, long userID, String userName) {
        APIResponse<PutInCouponManage> result = new APIResponse<>();

        // 把DTO对象转换为内部实体
        PutInCouponManage picm = PutInCouponManageMapping.INSTANCE.toPutInCouponManage(entity);

        // 对模板数据中的可用库存进行操作，并判断是否操作成功
        if (cardVoucherRuleRepository.operatingStoreOverGount(picm.getCardVoucherRuleID(),
                -Math.abs(picm.getStoreCount()), picm.getMallID(), userID, userName) == null) {
            result.setCode(APIClientCode.StockNotEnough.getCode());
            result.setMessage(APIClientCode.StockNotEnough.getDesc());
            return result;
        }

        picm.setCreateID(userID);
        picm.setCreateName(userName);
        picm.setCreateTime(LocalDateTime.now());
        picm.setState(State.Normal.getCode());
        picm.setUpdateTime(LocalDateTime.now());
        picm.setStoreOverGount(picm.getStoreCount());
        // 补充数据
        picm.setMallID(mallID);
        picm.setUpdateID(userID);
        picm.setUpdateName(userName);
        // 券中心
        picm.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE); // CouponBusiness.PLATFORMTYPE_VALUE

        // 开始投放
        putInCouponManageRepository.addPutInCoupon(picm);

        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(APIClientCode.Success.getDesc());
        result.setData(picm);
        return result;
    }

    /**
     * 初始化投放回滚
     */
    public void initPutInCouponRollBack(PutInCouponEntity entity, long mallID, long userID, String userName) {
        // 恢复库存
        cardVoucherRuleRepository.operatingStoreOverGount(entity.getCardVoucherRuleID(),
                Math.abs(entity.getStoreCount()), mallID, userID, userName);
        // 重置库存
        putInCouponManageRepository.resettingStock(entity, mallID, userID, userName);
    }
}
