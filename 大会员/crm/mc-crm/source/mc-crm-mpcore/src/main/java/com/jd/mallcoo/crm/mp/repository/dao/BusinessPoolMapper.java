package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 业务池映射器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public interface BusinessPoolMapper extends BaseMapper<BusinessPool> {

    /**
     * 查询业务池详情（包含项目名称）
     *
     * @param id 业务池id
     * @return
     */
    BusinessPoolWrapper selectWrapperByPrimaryKey(Long id);

    /**
     * 查询业务池列表（简单字段）
     *
     * @param pageParam 分页查询参数
     * @return
     */
    List<BusinessPoolDataSimple> selectSimpleBusinessPools(BusinessPoolPageParam pageParam);

    /**
     * 查询满足条件的业务池数量
     *
     * @param param 查询参数
     * @return
     */
    long countSimpleBusinessPool(BusinessPoolPageParam param);

    /**
     * 查询集团下的业务池集合
     *
     * @param groupId 集团id
     * @return
     */
    List<BusinessPoolSimple> selectSimpleBusinessPoolsByGroupId(@Param("groupId") Long groupId);

    /**
     * 查询集团下的业务池集合
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    List<BusinessPoolSimple2> selectSimple2BusinessPoolsByGroupId(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

    /**
     * 判断集团下的业务池名称是否存在
     *
     * @param groupId 集团id
     * @param name    业务池名称
     * @return
     */
    boolean isExistByName(@Param("groupId") Long groupId, @Param("name") String name);

    /**
     * 更新业务池名称
     *
     * @param id   业务池id
     * @param name 业务池名称
     * @return
     */
    int updateBusinessPoolName(@Param("id") Long id, @Param("name") String name);

    //region 获取指定集团的积分池列表，支持分页查询

    /**
     * 获取指定集团的积分池列表，支持分页查询
     *
     * @param request 查询实体
     * @return
     */
    List<BonusPoolSimple> selectBonusPoolPage(BonusPoolPageParam request);

    /**
     * 获取指定集团的积分池列表分页总数量
     *
     * @param request 查询实体
     * @return
     */
    Long countBonusPoolPage(BonusPoolPageParam request);
    //endregion

    /**
     * 获取指定积分池的详细信息
     *
     * @param groupId     集团ID
     * @param projectId   项目Id
     * @param bonuspollId 积分池ID
     * @return
     */
    BonusPoolSimple selectBonusPoolById(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("bonuspollId") Long bonuspollId);

    /**
     * 分页查询用户拥有的业务池（包含会员等级、可用积分）
     *
     * @param param 查询参数
     * @return
     */
    List<BusinessPoolDataWrapper2> selectListIncludeCardLevelAndBonus(BusinessPoolPageQuery2Param param);

    /**
     * 统计用户拥有的业务池数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountIncludeCardLevelAndBonus(BusinessPoolPageQuery2Param param);

    List<BusinessPool> selectByIds(@Param("ids") List<Long> ids);

    /**
     * 通过项目id和业务池类型查询业务池及项目信息
     *
     * @param projectId        项目id
     * @param businessPoolType 业务池类型，1-会员池，2-积分池
     * @return
     */
    BusinessPoolWrapper selectWrapperByProjectId(@Param("projectId") Long projectId, @Param("businessPoolType") Integer businessPoolType);
}
