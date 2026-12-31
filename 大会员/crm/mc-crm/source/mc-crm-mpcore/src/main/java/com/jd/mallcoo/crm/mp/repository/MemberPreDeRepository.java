package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPreDeWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.MemberPreDeMapper;
import com.jd.mallcoo.crm.pojo.MemberPreDe;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class MemberPreDeRepository extends ServiceImpl<MemberPreDeMapper, MemberPreDe> {

    @Resource
    private MemberPreDeMapper mapper;

    public List<MemberPreDeWrapper> selectWrapperPage(MemberPreDePageQueryParam param) {
        return mapper.selectWrapperPage(param);
    }

    public long selectWrapperCount(MemberPreDePageQueryParam param) {
        return mapper.selectWrapperCount(param);
    }

    public List<MemberPreDe> selectListByMemberIds(List<Long> memberIds) {
        if (CollUtil.isEmpty(memberIds)) {
            return new ArrayList<>();
        }

        LambdaQueryWrapper<MemberPreDe> queryWrapper = new LambdaQueryWrapper<MemberPreDe>()
                .eq(MemberPreDe::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .in(MemberPreDe::getMemberId, memberIds);
        return super.list(queryWrapper);
    }
}
