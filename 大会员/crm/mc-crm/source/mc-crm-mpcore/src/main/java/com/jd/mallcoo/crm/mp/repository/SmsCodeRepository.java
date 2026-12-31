package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.repository.dao.SmsCodeMapper;
import com.jd.mallcoo.crm.pojo.SmsCode;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class SmsCodeRepository extends ServiceImpl<SmsCodeMapper, SmsCode> {

    @Resource
    private SmsCodeMapper mapper;

    public SmsCode selectByMobile(Long groupId, String mobile, int code) {
        return mapper.selectByMobile(groupId, mobile, code);
    }

    public SmsCode selectByCode(Long groupId, String mobile, String code, Integer smsType) {
        return mapper.selectByCode(groupId, mobile, code, smsType);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(SmsCode smsCode) {
        return super.save(smsCode);
    }

    public Page<SmsCode> getPageList(Long groupId, Long projectId, String mobile, int pageIndex, int pageSize) {
        LambdaQueryWrapper<SmsCode> queryWrapper = new QueryWrapper<SmsCode>().lambda();
        if (groupId != null) {
            queryWrapper.eq(SmsCode::getGroupId, groupId);
        }
        if (projectId != null) {
            queryWrapper.eq(SmsCode::getProjectId, projectId);
        }
        if (StringUtils.isNotBlank(mobile)) {
            queryWrapper.eq(SmsCode::getMobile, mobile);
        }
        queryWrapper.orderByDesc(SmsCode::getCreateTime);

        com.baomidou.mybatisplus.extension.plugins.pagination.Page<SmsCode> page =
                new com.baomidou.mybatisplus.extension.plugins.pagination.Page<>(pageIndex, pageSize);
        IPage<SmsCode> iPage = mapper.selectPage(page, queryWrapper);

        return new Page<>(pageIndex, pageSize, iPage.getTotal(), iPage.getRecords());
    }
}
