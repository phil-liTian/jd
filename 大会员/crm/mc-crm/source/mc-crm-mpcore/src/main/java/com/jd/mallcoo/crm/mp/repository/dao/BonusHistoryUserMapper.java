package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserAuditPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserWrapper;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserExport;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 会员积分变更历史 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface BonusHistoryUserMapper extends BaseMapper<BonusHistoryUser> {

    /**
     * 查询积分变更记录列表
     *
     * @param param 查询参数
     * @return
     */
    List<BonusHistoryUserWrapper> selectPageWrapper(BonusHistoryUserPageQueryParam param);

    /**
     * 统计积分变更记录数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountWrapper(BonusHistoryUserPageQueryParam param);

    /**
     * 查询异常积分列表
     *
     * @param param 查询参数
     * @return
     */
    List<BonusHistoryUser> selectAuditList(BonusHistoryUserAuditPageQueryParam param);

    /**
     * 统计异常积分数量
     *
     * @param param 查询参数
     * @return
     */
    long selectAuditCount(BonusHistoryUserAuditPageQueryParam param);

    /**
     * 查询积分变更记录需要导出的列表
     *
     * @param param
     * @return
     */
    List<BonusHistoryUserExport> selectDownloadList(BonusHistoryUserPageQueryParam param);

    /**
     * 查询积分变更记录需要导出的数量
     *
     * @param param
     * @return
     */
    long selectDownloadCount(BonusHistoryUserPageQueryParam param);

    /**
     * 通过项目id和refId查询积分变更记录
     *
     * @param projectId 项目id
     * @param refId     refId
     * @return
     */
    BonusHistoryUser selectOneByRefId(@Param("projectId") Long projectId, @Param("refId") String refId);
}
