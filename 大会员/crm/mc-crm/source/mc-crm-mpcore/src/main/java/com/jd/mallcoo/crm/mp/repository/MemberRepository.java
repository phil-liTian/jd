package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.MemberDetail;
import com.jd.mallcoo.crm.mp.domain.MemberPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPageQueryParamV2;
import com.jd.mallcoo.crm.mp.domain.MemberWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.MemberMapper;
import com.jd.mallcoo.crm.pojo.Member;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
@Repository
public class MemberRepository extends ServiceImpl<MemberMapper, Member> {

    @Resource
    private MemberMapper mapper;

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(Member member) {
        return super.updateById(member);
    }

    public Member selectByMemberCardConfigId(Long memberCardConfigId, Long memberPoolId, Long groupId) {
        return mapper.selectByMemberCardConfigId(memberCardConfigId, memberPoolId, groupId);
    }

    public Member selectById(Long memberId) {
        return mapper.selectById(memberId);
    }

    public Member selectByMemberPoolIdMobile(Long memberPoolId, String mobile) {
        return mapper.selectByMemberPoolIdMobile(memberPoolId, mobile);
    }

    public long countMembers(MemberPageQueryParam param) {
        return mapper.countMembers(param);
    }

    public long countMembersV2(MemberPageQueryParamV2 param) {
        return mapper.countMembersV2(param);
    }

    public List<MemberWrapper> listMembers(MemberPageQueryParam param) {
        return mapper.listMembers(param);
    }

    public List<MemberWrapper> listMembersV2(MemberPageQueryParamV2 param) {
        return mapper.listMembersV2(param);
    }

    public long countMembersOfProjectLevel(MemberPageQueryParam param) {
        return mapper.countMembersOfProjectLevel(param);
    }

    public long countMembersOfProjectLevelV2(MemberPageQueryParamV2 param) {
        return mapper.countMembersOfProjectLevelV2(param);
    }

    public List<MemberWrapper> listMembersOfProjectLevel(MemberPageQueryParam param) {
        return mapper.listMembersOfProjectLevel(param);
    }

    public List<MemberWrapper> listMembersOfProjectLevelV2(MemberPageQueryParamV2 param) {
        return mapper.listMembersOfProjectLevelV2(param);
    }

    public boolean isExistByMemberPoolIdAndMobile(Long memberPoolId, String mobile) {
        return mapper.isExistByMemberPoolIdAndMobile(memberPoolId, mobile);
    }

    public Member selectOneByMemberPoolIdUserId(Long userId, Long memberPoolId) {
        return mapper.selectOneByMemberPoolIdUserId(userId, memberPoolId);
    }

    public MemberDetail selectMemberDetail(Long id) {
        return mapper.selectMemberDetail(id);
    }

    public Member selectByCardNo(Long groupId, Long memberPoolId, String cardNo) {
        return mapper.selectByCardNo(groupId, memberPoolId, cardNo);
    }

    public Member selectByMemberPoolIdAndMobileCardNo(Long memberPoolId, String mobileOrCardNo) {
        return mapper.selectByMemberPoolIdAndMobileCardNo(memberPoolId, mobileOrCardNo);
    }

    public Member selectByMemberPoolIdAndMobile(Long memberPoolId, String mobile) {
        return mapper.selectByMemberPoolIdAndMobile(memberPoolId, mobile);
    }

    public Member selectByKeyword(Long memberPoolId, Long projectId, String keyword) {
        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda()
                .eq(Member::getMemberPoolId, memberPoolId)
                .eq(Member::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (projectId != null) {
            queryWrapper.eq(Member::getProjectId, projectId);
        }

        queryWrapper.and(t -> t.eq(Member::getCardNo, keyword).or().eq(Member::getMobile, keyword));
        queryWrapper.last("limit 1");

        return super.getOne(queryWrapper);
    }

    public List<Member> selectByIds(List<Long> memberIds) {
        if (CollUtil.isEmpty(memberIds)) {
            return new ArrayList<>();
        }

        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda()
                .in(Member::getId, memberIds)
                .ne(Member::getBizStatus, BizStatusEnum.DELETED.getCode());
        return super.list(queryWrapper);
    }
}
