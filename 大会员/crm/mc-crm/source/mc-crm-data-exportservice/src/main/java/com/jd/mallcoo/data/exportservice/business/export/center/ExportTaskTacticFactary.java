package com.jd.mallcoo.data.exportservice.business.export.center;

import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.data.exportservice.business.export.center.tactics.*;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;

@Component
public class ExportTaskTacticFactary {
    @Resource
    private ExportMemberListTac exportMemberListTac;
    @Resource
    private ExportUserListTac exportUserListTac;
    @Resource
    private ExportUserBonusListTac exportUserBonusListTac;
    @Resource
    private ExportGradeRecordListTac exportGradeRecordListTac;
    @Resource
    private ExportBonusHistoryUserListTac exportBonusHistoryUserListTac;
    @Resource
    private ExportConsBonusHistoryListTac exportConsBonusHistoryListTac;
    @Resource
    private ExportReturnBonusHistoryListTac exportReturnBonusHistoryListTac;
    @Resource
    private ExportCsTicketBonusListTac exportCsTicketBonusListTac;
    @Resource
    private ExportBonusHistoryAuditListTac exportBonusHistoryAuditListTac;
    @Resource
    private ExportPointStatementTac exportPointStatementTac;
    @Resource
    private ExportBonusPreClearingStandardTac exportBonusPreClearingStandardTac;
    @Resource
    private ExportBonusPreClearingBeforTimeTac exportBonusPreClearingBeforTimeTac;
    @Resource
    private ExportCategoryListTac exportCategoryListTac;
    @Resource
    private ExportShopListTac exportShopListTac;
    @Resource
    private ExportUserPreClearBonsTac exportUserPreClearBonsTac;
    @Resource
    private ExportMemberPreDeListTac exportMemberPreDeListTac;
    @Resource
    private ExportGradeWhiteTac exportGradeWhiteTac;

    @Resource
    private ExportRiskUserRecordTac exportRiskUserRecordTac;


    public AbstractExportTaskTacticSuper handlerFactory(ExportTaskTypeEnum taskType) {
        switch (taskType) {
            case MEMBERLISTGROUP:
            case MEMBERLISTPROJECT: {
                return exportMemberListTac;
            }
            case USERLIST: {
                return exportUserListTac;
            }
            case USERBONUSLIST: {
                return exportUserBonusListTac;
            }
            case GRADERECORDLISTGROUP:
            case GRADERECORDLISTPROJECT:
                return exportGradeRecordListTac;
            case BONUSHISTORYLISTUSERGROUP:
            case BONUSHISTORYLISTUSERPROJECT:
                return exportBonusHistoryUserListTac;
            case CONSBONUSHISTORYLISTGROUP:
            case CONSBONUSHISTORYLISTPROJECT:
                return exportConsBonusHistoryListTac;
            case RETURNBONUSHISTORYLISTGROUP:
            case RETURNBONUSHISTORYLISTPROJECT:
                return exportReturnBonusHistoryListTac;
            case CSTICKETBONUSLIST:
                return exportCsTicketBonusListTac;
            case BONUSHISTORYAUDITLIST:
                return exportBonusHistoryAuditListTac;
            case POINT_STATEMENT:
                return exportPointStatementTac;
            case BONUS_PRE_CLEARING_STANDARD:
                return exportBonusPreClearingStandardTac;
            case BONUS_PRE_CLEARING_BEFOR_TIME:
                return exportBonusPreClearingBeforTimeTac;
            case CATEGORYLIST:
                return exportCategoryListTac;
            case SHOPLIST:
                return exportShopListTac;
            case USER_PRE_CLEAR_BONUS:
                return exportUserPreClearBonsTac;
            case MEMBER_PRE_DE_LIST:
                return exportMemberPreDeListTac;
            case GRADE_WHITE_LIST:
                return exportGradeWhiteTac;
            case RISK_USER_RECORD_LIST_GROUP:
            case RISK_USER_RECORD_LIST_PROJECT:
                return exportRiskUserRecordTac;
            default: {
                return null;
            }
        }
    }
}
