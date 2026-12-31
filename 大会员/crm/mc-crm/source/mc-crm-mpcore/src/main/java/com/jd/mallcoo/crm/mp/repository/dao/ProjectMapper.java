package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.pojo.Project;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public interface ProjectMapper extends BaseMapper<Project> {

    /**
     * 查询有效的项目
     *
     * @param id 项目id
     * @return
     */
    Project selectById(@NotNull @Param("id") Long id);

    /**
     * 查询集团下的项目集合（项目无对应的业务池）
     *
     * @param groupId             集团id
     * @param businessPoolType    业务池类型，项目必须无对应的业务池
     * @param availableProjectIds
     * @return
     */
    List<ProjectBase> selectBaseProjects(@Param("groupId") Long groupId, @Param("businessPoolType") Integer businessPoolType, @Param("availableProjectIds") List<Long> availableProjectIds);

    /**
     * 查询所有项目
     *
     * @return
     * @param availableProjectIds
     */
    List<ProjectBase> selectAllSimpleProjects(@Param("availableProjectIds") List<Long> availableProjectIds);

    /**
     * 分页查询项目集合
     *
     * @param param 查询参数
     * @return
     */
    List<ProjectSimple> selectSimpleProjects(ProjectSimplePageParam param);

    /**
     * 统计项目数量
     *
     * @param param 统计条件
     * @return
     */
    long countSimpleProject(ProjectSimplePageParam param);

    /**
     * 通过主键获取会员池Id
     *
     * @param id
     * @return
     */
    Long selectMemberPoolIdByProjectId(@Param("id") Long id);

    /**
     * 通过主键获取积分池Id
     *
     * @param id
     * @return
     */
    Long selectBonusPoolIdByProjectId(@Param("id") Long id);

    int updateBusinessPoolIdForeach(@Param("list") List<ProjectPoolInfo> projectPoolInfos);

    /**
     * 判断集团下的项目名称是否存在
     *
     * @param groupId 集团id
     * @param name    项目名称
     * @return
     */
    boolean isExistByNameUnderGroupId(@Param("groupId") Long groupId, @Param("name") String name);

    /**
     * 判断项目名称是否存在
     *
     * @param name 项目名称
     * @return
     */
    boolean isExistByName(@Param("name") String name);

    /**
     * 通过项目id集合查询项目名称
     *
     * @param projectIds 项目id集合
     * @return
     */
    List<ProjectBase> selectProjectNamesById(@Param("projectIds") List<Long> projectIds);

    /**
     * 查询业务池下的项目id列表
     *
     * @param businessPoolId 业务池id
     * @return
     */
    List<Long> selectIdsByBusinessPoolId(@Param("businessPoolId") Long businessPoolId);

    /**
     * 查询集团的项目列表
     *
     * @param groupId    集团id
     * @param projectIds 项目id列表
     * @return
     */
    List<Project> selectByGroupIdAndIds(@Param("groupId") Long groupId, @Param("projectIds") List<Long> projectIds);

    List<ProjectBase> selectSimpleProjectByBusinessPoolId(@Param("businessPoolId") Long businessPoolId);

    List<GroupProjectDTO> getMallListByQuery(GetMallListByQueryParam request);

    Long getMallCountByQuery(GetMallListByQueryParam request);

    List<ProjectBase> getListByBonusPoolIds(@Param("groupId") Long groupId, @Param("poolIds") List<Long> poolIds);

    List<Project> selectListByGroupId(@Param("groupId") Long groupId);
}
