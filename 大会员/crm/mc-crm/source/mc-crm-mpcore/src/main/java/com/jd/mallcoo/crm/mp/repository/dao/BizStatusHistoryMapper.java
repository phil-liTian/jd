package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.pojo.BizStatusHistory;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 业务状态变更记录 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface BizStatusHistoryMapper extends BaseMapper<BizStatusHistory> {

    /**
     * 分页查询用户冻结解冻记录
     *
     * @param param 查询参数
     * @return
     */
    List<UserBizStatusHistory> selectListOfUser(UserBizStatusHistoryPageQueryParam param);

    /**
     * 统计用户冻结解冻记录数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountOfUser(UserBizStatusHistoryPageQueryParam param);

    /**
     * 分页查询会员冻结解冻记录
     *
     * @param param 查询参数
     * @return
     */
    List<MemberBizStatusHistory> selectListOfMember(MemberBizStatusHistoryPageQueryParam param);

    /**
     * 统计会员冻结解冻记录数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountOfMember(MemberBizStatusHistoryPageQueryParam param);

    /**
     * 批量添加会员冻结解冻记录
     *
     * @param bizStatusHistories 批量参数
     * @return
     */
    int insertBatch(@Param("list") List<BizStatusHistory> bizStatusHistories);
}
