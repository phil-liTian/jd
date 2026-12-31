package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.GradeRecord;
import com.jd.mallcoo.crm.pojo.GradeWhiteList;
import com.jd.mallcoo.crm.repository.dao.GradeWhiteListMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;

@Repository
public class GradeWhiteListRepository {
    @Resource
    private GradeWhiteListMapper gradeWhiteListMapper;

    public GradeWhiteList getOneGradeWhiteList(long memberPoolId, long userId) {
        LambdaQueryWrapper<GradeWhiteList> queryWrapper = new QueryWrapper<GradeWhiteList>().lambda();
        queryWrapper.eq(GradeWhiteList::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(GradeWhiteList::getUserId, userId)
                .eq(GradeWhiteList::getMemberPoolId, memberPoolId)
                .last("limit 1");
        return gradeWhiteListMapper.selectOne(queryWrapper);
    }

    public GradeWhiteList getOneGradeWhiteList(long memberPoolId, long userId, long memberId) {
        LambdaQueryWrapper<GradeWhiteList> queryWrapper = new QueryWrapper<GradeWhiteList>().lambda();
        queryWrapper.eq(GradeWhiteList::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(GradeWhiteList::getUserId, userId)
                .eq(GradeWhiteList::getMemberId, memberId)
                .eq(GradeWhiteList::getMemberPoolId, memberPoolId)
                .last("limit 1");
        return gradeWhiteListMapper.selectOne(queryWrapper);
    }
}
