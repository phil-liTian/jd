package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.OpenConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.OpenConfigWrapper;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * <p>
 * 开放平台配置 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-07
 */
public interface OpenConfigMapper extends BaseMapper<OpenConfig> {

    /**
     * 查询
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    OpenConfig selectOneByGroupIdProjectId(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

    /**
     * 查询
     *
     * @param id 开放平台配置id
     * @return
     */
    OpenConfig selectById(@Param("id") @NotNull Long id);

    /**
     * 查询列表
     *
     * @param param 查询参数
     * @return
     */
    List<OpenConfigWrapper> selectPage(@NotNull OpenConfigPageQueryParam param);

    /**
     * 统计数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCount(@NotNull OpenConfigPageQueryParam param);
}
