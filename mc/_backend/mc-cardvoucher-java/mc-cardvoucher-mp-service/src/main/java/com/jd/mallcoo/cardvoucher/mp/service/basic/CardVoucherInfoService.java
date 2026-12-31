package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultT;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.service.info.CouponDbSwitchService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 卡券信息服务
 * 对应 C#: Mc.CardVoucher.MP.Service.Basic.CardVoucherInfoService
 */
@Service
public class CardVoucherInfoService {

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    @Autowired
    private CouponDbSwitchService couponDbSwitchService;

    /**
     * 通过IDList查询
     *
     * @param idList ID集合
     * @return 列表
     */
    public List<CardVoucherInfo> getCVInfoList(List<Long> idList) {
        return cardVoucherInfoRepository.getByIDList(idList);
    }

    /**
     * 分页查询(后台)
     *
     * @param param 券明细列表查询条件DTO
     * @return 结果
     */
    public ResultT<List<CardVoucherInfo>> getPageList(VoucherDetailsListView param) throws Exception {
        Tuple<List<CardVoucherInfo>, Long> data = couponDbSwitchService.getPageList(param);

        ResultT<List<CardVoucherInfo>> result = new ResultT<>();
        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setCount(data.getSecond());
        result.setData(data.getFirst());
        return result;
    }

    /**
     * 分页查询(后台)【无页码分页】
     *
     * @param param 券明细列表查询条件DTO
     * @return 结果
     */
    public ResultT<List<CardVoucherInfo>> getPageWithOutPageNumber(VoucherDetailsListViewNoNumber param) throws Exception {
        // 越权
        if (param.getMallID() <= 0 && param.getGroupID() <= 0) {
            ResultT<List<CardVoucherInfo>> result = new ResultT<>();
            result.setCode(Code.ParameterError.getCode());
            result.setMessage("请传入商场ID或者集团ID");
            return result;
        }

        Tuple<List<CardVoucherInfo>, Long> data = couponDbSwitchService.getPageWithOutPageNumber(param);

        ResultT<List<CardVoucherInfo>> result = new ResultT<>();
        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setCount(data.getSecond());
        result.setData(data.getFirst());
        return result;
    }

    /**
     * 获取券明细列表的es查询条件并转换成json字符串
     *
     * @param param 参数
     * @return JSON字符串
     */
    public String getSelectWhereJson(com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewBase param) {
        return couponDbSwitchService.getSelectWhereJson(param);
    }

    /**
     * 根据商场ID与VCode查询卡券ID
     *
     * @param mallId 商场ID
     * @param vcode  券码
     * @return 卡券信息
     */
    public CardVoucherInfo getCVIIDByVCode(long mallId, String vcode) {
        return cardVoucherInfoRepository.getCVIIDByVCode(mallId, vcode);
    }


}
