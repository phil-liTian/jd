package com.jd.mallcoo.data.exportservice.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.export.*;
import com.jd.mallcoo.crm.pojo.BonusPreClearingCollect;
import com.jd.mallcoo.crm.pojo.ExportTask;
import org.apache.ibatis.annotations.Param;

import java.util.List;

public interface ExportTaskMapper extends BaseMapper<ExportTask> {
    /**
     * 查询导出会员列表（集团）
     *
     * @param param
     * @return
     */
    List<MemberGroupExport> selectMemberExport(ExportTaskQueryParam param);

    /**
     * 查询集团下最大的会员Id
     *
     * @param groupId 集团Id
     * @return
     */
    long selectMaxMemberId(@Param("groupId") long groupId);

    /**
     * 查询导出用户列表（集团）
     *
     * @param param
     * @return
     */
    List<UserInfoExport> selectGroupUserExport(ExportTaskQueryParam param);

    /**
     * 查询导出用户可用积分列表
     *
     * @param param
     * @return
     */
    List<UserBonusExport> selectUserBonusExport(ExportTaskQueryParam param);

    /**
     * 查询导出升降级记录列表
     *
     * @param param
     * @return
     */
    List<GradeRecordGroupExport> selectGradeRecordExport(ExportTaskQueryParam param);

    /**
     * 查询导出积分变更记录列表
     *
     * @param param
     * @return
     */
    List<BonusHistoryUserGroupExport> selectBonusHistoryUserExport(ExportTaskQueryParam param);

    /**
     * 查询导出消费积分记录列表
     *
     * @param param
     * @return
     */
    List<ConsBonusHistoryExportWrapper> selectConsBonusHistoryExport(ExportTaskQueryParam param);

    /**
     * 查询支付详情列表
     *
     * @param
     * @return
     */
    List<ConsumePayExportWrapper> selectConsumePayList(@Param("tradeIds") List<String> tradeIds, @Param("projectIds") List<Long> projectIds);

    /**
     * 查询优惠详情列表
     *
     * @param
     * @return
     */
    List<ConsumePromotionExportWrapper> selectConsumePromotionList(@Param("tradeIds") List<String> tradeIds, @Param("projectIds") List<Long> projectIds);

    /**
     * 查询退货退积分记录列表
     *
     * @param param
     * @return
     */
    List<ReturnBonusHistoryGroupExport> selectReturnBonusHistoryExport(ExportTaskQueryParam param);

    /**
     * 查询导出客服台积分记录列表
     *
     * @param param
     * @return
     */
    List<CsTicketBonusExportWrapper> selectCsTicketBonusExport(ExportTaskQueryParam param);

    /**
     * 查询导出异常积分审核记录列表
     *
     * @param param
     * @return
     */
    List<BonusHistoryAuditExport> selectBonusHistoryAuditExport(ExportTaskQueryParam param);

    /**
     * 查询积分对账单列表
     *
     * @param param
     * @return
     */
    List<PointStatementExport> selectPointStatementList(ExportTaskQueryParam param);

    List<PointCollectExport> selectProjectBonusList(ExportTaskQueryParam param);

    List<BonusPreClearingCollect> selectBonusPreClearingList(ExportTaskQueryParam param);

    /**
     * 查询导出业态列表
     *
     * @param param
     * @return
     */
    List<CategoryExport> selectCategoryListExport(ExportTaskQueryParam param);

    /**
     * 查询导出商户列表
     *
     * @param param
     * @return
     */
    List<ShopExport> selectShopListExport(ExportTaskQueryParam param);

    /**
     * 查询会员降级进度列表
     *
     * @param param
     * @return
     */
    List<MemberPreDeExport> selectMemberPreDeListExport(ExportTaskQueryParam param);

    /**
     * 导出降级白名单
     *
     * @param param
     * @return
     */
    List<GradeWhiteExport> selectGradeWhiteListExport(ExportTaskQueryParam param);

    /**
     * 查询积分清零明细列表
     *
     * @param bonusHistoryUserIds 积分变更记录Id集合
     * @return
     */
    List<BonusClearDetail> getBonusClearDetails(@Param("bonusHistoryUserIds") List<Long> bonusHistoryUserIds);

    /**
     * 黑白名单导出
     * @param param
     * @return
     */
    List<RiskUserRecordExport> selectRiskUserRecordExport(ExportTaskQueryParam param);
}
