package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.mp.repository.dao.GradeWhiteListMapper;
import com.jd.mallcoo.crm.pojo.GradeWhiteList;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
@Repository
public class GradeWhiteListRepository extends ServiceImpl<GradeWhiteListMapper, GradeWhiteList> {
    @Autowired
    private GradeWhiteListMapper mapper;

    public GradeWhiteList selectOneByMemberId(Long memberPoolId, Long memberId) {
        LambdaQueryWrapper<GradeWhiteList> queryWrapper = new LambdaQueryWrapper<GradeWhiteList>()
                .eq(GradeWhiteList::getMemberPoolId, memberPoolId)
                .eq(GradeWhiteList::getMemberId, memberId)
                .eq(GradeWhiteList::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.getOne(queryWrapper);
    }

    public IPage<GradeWhiteList> selectPage(IPage<GradeWhiteList> page, GetGradeWhiteListPageParam param) {
        return mapper.selectPage(page, param);
    }
}
