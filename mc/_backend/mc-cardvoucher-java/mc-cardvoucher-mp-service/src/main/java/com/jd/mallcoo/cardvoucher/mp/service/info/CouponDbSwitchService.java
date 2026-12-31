package com.jd.mallcoo.cardvoucher.mp.service.info;

import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UseDetailExportParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewBase;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.config.SwitchConfigRequest;
import com.jd.mallcoo.cardvoucher.entity.basic.SwitchConfig;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.business.SwitchBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.basic.SwitchConfigRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.es.CardVoucherInfoESRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherInfoService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 券明细查询service（支持切换db）
 * 对应 C#: Mc.CardVoucher.MP.Service.Info.CouponDbSwitchService
 */
@Service
public class CouponDbSwitchService {

    @Autowired
    private CardVoucherInfoService cardVoucherInfoService;

    @Autowired
    private CardVoucherInfoESRepository couponEsRepository;

//    @Autowired
//    private CardVoucherInfoDorisRepository couponDorisRepository;

    @Autowired
    private SwitchConfigRepository switchConfigRepository;

    /**
     * 券核销分页查询[后台]
     *
     * @param param 参数
     * @return 结果
     */
    public Tuple<List<CardVoucherInfo>, Long> getMPVerificationPageList(VoucherDetailsListView param) throws Exception {
//        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            return couponDorisRepository.getMPVerificationPageList(param);
//        } else {
//            return couponEsRepository.getMPVerificationPageList(param);
//        }
        return couponEsRepository.getMPVerificationPageList(param);
    }

    /**
     * 分页查询[后台]-页码分页
     *
     * @param param 券明细查询条件DTO
     * @return 结果
     */
    public Tuple<List<CardVoucherInfo>, Long> getPageList(VoucherDetailsListView param) throws Exception {
//        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            return couponDorisRepository.getPageList(param);
//        } else {
//            return couponEsRepository.getPageList(param);
//        }
        return couponEsRepository.getPageList(param);
    }

    /**
     * 分页查询[后台]-无页码分页（上一页下一页）
     *
     * @param param 券明细查询条件DTO
     * @return 结果
     */
    public Tuple<List<CardVoucherInfo>, Long> getPageWithOutPageNumber(VoucherDetailsListViewNoNumber param) throws Exception {
//        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            return couponDorisRepository.getPageWithOutPageNumber(param);
//        } else {
//            return couponEsRepository.getPageWithOutPageNumber(param);
//        }
        return couponEsRepository.getPageWithOutPageNumber(param);
    }

    /**
     * 券明细列表导出查询
     *
     * @param selectWhereJson 查询条件JSON
     * @param limit           限制数量
     * @param searchAfterID   搜索起始ID
     * @return 券列表
     */
    public List<CardVoucherInfo> getExportList(String selectWhereJson, int limit, Long searchAfterID) throws Exception {
        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            VoucherDetailsListViewNoNumber param = JsonUtil.parseObject(selectWhereJson, VoucherDetailsListViewNoNumber.class);
//            return couponDorisRepository.getExportList(param, limit, searchAfterID);
//        } else {
//            var tuple = couponEsRepository.getExportList(selectWhereJson, limit, searchAfterID);
//        }
        var tuple = couponEsRepository.getExportList(selectWhereJson, limit, searchAfterID);
        return tuple.getList();
    }

    /**
     * 获取要导出的总数量
     *
     * @param selectWhereJson 查询条件JSON
     * @return 总数量
     */
    public long getExportCount(String selectWhereJson) throws Exception {
//        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            VoucherDetailsListViewNoNumber param = JsonUtil.parseObject(selectWhereJson, VoucherDetailsListViewNoNumber.class);
//            return couponDorisRepository.getExportCount(param);
//        } else {
//            return couponEsRepository.getExportCount(selectWhereJson);
//        }
        return couponEsRepository.getExportCount(selectWhereJson);
    }

    /**
     * 获取查询条件拼接成的json字符串
     *
     * @param param 券明细查询条件DTO
     * @return JSON字符串
     */
    public String getSelectWhereJson(VoucherDetailsListViewBase param) {
        SwitchConfig config = getConfigByEsDoris();
        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
            return JsonUtil.serialize(param);
        } else {
            return couponEsRepository.getSelectWhereJson(param);
        }
    }

    /**
     * 猫管家券核销列表导出任务用 - 列表分页
     *
     * @param request   查询条件对象
     * @param pageSize  每页条数
     * @param pageIndex 当前页码
     * @return 券列表
     */
    public List<CardVoucherInfo> getUseDetailList(UseDetailExportParam request, int pageIndex, int pageSize) throws Exception {
//        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            return couponDorisRepository.getUseDetailList(request, pageIndex, pageSize);
//        } else {
//            return couponEsRepository.getUseDetailList(request, pageIndex, pageSize);
//        }
        return couponEsRepository.getUseDetailList(request, pageIndex, pageSize);
    }

    /**
     * 猫管家券核销列表导出任务用 - 总数据量
     *
     * @param request 请求
     * @return 总数据量
     */
    public long getUseDetailListTotalCount(UseDetailExportParam request) throws Exception {
//        SwitchConfig config = getConfigByEsDoris();
//        if (config.getSwitchState() == SwitchBusiness.ES_DORIS_SWITCH_STATE_DORIS) {
//            return couponDorisRepository.getUseDetailListTotalCount(request);
//        } else {
//            return couponEsRepository.getUseDetailListTotalCount(request);
//        }
        return couponEsRepository.getUseDetailListTotalCount(request);
    }

    /**
     * 获取es/doris的配置
     *
     * @return 开关配置
     */
    private SwitchConfig getConfigByEsDoris() {
        SwitchConfig config = switchConfigRepository.getByName(SwitchBusiness.ES_DORIS_SWITCH_NAME);
        if (config == null) {
            // 没配置时默认走es
            config = new SwitchConfig();
            config.setTypeName(SwitchBusiness.ES_DORIS_SWITCH_NAME);
            config.setSwitchState(SwitchBusiness.ES_DORIS_SWITCH_STATE_ES);
        }
        return config;
    }

    /**
     * 新增一条指定配置
     *
     * @param request 请求
     * @return 结果
     */
    public Result addConfig(SwitchConfigRequest request) {
        SwitchConfig config = switchConfigRepository.getByName(request.getTypeName());
        if (config != null) {
            return new Result(Code.DataAlreadyExists.getCode(),
                    "配置已存在，无法新增");
        }

        SwitchConfig entity = new SwitchConfig();
        entity.setTypeName(request.getTypeName());
        entity.setSwitchState(request.getSwitchState());
        entity.setDesc(request.getDesc());
        entity.setCreateTime(java.time.LocalDateTime.now());
        entity.setUpdateTime(java.time.LocalDateTime.now());

        switchConfigRepository.insert(entity);

        return new Result();
    }

    /**
     * 修改指定配置
     *
     * @param request 请求
     * @return 结果
     */
    public Result updateConfig(SwitchConfigRequest request) {
        SwitchConfig config = switchConfigRepository.getByName(request.getTypeName());
        if (config == null) {
            return new Result(Code.DataEmpty.getCode(),
                    "未找到对应配置数据");
        }

        switchConfigRepository.updateByName(request.getTypeName(), request.getSwitchState(), request.getDesc());
        return new Result();
    }
}
