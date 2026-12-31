package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigWrapper;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import org.apache.ibatis.annotations.Param;
import org.apache.poi.ss.formula.functions.T;
import org.springframework.stereotype.Repository;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zzc
 * 会员卡等级
 */
public interface MemberCardConfigMapper extends BaseMapper<MemberCardConfig> {

    /**
     * 通过业务池Id获取会员卡配置
     *
     * @param businessPoolId
     * @param bizStatus      状态
     * @return
     */
    List<MemberCardConfig> selectByBusinessPoolId(@Param("businessPoolId") Long businessPoolId, @Param("bizStatus") Integer bizStatus);

    /**
     * 根据项目ID获取会员卡配置集合
     *
     * @param groupId   集团ID
     * @param projectId 项目ID
     * @return
     */
    List<MemberCardConfig> selectListByProject(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

    /**
     * 查询有效会员等级
     *
     * @param id 会员等级id
     * @return
     */
    MemberCardConfig selectById(@Param("id") Long id);

    /**
     * 根据指定的主键Id集合，获取其对应的会员卡等级配置
     *
     * @param ids 主键Id集合
     * @return
     */
    List<MemberCardConfig> selectListByIds(@Param("ids") List<Long> ids);

    /**
     * 逻辑删除
     *
     * @param id 会员等级id
     * @return
     */
    int deleteBizById(@Param("id") Long id);

    /**
     * 查询集团的默认会员等级配置
     *
     * @param groupId      集团id
     * @param memberPoolId 会员池id
     * @return
     */
    MemberCardConfig selectDefaultConfig(@NotNull @Param("groupId") Long groupId, @NotNull @Param("memberPoolId") Long memberPoolId);

    /**
     * 查询集团下的会员池及会员等级配置
     *
     * @param groupId 集团id
     * @return
     */
    List<MemberCardConfigWrapper> selectMemberPoolIncludeByGroupId(@Param("groupId") Long groupId);

    MemberCardConfig selectByCardLevel(@Param("groupId") Long groupId, @Param("memberPoolId") Long memberPoolId, @Param("cardLevel") Integer cardLevel);

    MemberCardConfig selectByTitle(@Param("groupId") Long groupId, @Param("memberPoolId") Long memberPoolId, @Param("title") String title);
}