package com.jd.mallcoo.crm.mp.objmapping;

import cn.hutool.core.bean.BeanUtil;
import com.jd.mallcoo.crm.mp.contract.request.BonusHistoryUserAuditPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusHistoryUserPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusHistoryUserAuditDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusHistoryUserWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserAuditPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.BonusHistoryUserWrapper;
import com.jd.mallcoo.crm.mp.es.entity.ESBonusHistoryUser;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserGroupExport;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserProjectExport;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Mappings;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@Mapper
public interface BonusHistoryUserMapping {

    BonusHistoryUserMapping INSTANCE = Mappers.getMapper(BonusHistoryUserMapping.class);

    default BonusHistoryUserPageQueryParam toParam(BonusHistoryUserPageQueryRequest request) {
        BonusHistoryUserPageQueryParam param = new BonusHistoryUserPageQueryParam();
        BeanUtil.copyProperties(request, param);
        if (param != null) {
            param.setDiscardStatus(toDiscardStatus(request.getStatus()));
            param.setAuditStatus(toAuditStatus(request.getStatus()));
        }

        return param;
    }

    Page<BonusHistoryUserWrapperDTO> toPageDTO(Page<BonusHistoryUserWrapper> data);

    BonusHistoryUserWrapperDTO toPageDTO(BonusHistoryUserWrapper wrapper);

    BonusHistoryUserAuditPageQueryParam toAuditParam(BonusHistoryUserAuditPageQueryRequest request);

    Page<BonusHistoryUserAuditDTO> toAuditPageDTO(Page<BonusHistoryUser> data);

    BonusHistoryUserProjectExport toProject(BonusHistoryUserGroupExport data);

    List<BonusHistoryUserProjectExport> toProjectList(List<BonusHistoryUserGroupExport> list);

    private Integer toDiscardStatus(Integer status) {
        if (status == null) {
            return null;
        }

        if (status == 1) {
            //正常
            return 1;
        }

        if (status == 2) {
            //作废
            return 2;
        }

        return null;
    }

    private Integer toAuditStatus(Integer status) {
        if (status == null) {
            return null;
        }

        if (status == 1) {
            //正常
            return 0;
        }
        if (status == 3) {
            //异常已通过
            return 1;
        }
        if (status == 4) {
            //异常已关闭
            return 2;
        }
        if (status == 5) {
            //异常待处理
            return 3;
        }

        return null;
    }

    BonusHistoryUserWrapper toBonusHistoryUserWrapper(ESBonusHistoryUser item);

    @Mappings({
            @Mapping(source = "bonusActivityRuleInfoList", target = "bonusActivityRuleInfoList", ignore = true)
    })
    BonusHistoryUser toBonusHistoryUser(ESBonusHistoryUser item);
}
