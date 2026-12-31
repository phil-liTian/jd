package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.domain.GetGradeCommentConfigListParam;
import com.jd.mallcoo.crm.mp.repository.dao.GradeCommentConfigMapper;
import com.jd.mallcoo.crm.pojo.GradeCommentConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * @author wangchongfei
 * @date 2023-11-24
 */
@Repository
public class GradeCommentConfigRepository extends ServiceImpl<GradeCommentConfigMapper, GradeCommentConfig> {
    @Autowired
    private GradeCommentConfigMapper mapper;

    public IPage<GradeCommentConfig> selectPage(GetGradeCommentConfigListParam param) {
        IPage<GradeCommentConfig> pageRequest = new Page<>(param.getPageIndex(), param.getPageSize());
        return mapper.selectPage(pageRequest, param);
    }


    public GradeCommentConfig selectOneByComment(Long memberPoolId, String comment) {
        LambdaQueryWrapper<GradeCommentConfig> queryWrapper = new LambdaQueryWrapper<GradeCommentConfig>()
                .eq(GradeCommentConfig::getMemberPoolId, memberPoolId)
                .eq(GradeCommentConfig::getComment, comment)
                .eq(GradeCommentConfig::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.getOne(queryWrapper);
    }
}
