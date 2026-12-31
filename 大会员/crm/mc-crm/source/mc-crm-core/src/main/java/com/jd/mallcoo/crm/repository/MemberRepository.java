package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.domain.MemberProjectEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.Member;
import com.jd.mallcoo.crm.repository.dao.MemberMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class MemberRepository extends ServiceImpl<MemberMapper, Member> {
    @Resource
    private MemberMapper memberMapper;

    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    public Member getNormalMember(long groupId, long memberPoolId, long userId) {
        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
        queryWrapper.eq(Member::getGroupId, groupId)
                .eq(Member::getMemberPoolId, memberPoolId)
                .eq(Member::getUserId, userId)
                .eq(Member::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return memberMapper.selectOne(queryWrapper);
    }

    public List<Member> selectByGroupIdAndMemberPoolIdAndUserId(long groupId, long memberPoolId, long userId) {
        QueryWrapper<Member> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(Member::getGroupId, groupId)
                .eq(Member::getMemberPoolId, memberPoolId)
                .eq(Member::getUserId, userId)
                .orderByAsc(Member::getBizStatus);
        List<Member> members = memberMapper.selectList(queryWrapper);
        return members;
    }

    //region 根据MenberId 查询对象

    /**
     * 根据MenberId 查询对象
     *
     * @param memberId
     * @return
     */
    public MemberEntity getMemberId(long memberId, long bonusPoolId, Long userId, String cardNo) {
        MemberEntity member = null;
        if (memberId > 0) {
            member = memberMapper.joinSelectByMemberPoolIdAndMemberId(memberId, bonusPoolId);
        }
        if (member != null) {
            if (member.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
                return null;
            }
        } else {
            if (userId == null && StringUtils.isEmpty(cardNo)) {
                return null;
            }
            if (userId < 0) {
                return null;
            }
            member = memberMapper.joinSelectByMemberPoolIdAndUserIdCardNo(userId, bonusPoolId, cardNo);
            if (member != null) {
                if (member.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
                    return null;
                }
            }
        }
        return member;
    }
    //endregion

    public Member selectByCardNo(Long groupId, Long memberPoolId, String cardNo) {
        return memberMapper.selectByCardNo(groupId, memberPoolId, cardNo);
    }

    public int insert(Member member) {
        return memberMapper.insert(member);
    }


    public Member getById(Long id, Integer status) {

        Member member = memberMapper.selectById(id);
        if (member == null) {
            return null;
        }
        if (!member.getBizStatus().equals(status)) {
            return null;
        }
        return member;
    }

    public Member getById(Long id) {
        Member member = memberMapper.selectById(id);
        return member;
    }

    /**
     * 查询积分池下的会员
     *
     * @param bonusPoolId
     * @param userId
     * @return
     */
    public List<MemberEntity> getBonusPoolMembers(long bonusPoolId, long userId) {
        List<MemberEntity> list = memberMapper.getBonusPoolMembers(userId, bonusPoolId);
        return list;
    }

    //region 根据会员池ID和userID查询Member对象（正常状态）

    /**
     * 根据会员池ID和userID查询Member对象（正常状态）
     *
     * @param memberPoolId 会员池ID
     * @param userId       用户ID
     **/
    public MemberEntity getMemberEntityPoolIdAndUserIdNormal(long memberPoolId, long userId, long bonusPoolId) {
//        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
//        queryWrapper.eq(Member::getMemberPoolId, memberPoolId)
//                .eq(Member::getUserId, userId)
//                .eq(Member::getBizStatus, BizStatusEnum.NORMAL.getCode());
//        var obj= memberMapper.selectOne(queryWrapper);

        MemberEntity memberEntity = null;
        List<MemberEntity> members = new ArrayList<>();
        if (bonusPoolId == 0) {
            members = memberMapper.joinSelectByMemberPoolIdAndUserId(memberPoolId, userId);
        } else {
            members = memberMapper.joinSelectByMemberPoolIdAndUserIdAndBonusPoolId(memberPoolId, userId, bonusPoolId);
        }

        if (members.size() == 0) {
            return memberEntity;
        }
        memberEntity = members.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).findFirst().orElse(null);
        return memberEntity;
    }
    //endregion

    //region 根据会员池ID和userID查询Member对象（非删除状态）
    public MemberEntity getMemberEntityPoolIdAndUserIdNotDelete(long memberPoolId, long userId, long bonusPoolId) {
        MemberEntity memberEntity = null;

        List<MemberEntity> members = new ArrayList<>();
        if (bonusPoolId == 0) {
            members = memberMapper.joinSelectByMemberPoolIdAndUserId(memberPoolId, userId);
        } else {
            members = memberMapper.joinSelectByMemberPoolIdAndUserIdAndBonusPoolId(memberPoolId, userId, bonusPoolId);
        }
        //List<MemberEntity> members = memberMapper.joinSelectByMemberPoolIdAndUserId(memberPoolId, userId,bonusPoolId);
        if (members.size() == 0) {
            return memberEntity;
        }
        var membersNormal = members.stream().filter(p -> p.getBizStatus() == BizStatusEnum.NORMAL.getCode()).collect(Collectors.toList());
        if (membersNormal.size() > 0) {
            return membersNormal.get(0);
        }

        var memberEntityFreezed = members.stream().filter(p -> p.getBizStatus() == BizStatusEnum.FREEZED.getCode()).collect(Collectors.toList());
        if (memberEntityFreezed.size() > 0) {
            return memberEntityFreezed.get(0);
        }
        return memberEntity;
    }
    //endregion

    //public int updateById(Member member) {
    //    return memberMapper.updateById(member);
    //}

    public int updateStatus(long memberId, int status) {
        return memberMapper.updateStatus(memberId, status);
    }


    public Long maxId(Long groupId, Long memberPoolId) {
//        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
//        queryWrapper.gt(Member::getId, 0);
//        if (memberPoolId != null) {
//            queryWrapper.eq(Member::getMemberPoolId, memberPoolId);
//        }
//        if (groupId != null) {
//            queryWrapper.eq(Member::getGroupId, groupId);
//        }
//        queryWrapper.orderByDesc(Member::getId);
////        Page<Member> page = new Page<>(1, 1);
////        Page<Member> memberPreDePage = memberMapper.selectPage(page, queryWrapper);
////        List<Member> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<Member> records = memberMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(records)) {
//            return Long.valueOf(0);
//        }
//        return records.get(0).getId();
        Long maxid = memberMapper.selectMaxId(groupId, memberPoolId);
        return maxid;
    }

    public long minId(Long groupId, Long memberPoolId) {
//        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
//        queryWrapper.gt(Member::getId, 0);
//        if (memberPoolId != null) {
//            queryWrapper.eq(Member::getMemberPoolId, memberPoolId);
//        }
//        if (groupId != null) {
//            queryWrapper.eq(Member::getGroupId, groupId);
//        }
//        queryWrapper.orderByAsc(Member::getId);
////        Page<Member> page = new Page<>(1, 1);
////        Page<Member> memberPreDePage = memberMapper.selectPage(page, queryWrapper);
////        List<Member> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<Member> records = memberMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(records)) {
//            return Long.valueOf(0);
//        }
//        return records.get(0).getId();
        Long minid = memberMapper.selectMinId(groupId, memberPoolId);
        return minid;
    }

    public List<Member> getMemberList(Long memberPoolId, Long minId, Long maxId, Integer status) {
        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
        queryWrapper.eq(Member::getMemberPoolId, memberPoolId)
                .gt(Member::getId, minId)
                .le(Member::getId, maxId);
        if (status != null) {
            queryWrapper.eq(Member::getBizStatus, status);
        }
        List<Member> list = memberMapper.selectList(queryWrapper);
        return list;
    }

    public List<Member> getMemberStatusNoDelete(Long memberPoolId, Long minId, Long maxId) {
        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
        queryWrapper.eq(Member::getMemberPoolId, memberPoolId)
                .gt(Member::getId, minId)
                .le(Member::getId, maxId)
                .ne(Member::getBizStatus, BizStatusEnum.DELETED.getCode());
        //queryWrapper.select(Member::getId,Member::getUserId,Member::getMobile,Member::getCardNo,Member::getProjectId,Member::getMemberPoolId,Member::getGroupId);
        List<Member> list = memberMapper.selectList(queryWrapper);
        return list;
    }

    /**
     * 会员表和项目表联查，查出会员对应的会员池ID和积分池ID（返回1000条）
     *
     * @param lastExecId  最新id
     * @param bonusPoolId 会员池ID
     * @return
     */
    public List<MemberProjectEntity> getMemberProjectJoin(long lastExecId, long bonusPoolId) {
        return memberMapper.getMemberProjectJoin(lastExecId, bonusPoolId);
    }


    public Member selectByMemberPoolIdAndUserId(long memberPoolId, long userId) {
        Member member = null;
        QueryWrapper<Member> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(Member::getMemberPoolId, memberPoolId)
                .eq(Member::getUserId, userId)
                //.orderByDesc(Member::getId);
                .orderByAsc(Member::getBizStatus);
        List<Member> members = memberMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(members)) {
            member = members.get(0);
        }
        return member;
    }


    public List<Member> getByGroupIdAndUserId(Long groupId, Long userId) {
        QueryWrapper<Member> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda().eq(Member::getGroupId, groupId)
                .eq(Member::getUserId, userId)
                .ne(Member::getBizStatus, BizStatusEnum.DELETED.getCode());
        return memberMapper.selectList(queryWrapper);
    }

    public int updateMobile(Long userId, Long groupId, String mobile, Long modifyUserId, String modifyUserName) {
        QueryWrapper<Member> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda().eq(Member::getUserId, userId).eq(Member::getGroupId, groupId);
        Member entity = new Member();
        entity.setMobile(mobile);
        if (modifyUserId != null) {
            entity.setUpdaterId(modifyUserId);
        }
        if (StringUtils.isNotEmpty(modifyUserName)) {
            entity.setUpdater(modifyUserName);
        }
        return memberMapper.update(entity, queryWrapper);
    }

    public Member getByProjectId(Long projectId, Long userId) {
        return memberMapper.getByProjectId(projectId, userId);
    }

    public List<Member> getMemberList(Long memberPoolId, List<Long> userIds) {
        if (memberPoolId == null || memberPoolId <= 0) {
            return new ArrayList();
        }
        if (CollectionUtils.isEmpty(userIds)) {
            return new ArrayList<>();
        }
        LambdaQueryWrapper<Member> queryWrapper = new QueryWrapper<Member>().lambda();
        queryWrapper.eq(Member::getMemberPoolId, memberPoolId)
                .eq(Member::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .in(Member::getUserId, userIds);
        List<Member> memberList = memberMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(memberList)) {
            return new ArrayList<>();
        }
        return memberList;
    }

    public boolean isCardNoExist(Long memberPoolId, String cardNo) {
        LambdaQueryWrapper<Member> queryWrapper = new LambdaQueryWrapper<Member>()
                .eq(Member::getMemberPoolId, memberPoolId)
                .eq(Member::getCardNo, cardNo)
                .ne(Member::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");
        return this.getOne(queryWrapper) != null;
    }
}
