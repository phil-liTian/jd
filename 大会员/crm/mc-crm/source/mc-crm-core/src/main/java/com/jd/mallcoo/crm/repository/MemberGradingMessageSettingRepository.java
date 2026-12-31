package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.pojo.MemberGradingMessageSetting;
import com.jd.mallcoo.crm.pojo.MemberUpdeRemindSetting;
import com.jd.mallcoo.crm.repository.dao.MemberGradingMessageSettingMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;

@Service
public class MemberGradingMessageSettingRepository {
    @Resource
    private MemberGradingMessageSettingMapper memberGradingMessageSettingMapper;

    //region 根据会员池ID 查询对象

    /**
     * 根据会员池ID 查询对象
     *
     * @param memberPoolId
     * @return
     */
    public MemberGradingMessageSetting getMemberGradingMessageSetting(Long memberPoolId, GradeTypeEnum gradeTypeEnum) {
        LambdaQueryWrapper<MemberGradingMessageSetting> queryWrapper = new QueryWrapper<MemberGradingMessageSetting>().lambda();
        queryWrapper.eq(MemberGradingMessageSetting::getMemberPoolId, memberPoolId)
                .eq(MemberGradingMessageSetting::getGradeType, gradeTypeEnum.getCode())
                .eq(MemberGradingMessageSetting::getBizStatus, BizStatusEnum.NORMAL.getCode()).last("limit 1");

        MemberGradingMessageSetting objQuery = memberGradingMessageSettingMapper.selectOne(queryWrapper);
        return objQuery;
    }
    //endregion
}
