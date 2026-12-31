package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.MemberDetail;
import com.jd.mallcoo.crm.mp.domain.MemberPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPageQueryParamV2;
import com.jd.mallcoo.crm.mp.domain.MemberWrapper;
import com.jd.mallcoo.crm.pojo.Member;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 会员表 Mapper 接口
 * </p>
 */
public interface MemberMapper extends BaseMapper<Member> {

    /**
     * 分页查询会员列表
     *
     * @param param 查询参数
     * @return
     */
    List<MemberWrapper> listMembers(MemberPageQueryParam param);

    /**
     * 分页查询会员列表 [新鸿基]
     *
     * @param param 查询参数
     * @return
     */
    List<MemberWrapper> listMembersV2(MemberPageQueryParamV2 param);

    /**
     * 统计会员数量
     *
     * @param param 查询参数
     * @return
     */
    long countMembers(MemberPageQueryParam param);

    /**
     * 统计会员数量
     *
     * @param param 查询参数
     * @return
     */
    long countMembers(MemberPageQueryParamV2 param);

    /**
     * 统计会员数量
     *
     * @param param 查询参数
     * @return
     */
    long countMembersV2(MemberPageQueryParamV2 param);

    /**
     * 判断会员是否存在
     *
     * @param memberPoolId 会员池id
     * @param mobile       会员手机号
     * @return
     */
    boolean isExistByMemberPoolIdAndMobile(@Param("memberPoolId") Long memberPoolId, @Param("mobile") String mobile);

    /**
     * 查询会员
     *
     * @param userId       用户id
     * @param memberPoolId 会员池id
     * @return
     */
    Member selectOneByMemberPoolIdUserId(@Param("userId") Long userId, @Param("memberPoolId") Long memberPoolId);

    /**
     * 冻结会员
     *
     * @param id 会员id
     * @return
     */
    int updateBizStatus2Freezed(@Param("id") Long id);

    /**
     * 解冻会员
     *
     * @param id 会员id
     * @return
     */
    int updateBizStatus2Normal(@Param("id") Long id);

    /**
     * 查询会员详情
     *
     * @param id 会员id
     * @return
     */
    MemberDetail selectMemberDetail(@Param("id") Long id);

    /**
     * 查询用户下的所有会员
     *
     * @param userId 用户id
     * @return
     */
    List<Member> selectByUserId(Long userId);

    /**
     * 批量解冻会员
     *
     * @param memberIds 会员id集合
     * @return
     */
    int updateBatch2NormalStatus(@Param("ids") List<Long> memberIds);

    /**
     * 批量冻结会员
     *
     * @param memberIds 会员id集合
     * @return
     */
    int updateBatch2FreezedStatus(@Param("ids") List<Long> memberIds);

    /**
     * 统计项目层的会员列表数量
     *
     * @param param 查询参数
     * @return
     */
    long countMembersOfProjectLevel(MemberPageQueryParam param);

    /**
     * 统计项目层的会员列表数量
     *
     * @param param 查询参数
     * @return
     */
    long countMembersOfProjectLevelV2(MemberPageQueryParamV2 param);

    /**
     * 查询项目层的会员列表
     *
     * @param param 查询参数
     * @return
     */
    List<MemberWrapper> listMembersOfProjectLevel(MemberPageQueryParam param);

    /**
     * 查询项目层的会员列表
     *
     * @param param 查询参数
     * @return
     */
    List<MemberWrapper> listMembersOfProjectLevelV2(MemberPageQueryParamV2 param);

    /**
     * 通过会员池id和手机号查询会员简要信息
     *
     * @param memberPoolId   会员池id
     * @param mobileOrCardNo 会员手机号或会员卡号
     * @return
     */
    Member selectByMemberPoolIdAndMobileCardNo(@Param("memberPoolId") Long memberPoolId, @Param("mobileOrCardNo") String mobileOrCardNo);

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
     * 通过会员等级配置id查询会员
     *
     * @param memberCardConfigId
     * @param memberPoolId
     * @param groupId
     * @return
     */
    Member selectByMemberCardConfigId(@Param("memberCardConfigId") Long memberCardConfigId, @Param("memberPoolId") Long memberPoolId, @Param("groupId") Long groupId);

    Member selectByMemberPoolIdAndMobile(@Param("memberPoolId") Long memberPoolId, @Param("mobile") String mobile);

    Member selectByMemberPoolIdMobile(@Param("memberPoolId") Long memberPoolId, @Param("mobile") String mobile);
}