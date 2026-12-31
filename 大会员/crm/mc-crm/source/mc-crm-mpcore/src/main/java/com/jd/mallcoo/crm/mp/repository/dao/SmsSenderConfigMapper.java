package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigWrapper;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * <p>
 * 短信发送配置 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-07
 */
public interface SmsSenderConfigMapper extends BaseMapper<SmsSenderConfig> {

    /**
     * 查询有效的项目的短信发送配置
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    SmsSenderConfig selectOneByGroupIdProjectId(@Param("groupId") Long groupId, @Param("projectId") @NotNull Long projectId);

    /**
     * 通过id查询有效的短信发送配置
     *
     * @param id 短信发送配置id
     * @return
     */
    SmsSenderConfig selectById(@Param("id") @NotNull Long id);

    /**
     * 查询列表
     *
     * @param param 查询参数
     * @return
     */
    List<SmsSenderConfigWrapper> selectPage(@NotNull SmsSenderConfigPageQueryParam param);

    /**
     * 统计数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCount(@NotNull SmsSenderConfigPageQueryParam param);
}
