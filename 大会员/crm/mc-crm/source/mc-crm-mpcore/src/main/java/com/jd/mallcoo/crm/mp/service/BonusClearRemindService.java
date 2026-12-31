package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.enums.BonusClearRemindInformEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.GetDetailByBonusPoolRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusClearRemindRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRemindDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRemindItemDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.GetBonusClearRemindDetailDTO;
import com.jd.mallcoo.crm.mp.objmapping.BonusClearRemindInformMapping;
import com.jd.mallcoo.crm.mp.repository.BonusClearRemindInformItemRepository;
import com.jd.mallcoo.crm.mp.repository.BonusClearRemindInformRepository;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInformItem;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 积分清零提醒Service
 *
 * @author gelian
 * @date 2020/9/4 15:28
 */
@Service
public class BonusClearRemindService {

    @Autowired
    private BonusClearRemindService bonusClearRemindService;

    @Autowired
    private BonusClearRemindInformRepository bonusClearRemindInformRepository;

    @Autowired
    private BooleanIntegerMapper booleanIntegerMapper;

    @Autowired
    private BonusRuleService bonusRuleService;

    @Autowired
    private BonusClearRemindInformItemRepository bonusClearRemindInformItemRepository;

    //region 获取积分清零提醒信息

    /**
     * 获取积分清零提醒信息
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<GetBonusClearRemindDetailDTO> getDetailByBonusPool(GetDetailByBonusPoolRequest request) {
        if (request.getProjectId() == null) {
            request.setProjectId(0L);
        }
        BizResult checkIdResult = bonusRuleService.checkId(request.getProjectId(), request.getBonusPoolId());
        if (checkIdResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return checkIdResult;
        }
        request.setBonusPoolId(bonusRuleService.getBonusPoolId(request.getProjectId(), request.getBonusPoolId()));
        GetBonusClearRemindDetailDTO getBonusClearRemindDTO = new GetBonusClearRemindDetailDTO();

        if (!request.getProjectId().equals(0L)) {
            BonusClearRemindDTO remindBonusPoolDTO = BonusClearRemindInformMapping.INSTANCE.toDTO(getRemind(request.getGroupId(), request.getBonusPoolId(), 0L));
            List<BonusClearRemindItemDTO> bonusClearRemindItemList0 = new ArrayList<>();
            if (remindBonusPoolDTO.getIsOpenRemind()) {
                List<BonusClearRemindInformItem> listBonusClearRemindInformItem0 = bonusClearRemindInformItemRepository.getBonusClearRemindInformItem(remindBonusPoolDTO.getId());
                if (!CollectionUtils.isEmpty(listBonusClearRemindInformItem0)) {
                    for (var objRemindItem : listBonusClearRemindInformItem0) {
                        BonusClearRemindItemDTO remindItemDTO = new BonusClearRemindItemDTO();
                        remindItemDTO.setBonusClearDay(objRemindItem.getBonusClearDay());
                        remindItemDTO.setSendMsgTime(objRemindItem.getSendMsgTime());
                        bonusClearRemindItemList0.add(remindItemDTO);
                    }
                } else {
                    BonusClearRemindItemDTO remindItemDTO = new BonusClearRemindItemDTO();
                    remindItemDTO.setBonusClearDay(remindBonusPoolDTO.getBonusClearDay());
                    remindItemDTO.setSendMsgTime(remindBonusPoolDTO.getSendMsgTime());
                    bonusClearRemindItemList0.add(remindItemDTO);
                }
            }

            remindBonusPoolDTO.setBonusClearRemindItemList(bonusClearRemindItemList0);
            getBonusClearRemindDTO.setBonusClearBonusPoolRemind(remindBonusPoolDTO);
        }

        BonusClearRemindDTO remindDTO = BonusClearRemindInformMapping.INSTANCE.toDTO(getRemind(request.getGroupId(), request.getBonusPoolId(), request.getProjectId()));
        BonusClearRemindDTO informDTO = BonusClearRemindInformMapping.INSTANCE.toDTO(getInform(request));

        List<BonusClearRemindItemDTO> bonusClearRemindItemList = new ArrayList<>();
        if (!remindDTO.getId().equals(0L)) {
            List<BonusClearRemindInformItem> listBonusClearRemindInformItem = bonusClearRemindInformItemRepository.getBonusClearRemindInformItem(remindDTO.getId());
            if (!CollectionUtils.isEmpty(listBonusClearRemindInformItem)) {
                for (var objRemindItem : listBonusClearRemindInformItem) {
                    BonusClearRemindItemDTO remindItemDTO = new BonusClearRemindItemDTO();
                    remindItemDTO.setBonusClearDay(objRemindItem.getBonusClearDay());
                    remindItemDTO.setSendMsgTime(objRemindItem.getSendMsgTime());
                    bonusClearRemindItemList.add(remindItemDTO);
                }
            } else {
                BonusClearRemindItemDTO remindItemDTO = new BonusClearRemindItemDTO();
                remindItemDTO.setBonusClearDay(remindDTO.getBonusClearDay());
                remindItemDTO.setSendMsgTime(remindDTO.getSendMsgTime());
                bonusClearRemindItemList.add(remindItemDTO);
            }
        }

        remindDTO.setBonusClearRemindItemList(bonusClearRemindItemList);
        getBonusClearRemindDTO.setBonusClearRemind(remindDTO);
        getBonusClearRemindDTO.setBonusClearInform(informDTO);

        if (request.getProjectId().equals(0L)) {
            getBonusClearRemindDTO.setBonusClearBonusPoolRemind(remindDTO);
        }

        return new BizResult<>(getBonusClearRemindDTO);
    }

    /**
     * 获取积分清零提醒实体
     *
     * @param groupId
     * @return
     */
    private BonusClearRemindInform getRemind(Long groupId, Long bonusPoolid, Long projectId) {
        BonusClearRemindInform bonusClearRemind = bonusClearRemindInformRepository.getDetailByBonusPool(groupId, bonusPoolid, projectId, BonusClearRemindInformEnum.REMIND.getCode());
        if (bonusClearRemind == null) {
            bonusClearRemind = packageBonusClearRemindInform(groupId, bonusPoolid, projectId, BonusClearRemindInformEnum.REMIND);
            bonusClearRemindInformRepository.insert(bonusClearRemind);
        }


        return bonusClearRemind;
    }

