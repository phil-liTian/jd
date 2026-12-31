package com.jd.mallcoo.service.service.inference.validation;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.SourceTypeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.BaseNumberUtil;
import com.jd.mallcoo.service.contract.InferenceRequest;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

/**
 * 识别请求输入校验（大小/必填兜底，只读不修改原图）
 *
 * @author mallcoo
 */
@Service
public class InferenceValidationService {
    private static final Logger logger = LoggerFactory.getLogger(InferenceValidationService.class);
    private static final int MAX_IMAGE_BYTES = 10 * 1024 * 1024;   // 单图 ≤10MB
    private static final int MAX_PAYLOAD_BYTES = 20 * 1024 * 1024; // 总 payload ≤20MB

    /**
     * 校验识别请求，超限抛 BizException
     */
    public void validate(InferenceRequest request) {
        // 1. mallId 正数
        if (BaseNumberUtil.lteZero(request.getMallId()) && BaseNumberUtil.eq(request.getSourceType(), SourceTypeEnum.PHOTOBONUS.getCode())) {
            throw new BizException(CodeEnum.BAD_REQUEST.getCode(), "商场ID必须为正数");
        }
        // 2. orderNo 非空且 ≤64
        if (StrUtil.isBlank(request.getOrderNo()) || request.getOrderNo().length() > 64) {
            throw new BizException(CodeEnum.BAD_REQUEST.getCode(), "订单号不能为空且长度不能超过64");
        }
        // 3. 主图/对比图字节大小校验（Controller 已转 byte[]，无需 base64 解码）
        byte[] imageBytes = request.getImageByteData();
        byte[] compareImageBytes = request.getCompareImageByteData();
        if (imageBytes != null && imageBytes.length > MAX_IMAGE_BYTES) {
            logger.warn("识别图片超限 orderNo={}, bytes={}", request.getOrderNo(), imageBytes.length);
            throw new BizException(CodeEnum.BAD_REQUEST.getCode(), "图片大小不能超过10MB");
        }
        if (compareImageBytes != null && compareImageBytes.length > MAX_IMAGE_BYTES) {
            logger.warn("识别对比图超限 orderNo={}, bytes={}", request.getOrderNo(), compareImageBytes.length);
            throw new BizException(CodeEnum.BAD_REQUEST.getCode(), "对比图大小不能超过10MB");
        }
        // 4. payload 总量（图片总字节 + 文本估算）≤20MB
        long total = (imageBytes == null ? 0L : imageBytes.length)
                + (compareImageBytes == null ? 0L : compareImageBytes.length)
                + StrUtil.length(request.getOrderNo());
        if (total > MAX_PAYLOAD_BYTES) {
            logger.warn("识别 payload 超限 orderNo={}, total={}", request.getOrderNo(), total);
            throw new BizException(CodeEnum.BAD_REQUEST.getCode(), "请求体大小不能超过20MB");
        }
    }
}
