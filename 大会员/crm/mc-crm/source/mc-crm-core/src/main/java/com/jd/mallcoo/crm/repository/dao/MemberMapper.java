package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.domain.MemberProjectEntity;
import com.jd.mallcoo.crm.pojo.Member;
import org.apache.ibatis.annotations.Param;

import java.util.List;


public interface MemberMapper extends BaseMapper<Member> {

    /**
     * selectByProjectIdAndUserId
     *
     * @param memberPoolId
     * @param userId
     * @return
     */
    List<MemberEntity> joinSelectByMemberPoolIdAndUserId(@Param("memberPoolId") long memberPoolId, @Param("userId") long userId);

    /**
     * joinSelectByMemberPoolIdAndUserIdAndBonusPoolId
     *
     * @param memberPoolId
     * @param userId
     * @return
     */
    List<MemberEntity> joinSelectByMemberPoolIdAndUserIdAndBonusPoolId(@Param("memberPoolId") long memberPoolId, @Param("userId") long userId, @Param("bonusPoolId") long bonusPoolId);

    /**
     * 查询积分池下的会员
     *
     * @param userId
     * @param bonusPoolId
     * @return
     */
    List<MemberEntity> getBonusPoolMembers(@Param("user_id") long userId, @Param("bonus_pool_id") long bonusPoolId);

    /**
     * 根据memberId 查询对象
     *
     * @param memberId
     * @return
     */
    MemberEntity joinSelectByMemberPoolIdAndMemberId(@Param("memberId") long memberId, @Param("bonusPoolId") long bonusPoolId);

    /**
     * 根据UserID CardNo 查询对象
     * @param userId
     * @param bonusPoolId
     * @param cardNo
     * @return
     */
    MemberEntity joinSelectByMemberPoolIdAndUserIdCardNo(@Param("userId") long userId, @Param("bonusPoolId") long bonusPoolId, @Param("cardNo") String cardNo);

    /**
     * 逻辑删除会员
     *
     * @param memberIds
     * @param groupId
     * @return
     */
    int deleteMemberByIdAndGroupId(@Param("memberIds") List<Long> memberIds, @Param("groupId") long groupId);

    /**
     * 按会员卡号查询会员
     *
     * @param groupId      集团id
     * @param memberPoolId 会员池id
     * @param cardNo       卡号
     * @return
     */
    Member selectByCardNo(@Param("groupId") Long groupId, @Param("memberPoolId") Long memberPoolId, @Param("cardNo") String cardNo);


    /**
     * 逻辑删除会员
     *
     * @param memberIds
     * @param groupId
     * @return
     */
    int deleteByIdAndGroupIdAndClearMobile(@Param("memberIds") List<Long> memberIds, @Param("groupId") long groupId);

    int deleteByIdAndGroupIdAndMd5Mobile(@Param("memberIds") List<Long> memberIds, @Param("groupId") long groupId, @Param("md5Mobile") String md5Mobile);


    /**
     * 更新手机号
     *
     * @param userId
     * @param groupId
     * @param mobile
     * @return
     */
    int updateMobile(@Param("userId") long userId, @Param("groupId") long groupId, @Param("mobile") String mobile);

//    /**
//     * @param member
//     * @return
//     */
//    int updateByMemberPoolIdAndUserId(Member member);

    /**
     * 更新业务状态
     *
     * @param id
     * @param status
     * @return
     */
    int updateStatus(@Param("id") long id, @Param("status") int status);

    /**
     * 会员表和项目表联查，查出会员对应的会员池ID和积分池ID
     *
     * @param lastExecId
     * @param bonusPoolId
     * @return
     */
    List<MemberProjectEntity> getMemberProjectJoin(@Param("lastExecId") long lastExecId, @Param("bonusPoolId") long bonusPoolId);

    /**
     * 查询用户所在项目的会员
     *
     * @param projectId 项目id
     * @param userId    用户id
     * @return
     */
    Member getByProjectId(@Param("projectId") Long projectId, @Param("userId") Long userId);

    Long selectMinId(@Param("groupId") Long groupId, @Param("memberPoolId") Long memberPoolId);

    Long selectMaxId(@Param("groupId") Long groupId,@Param("memberPoolId") Long memberPoolId);
}