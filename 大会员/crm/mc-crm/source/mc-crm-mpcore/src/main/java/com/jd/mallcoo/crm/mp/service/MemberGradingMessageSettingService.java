package com.jd.mallcoo.crm.mp.service;
import java.time.LocalTime;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.CheckValidBizService;
import com.jd.mallcoo.crm.mp.contract.request.MemberGradingMessageSettingRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberGradingMessageSettingDTO;
import com.jd.mallcoo.crm.mp.domain.MemberGradingMessageSettingParam;
import com.jd.mallcoo.crm.mp.domain.MemberUpdeRemindSettingUpdateParam;
import com.jd.mallcoo.crm.mp.objmapping.MemberGradingMessageSettingMapping;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.MemberGradingMessageSettingRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.MemberGradingMessageSetting;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

@Service
public class MemberGradingMessageSettingService {
    @Resource
    private MemberGradingMessageSettingRepository memberGradingMessageSettingRepository;
    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private CheckValidBizService checkValidBizService;

    public MemberGradingMessageSettingDTO getDeSetting(long memberPoolId) {
        BusinessPool businessPool = businessPoolRepository.selectById(memberPoolId);
        if (businessPool == null) {
            return null;
        }
        MemberGradingMessageSetting setting = memberGradingMessageSettingRepository.getMemberGradingMessageSetting(memberPoolId, GradeTypeEnum.DEGRADE);
        if (setting == null) {
            LocalDateTime times = LocalDateTime.now().toLocalDate().atTime(0, 0, 0);
            setting = new MemberGradingMessageSetting();
            //setting.setId();
            setting.setGroupId(businessPool.getGroupId());
            setting.setMemberPoolId(memberPoolId);
            setting.setGradeType(GradeTypeEnum.DEGRADE.getCode());
            setting.setMessageSwitch(1);
            setting.setTimes(times);
            setting.setBizStatus(BizStatusEnum.NORMAL.getCode());
            setting.setIsDelete(0);
            memberGradingMessageSettingRepository.insertUpdate(setting);
        }
        return toMemberGradingMessageSettingDTO(setting);
    }

    public MemberGradingMessageSettingDTO getGradingSetting(long memberPoolId) {
        BusinessPool businessPool = businessPoolRepository.selectById(memberPoolId);
        if (businessPool == null) {
            return null;
        }
        MemberGradingMessageSetting setting = memberGradingMessageSettingRepository.getMemberGradingMessageSetting(memberPoolId, GradeTypeEnum.GRADING);
        if (setting == null) {
            setting = new MemberGradingMessageSetting();
            setting.setGroupId(businessPool.getGroupId());
            setting.setMemberPoolId(memberPoolId);
            setting.setGradeType(GradeTypeEnum.GRADING.getCode());
            setting.setMessageSwitch(0);
            setting.setTimes(null);
            setting.setBizStatus(BizStatusEnum.NORMAL.getCode());
            setting.setIsDelete(0);
            memberGradingMessageSettingRepository.insertUpdate(setting);
        }
        return toMemberGradingMessageSettingDTO(setting);
    }

    //region toMemberGradingMessageSettingDTO
    private MemberGradingMessageSettingDTO toMemberGradingMessageSettingDTO(MemberGradingMessageSetting setting) {
        if (setting == null) {
            return null;
        }
        MemberGradingMessageSettingDTO dto=new MemberGradingMessageSettingDTO();
        dto.setId(setting.getId());
        dto.setGroupId(setting.getGroupId());
        dto.setMemberPoolId(setting.getMemberPoolId());
        dto.setMessageSwitch(setting.getMessageSwitch());
        if(setting.getTimes()==null)
        {
            dto.setTimes(null);
        }
        else {
            dto.setTimes(setting.getTimes().toLocalTime());
        }
        return dto;
    }
    //endregion

    public boolean insertUpdate(@NotNull Long groupId, Long projectId, MemberGradingMessageSettingParam param) {
        checkValidBizService.checkOrganizeValid(groupId, projectId);
        if (param.getMessageSwitch().equals(1)) {
            if (param.getTimes() == null) {
                throw new BizException(MpBizCodeEnum.INSERT_CLEAR_PRECOMPUTATION_BONUS_ENDTIME_NOT_NULL);
            }

        }
        MemberGradingMessageSetting memberGradingMessageSetting = MemberGradingMessageSettingMapping.INSTANCE.toEntity(param);
        memberGradingMessageSettingRepository.insertUpdate(memberGradingMessageSetting);
        return true;
    }

    public MemberGradingMessageSettingParam toParam(MemberGradingMessageSettingRequest request, GradeTypeEnum gradeTypeEnum, Long groupId, Long memberPoolId) {
        if (request == null) {
            return null;
        }

        LocalDateTime myTimes = null;
        if (request.getTimes() != null) {
            myTimes = LocalDateTime.now().toLocalDate().atTime(request.getTimes().getHour(), request.getTimes().getMinute(), request.getTimes().getSecond());
        }
        MemberGradingMessageSettingParam memberGradingMessageSettingParam = new MemberGradingMessageSettingParam();
        memberGradingMessageSettingParam.setGroupId(groupId);
        memberGradingMessageSettingParam.setMemberPoolId(memberPoolId);
        memberGradingMessageSettingParam.setGradeType(gradeTypeEnum.getCode());
        memberGradingMessageSettingParam.setMessageSwitch(request.getMessageSwitch());
        memberGradingMessageSettingParam.setTimes(myTimes);
        return memberGradingMessageSettingParam;
    }
}
