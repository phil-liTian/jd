package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.FieldSettingBatchUpdateRequest;
import com.jd.mallcoo.crm.mp.repository.UserInfoFieldSettingRepository;
import com.jd.mallcoo.crm.pojo.UserInfoFieldSetting;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-04-19
 */
@Service
public class UserInfoFieldSettingService {
    @Autowired
    private UserInfoFieldSettingRepository userInfoFieldSettingRepository;

    public List<UserInfoFieldSetting> getList(@NotNull Long groupId) {
        return userInfoFieldSettingRepository.getListByGroupId(groupId);
    }

    public boolean batchUpdate(@NotEmpty List<FieldSettingBatchUpdateRequest> request) {
        List<UserInfoFieldSetting> settings = new ArrayList<>(request.size());
        for (FieldSettingBatchUpdateRequest item : request) {
            settings.add(buildFieldSetting(item));
        }

        return userInfoFieldSettingRepository.saveOrUpdateBatch(settings);
    }

    public boolean delete(Long id) {
        UserInfoFieldSetting setting = userInfoFieldSettingRepository.getById(id);
        if(setting == null || setting.getBizStatus().equals(BizStatusEnum.DELETED.getCode())){
            throw new BizException(MpBizCodeEnum.USER_INFO_FIELD_SETTING_NOT_EXIST);
        }
        setting.setBizStatus(BizStatusEnum.DELETED.getCode());
        return userInfoFieldSettingRepository.updateById(setting);
    }

    private UserInfoFieldSetting buildFieldSetting(FieldSettingBatchUpdateRequest item) {
        UserInfoFieldSetting setting = new UserInfoFieldSetting();
        setting.setId(item.getId());
        setting.setGroupId(item.getGroupId());
        setting.setCodeName(item.getCodeName());
        setting.setDisplayName(item.getDisplayName());
        setting.setFieldType(item.getFieldType());
        setting.setFieldContent(item.getFieldContent());
        setting.setIsDisplay(item.getIsDisplay());
        setting.setIsRequired(item.getIsRequired());
        setting.setIsModified(item.getIsModified());
        setting.setHasDefaultValue(item.getHasDefaultValue());
        setting.setDefaultValue(item.getDefaultValue());
        setting.setMinLength(item.getMinLength());
        setting.setMaxLength(item.getMaxLength());
        setting.setPlaceHolder(item.getPlaceHolder());
        return setting;
    }
}