    /**
     * 获取积分清零通知实体
     *
     * @param request
     * @return
     */
    private BonusClearRemindInform getInform(GetDetailByBonusPoolRequest request) {
        BonusClearRemindInform bonusClearRemind = bonusClearRemindInformRepository.getDetailByBonusPool(request.getGroupId(), request.getBonusPoolId(), 0L, BonusClearRemindInformEnum.INFORM.getCode());
        if (bonusClearRemind == null) {
            bonusClearRemind = packageBonusClearRemindInform(request.getGroupId(), request.getBonusPoolId(), 0, BonusClearRemindInformEnum.INFORM);
            bonusClearRemindInformRepository.insert(bonusClearRemind);
        }

        return bonusClearRemind;
    }

    /**
     * 组装积分清零提醒规则实体
     *
     * @param groupId
     * @param bcrType
     * @return
     */
    private BonusClearRemindInform packageBonusClearRemindInform(long groupId, long bonusPoolId, long projectId, BonusClearRemindInformEnum bcrType) {
        BonusClearRemindInform bonusClearRemind = new BonusClearRemindInform();
        bonusClearRemind.setGroupId(groupId);
        bonusClearRemind.setProjectId(projectId);
        bonusClearRemind.setBonusPoolId(bonusPoolId);
        bonusClearRemind.setBcrtype(bcrType.getCode());
        bonusClearRemind.setBonusClearDay(0);
        bonusClearRemind.setSendMsgTime(null);
        bonusClearRemind.setIsProjectAloneSetting(0);
        if (projectId == 0) {
            bonusClearRemind.setIsOpenRemind(0);
        } else {
            bonusClearRemind.setIsOpenRemind(1);
        }
        bonusClearRemind.setId(0L);
        return bonusClearRemind;
    }
    //endregion


    //region 积分清零提醒通知规则编辑

    /**
     * 编辑积分清零规则提醒配置
     *
     * @param request 接口入参
     * @return
     */
    public BizResult updateRemindInform(UpdateBonusClearRemindRequest request) {
        if (request.getProjectId() == null) {
            request.setProjectId(0L);
        }
        BizResult checkIdResult = bonusRuleService.checkId(request.getProjectId(), request.getBonusPoolId());
        if (checkIdResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return checkIdResult;
        }

        request.setBonusPoolId(bonusRuleService.getBonusPoolId(request.getProjectId(), request.getBonusPoolId()));

        List<BonusClearRemindInformItem> bonusClearRemindInformItemList = new ArrayList<>();
        //积分清零提醒修改校验
        BizResult<BonusClearRemindInform> checkRemindResult = checkUpdateRemind(request, bonusClearRemindInformItemList);
        if (checkRemindResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return new BizResult(checkRemindResult.getBizCode(), checkRemindResult.getMsg());
        }

        //积分清零通知修改校验
        BizResult<BonusClearRemindInform> checkInformResult = checkUpdateInform(request);
        if (checkInformResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return new BizResult(checkInformResult.getBizCode(), checkInformResult.getMsg());
        }
        bonusClearRemindService.update(checkRemindResult.getData(), checkInformResult.getData(), bonusClearRemindInformItemList);
        
        return new BizResult();
    }

