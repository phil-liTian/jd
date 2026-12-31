package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.MemberCardConfigMapper;
import com.jd.mallcoo.crm.pojo.BonusOrder;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
@Repository
public class MemberCardConfigRepository extends ServiceImpl<MemberCardConfigMapper, MemberCardConfig> {
    @Resource
    private MemberCardConfigMapper mapper;

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(MemberCardConfig config) {
        return super.updateById(config);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(MemberCardConfig config) {
        return super.save(config);
    }

    public List<MemberCardConfig> selectListByProject(Long groupId, Long projectId) {
        return mapper.selectListByProject(groupId, projectId);
    }

    public List<MemberCardConfig> getMemberCardConfig(Long memberPoolId) {
        LambdaQueryWrapper<MemberCardConfig> queryWrapper = new QueryWrapper<MemberCardConfig>().lambda();
        queryWrapper.eq(MemberCardConfig::getMemberPoolId, memberPoolId);
        List<MemberCardConfig> memberCardConfigs = mapper.selectList(queryWrapper);
        return memberCardConfigs;
    }

    public List<MemberCardConfig> selectListByIds(List<Long> cardIds) {
        return mapper.selectListByIds(cardIds);
    }

    public MemberCardConfig selectById(Long cardTypeId) {
        return mapper.selectById(cardTypeId);
    }

    public List<MemberCardConfig> selectByBusinessPoolId(Long memberPoolId, Integer bizStatus) {
        return mapper.selectByBusinessPoolId(memberPoolId, bizStatus);
    }

    public MemberCardConfig selectDefaultConfig(Long groupId, Long memberPoolId) {
        return mapper.selectDefaultConfig(groupId, memberPoolId);
    }

    public MemberCardConfig selectByTitle(Long groupId, Long memberPoolId, String title) {
        return mapper.selectByTitle(groupId, memberPoolId, title);
    }

    public MemberCardConfig selectByCardLevel(Long groupId, Long memberPoolId, Integer cardLevel) {
        return mapper.selectByCardLevel(groupId, memberPoolId, cardLevel);
    }

    public List<MemberCardConfigWrapper> selectMemberPoolIncludeByGroupId(Long groupId) {
        return mapper.selectMemberPoolIncludeByGroupId(groupId);
    }
}
