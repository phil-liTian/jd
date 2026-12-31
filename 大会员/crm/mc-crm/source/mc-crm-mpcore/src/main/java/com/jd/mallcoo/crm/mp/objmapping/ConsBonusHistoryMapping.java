package com.jd.mallcoo.crm.mp.objmapping;

import cn.hutool.core.bean.BeanUtil;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryDetail;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryExportWrapper;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.es.entity.ESConsBonusHistory;
import com.jd.mallcoo.crm.mp.export.ConsBonusHistoryGroupExport;
import com.jd.mallcoo.crm.mp.export.ConsBonusHistoryProjectExport;
import com.jd.mallcoo.crm.pojo.*;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;
import org.springframework.util.CollectionUtils;

import java.util.List;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
@Mapper
public interface ConsBonusHistoryMapping {

    ConsBonusHistoryMapping INSTANCE = Mappers.getMapper(ConsBonusHistoryMapping.class);

    default ConsBonusHistoryPageQueryParam toParam(ConsBonusHistoryPageQueryRequest request) {
        ConsBonusHistoryPageQueryParam param = new ConsBonusHistoryPageQueryParam();
        BeanUtil.copyProperties(request, param);
        if (param != null) {
            param.setDiscardStatus(toDiscardStatus(request.getStatus()));
            param.setAuditStatus(toAuditStatus(request.getStatus()));
        }

        return param;
    }

    Page<ConsBonusHistoryWrapperDTO> toPageDTO(Page<ConsBonusHistoryWrapper> data);

    ConsBonusHistoryWrapperDTO toPageDTO(ConsBonusHistoryWrapper wrapper);

    ConsBonusHistoryDetail toDetail(ConsBonusHistory consBonusHistory);

    ConsBonusHistoryDetailDTO toDetailDTO(ConsBonusHistoryDetail detail);

    default ConsBonusHistoryDetailDTO toDetailDTOExt(ConsBonusHistoryDetail detail){
        ConsBonusHistoryDetailDTO dto = this.toDetailDTO(detail);

        //处理退货退积分的支付方式
        if (!CollectionUtils.isEmpty(dto.getReturnBonusHistories())) {
            if (!CollectionUtils.isEmpty(detail.getReturnConsumePays())) {
                dto.getReturnBonusHistories().forEach(x->{
                    var _returnConsumePays=detail.getReturnConsumePays().stream().filter(z->z.getReturnBonusHisId().equals(x.getId())).collect(Collectors.toList());
                    if(_returnConsumePays!=null && _returnConsumePays.size()>0)
                    {
                        var returnPayDTOList=this.toReturnPayDTOList(_returnConsumePays);
                        x.setReturnConsumePays(returnPayDTOList);
                    }
                });
            }
        }

        return dto;
    }

    ConsumeSkuDTO toSkuDTO(ConsumeSku sku);

    ConsumePayDTO toPayDTO(ConsumePay pay);

    ReturnConsumePayDTO toReturnPayDTO(ReturnConsumePay pay);

    List<ReturnConsumePayDTO> toReturnPayDTOList(List<ReturnConsumePay> pay);

    ConsumePromotionDTO toPromotionDTO(ConsumePromotion promotion);

    ReturnBonusHistoryDTO tohistoryDTO(ReturnBonusHistory history);

    ConsBonusHistoryDTO toDTO(ConsBonusHistory consBonusHistory);

    ConsBonusHistoryProjectExport toProject(ConsBonusHistoryGroupExport data);

    List<ConsBonusHistoryProjectExport> toProjectList(List<ConsBonusHistoryGroupExport> list);

    ConsBonusHistoryGroupExport toGroup(ConsBonusHistoryExportWrapper p);

    List<ConsBonusHistoryGroupExport> toGroupList(List<ConsBonusHistoryExportWrapper> list);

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

    ConsBonusHistoryWrapper toConsBonusHistoryWrapper(ESConsBonusHistory item);
}