    /**
     * 积分清零提醒修改校验
     *
     * @param request
     * @return
     */
    private BizResult<BonusClearRemindInform> checkUpdateRemind(UpdateBonusClearRemindRequest request, List<BonusClearRemindInformItem> bonusClearRemindInformItemList) {
        LocalDateTime myBonusClearRemind_HHRes = getSendMsgTime(request.getBonusClearRemind().getIsOpenRemind(), request.getBonusClearRemind().getSendMsgTime());

        //获取要修改的积分清零提醒实体并做对应处理
        BonusClearRemindInform bonusClearRemind = bonusClearRemindInformRepository.getDetailByBonusPool(request.getGroupId(), request.getBonusPoolId(), request.getProjectId(), BonusClearRemindInformEnum.REMIND.getCode());
        if (bonusClearRemind == null) {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        if (request.getBonusClearRemind().getIsOpenRemind() && request.getProjectId().equals(0L) && CollectionUtils.isEmpty(request.getBonusClearRemind().getBonusClearRemindItemList())) {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }

        if (request.getBonusClearRemind().getIsOpenRemind() && bonusClearRemind.getIsProjectAloneSetting().equals(1) && !request.getProjectId().equals(0L) && CollectionUtils.isEmpty(request.getBonusClearRemind().getBonusClearRemindItemList())) {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }

        for (var item : request.getBonusClearRemind().getBonusClearRemindItemList()) {
            BonusClearRemindInformItem insertRemindInformItem = new BonusClearRemindInformItem();
            insertRemindInformItem.setBonusClearDay(item.getBonusClearDay());
            insertRemindInformItem.setSendMsgTime(item.getSendMsgTime());
            insertRemindInformItem.setBcriId(bonusClearRemind.getId());
            bonusClearRemindInformItemList.add(insertRemindInformItem);
        }

        bonusClearRemind.setBonusClearDay(request.getBonusClearRemind().getBonusClearDay());
        bonusClearRemind.setSendMsgTime(myBonusClearRemind_HHRes);
        bonusClearRemind.setIsOpenRemind(booleanIntegerMapper.booleanToInteger(request.getBonusClearRemind().getIsOpenRemind()));
        bonusClearRemind.setIsProjectAloneSetting(booleanIntegerMapper.booleanToInteger(request.getBonusClearRemind().getIsProjectAloneSetting()));


        return new BizResult<>(bonusClearRemind);
    }

    /**
     * 积分清零通知修改校验
     *
     * @param request
     * @return
     */
    private BizResult<BonusClearRemindInform> checkUpdateInform(UpdateBonusClearRemindRequest request) {
        LocalDateTime myBonusClearRemind_HHRes = getSendMsgTime(request.getBonusClearInform().getIsOpenRemind(), request.getBonusClearInform().getSendMsgTime());

        //获取要修改的积分清零提醒实体并做对应处理
        BonusClearRemindInform bonusClearRemind = bonusClearRemindInformRepository.getDetailByBonusPool(request.getGroupId(), request.getBonusPoolId(), 0L
                , BonusClearRemindInformEnum.INFORM.getCode());
        if (bonusClearRemind == null) {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }

        bonusClearRemind.setSendMsgTime(myBonusClearRemind_HHRes);
        bonusClearRemind.setIsOpenRemind(booleanIntegerMapper.booleanToInteger(request.getBonusClearInform().getIsOpenRemind()));

        return new BizResult<>(bonusClearRemind);
    }

    private LocalDateTime getSendMsgTime(Boolean isOpenRemind, LocalDateTime sendMsgTime) {
        LocalDateTime myBonusClearRemind_HHRes = null;
        if (isOpenRemind) {
            myBonusClearRemind_HHRes = LocalDate.now().atTime(sendMsgTime.getHour(), sendMsgTime.getMinute(), sendMsgTime.getSecond());
        }
        return myBonusClearRemind_HHRes;
    }

    @Transactional(rollbackFor = Exception.class)
    public void update(BonusClearRemindInform remindEntity, BonusClearRemindInform informEntity, List<BonusClearRemindInformItem> listBonusClearRemindInformItem) {

        if (remindEntity != null) {
            bonusClearRemindInformRepository.updateById(remindEntity);

            if ((remindEntity.getIsProjectAloneSetting().equals(1) && !remindEntity.getProjectId().equals(0L))
                    || (remindEntity.getProjectId().equals(0L))) {
                bonusClearRemindInformItemRepository.delete(remindEntity.getId());
                if (!CollectionUtils.isEmpty(listBonusClearRemindInformItem)) {
                    bonusClearRemindInformItemRepository.saveBatch(listBonusClearRemindInformItem);
                }
            }
        }

        if (informEntity != null) {
            bonusClearRemindInformRepository.updateById(informEntity);
        }
    }
    //endregion
}
