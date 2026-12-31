package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.ChangeMobileHistoryPageQueryParam;
import com.jd.mallcoo.crm.pojo.ChangeMobileHistory;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * <p>
 * 更改手机号记录 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface ChangeMobileHistoryMapper extends BaseMapper<ChangeMobileHistory> {
    /**
     * 分页查询用户的手机号变更记录
     *
     * @param param 查询参数
     * @return
     */
    List<ChangeMobileHistory> selectPageByUserId(ChangeMobileHistoryPageQueryParam param);

    /**
     * 统计用户的手机号变更记录数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountByUserId(ChangeMobileHistoryPageQueryParam param);
}
