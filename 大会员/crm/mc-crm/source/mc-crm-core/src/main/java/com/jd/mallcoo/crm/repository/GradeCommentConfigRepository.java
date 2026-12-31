package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.GradeCommentConfig;
import com.jd.mallcoo.crm.repository.dao.GradeCommentConfigMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
@Repository
public class GradeCommentConfigRepository extends ServiceImpl<GradeCommentConfigMapper, GradeCommentConfig> {
    @Autowired
    private GradeCommentConfigMapper mapper;

    public List<GradeCommentConfig> getMainList(Long groupId, Long memberPoolId) {
        QueryWrapper<GradeCommentConfig> query = new QueryWrapper<>();
        query.eq("group_id", groupId).eq("member_pool_id", memberPoolId)
                .eq("is_delete", 0).eq("biz_status", 1);

        return mapper.selectList(query);
    }

    public GradeCommentConfig selectOneByComment(Long memberPoolId, String comment) {
        LambdaQueryWrapper<GradeCommentConfig> queryWrapper = new LambdaQueryWrapper<GradeCommentConfig>()
                .eq(GradeCommentConfig::getMemberPoolId, memberPoolId)
                .eq(GradeCommentConfig::getComment, comment)
                .eq(GradeCommentConfig::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.getOne(queryWrapper);
    }
}
