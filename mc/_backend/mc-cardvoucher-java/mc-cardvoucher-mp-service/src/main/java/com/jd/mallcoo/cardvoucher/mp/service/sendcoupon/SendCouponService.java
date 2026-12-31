package com.jd.mallcoo.cardvoucher.mp.service.sendcoupon;

import com.jd.mallcoo.cardvoucher.contract.dto.history.Article;
import com.jd.mallcoo.cardvoucher.contract.dto.history.WXCallbackToSendCouponModel;
import com.jd.mallcoo.cardvoucher.contract.dto.history.WXCallbackToSendCouponParam;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.ScanCode;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.SendCouponInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ScanCodeState;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.ScanCodeRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.SendCouponInfoRepository;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 发券服务
 * 对应 C#: Mc.CardVoucher.MP.Service.SendCoupon.SendCouponService
 */
@Service
public class SendCouponService {

    @Autowired
    private SendCouponInfoRepository sendCouponInfoRepository;

    @Autowired
    private ScanCodeRepository scanCodeRepository;

    /**
     * 微信回调发券
     *
     * @param param   参数
     * @param article 文章
     * @return 响应
     */
    public ResultVO<WXCallbackToSendCouponModel> wxCallbackToSendCoupon(WXCallbackToSendCouponParam param, Article article) {
        ResultVO<WXCallbackToSendCouponModel> result = new ResultVO<>();

        if (param.getMallID() < 1 || param.getQrID() == null || param.getQrID().isEmpty() || param.getOpenID() == null || param.getOpenID().isEmpty()) {
            result.code = (Code.ParameterError.getCode());
            result.msg = (Code.ParameterError.getDesc());
            return result;
        }

        // 获取发券信息
        SendCouponInfo sci = sendCouponInfoRepository.getByQrIdAndMallId(param.getQrID(), param.getMallID());
        if (sci == null) {
            result.code = (Code.ParameterError.getCode());
            result.msg = (Code.ParameterError.getDesc() + "，发券信息不存在！");
            return result;
        }

        // 判断是否需要修改扫码状态
        if (sci.getScanCodeState() == ScanCodeState.NotScan.getCode()) {
            // 修改扫码状态
            sendCouponInfoRepository.modifyScanCodeState(sci.getId(), ScanCodeState.Scan);
        }

        // 新增扫码信息
        ScanCode scanCode = new ScanCode();
        scanCode.setMallID(param.getMallID());
        scanCode.setSendCouponInfoID(sci.getId());
        scanCode.setUiD(param.getUid());
        scanCode.setWxOpenID(param.getOpenID());
        scanCodeRepository.add(scanCode);

        // 组装返回结果
        WXCallbackToSendCouponModel wxctscm = new WXCallbackToSendCouponModel();
        article.setUrl(String.format(article.getUrl(), param.getMallID(), sci.getId()));
        wxctscm.getArticleList().add(article);

        result.code = (Code.Success.getCode());
        result.msg = (Code.Success.getDesc());
        result.data = (wxctscm);
        return result;
    }
}
