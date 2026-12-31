package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MemberGradingMessageSettingMapper;
import com.jd.mallcoo.crm.pojo.MemberGradingMessageSetting;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;

@Service
public class MemberGradingMessageSettingRepository extends ServiceImpl<MemberGradingMessageSettingMapper, MemberGradingMessageSetting> {
    @Resource
    private MemberGradingMessageSettingMapper memberGradingMessageSettingMapper;

    //region 根据会员池ID 查询对象

    /**
     * 根据会员池ID 查询对象
     *
     * @param memberPoolId
     * @return
     */
    public MemberGradingMessageSetting getMemberGradingMessageSetting(long memberPoolId, GradeTypeEnum gradeTypeEnum) {
        LambdaQueryWrapper<MemberGradingMessageSetting> queryWrapper = new QueryWrapper<MemberGradingMessageSetting>().lambda();
        queryWrapper.eq(MemberGradingMessageSetting::getMemberPoolId, memberPoolId)
                .eq(MemberGradingMessageSetting::getGradeType, gradeTypeEnum.getCode())
                .eq(MemberGradingMessageSetting::getBizStatus, BizStatusEnum.NORMAL.getCode()).last("limit 1");

        MemberGradingMessageSetting objQuery = memberGradingMessageSettingMapper.selectOne(queryWrapper);
        return objQuery;
    }
    //endregion


    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public void insertUpdate(MemberGradingMessageSetting obj) {
        LambdaQueryWrapper<MemberGradingMessageSetting> queryWrapper = new QueryWrapper<MemberGradingMessageSetting>().lambda();
        queryWrapper.eq(MemberGradingMessageSetting::getMemberPoolId, obj.getMemberPoolId())
                .eq(MemberGradingMessageSetting::getGradeType, obj.getGradeType())
                .eq(MemberGradingMessageSetting::getBizStatus, BizStatusEnum.NORMAL.getCode()).last("limit 1");

        MemberGradingMessageSetting objQuery = memberGradingMessageSettingMapper.selectOne(queryWrapper);

        if (objQuery != null) {
            obj.setId(objQuery.getId());
            obj.setUpdateTime(LocalDateTime.now());
            memberGradingMessageSettingMapper.updateById(obj);
        } else {
            memberGradingMessageSettingMapper.insert(obj);
        }
    }
}
