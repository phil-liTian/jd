package com.jd.mallcoo.service.utils;

import com.jd.mallcoo.common.enums.model.RecognitionStatusEnum;

import java.util.Collection;
import java.util.Iterator;

/**
 * 整笔状态聚合器（纯函数，不依赖领域类型）。
 *
 * <p>规则（术语表：状态聚合）：全 SUCCESS→SUCCESS，全 FAILED→FAILED，混合→PARTIAL。
 * 代表性错误码取首个失败字段的 errorCode（SUCCESS 时为 null）。</p>
 *
 * <p>调用方各自提取 status 和 errorCode 列表传入——聚合器是接口测试面，不耦合 FieldResult / MRecognitionMetadataField。</p>
 *
 * @author mallcoo
 */
public final class StatusAggregatorUtil {

    private StatusAggregatorUtil() {
    }

    /**
     * 聚合字段状态与错误码，返回 (status, errorCode)。
     *
     * @param statuses    各字段的 status（RecognitionStatusEnum.code：1=SUCCESS/3=FAILED）
     * @param errorCodes  各字段的 errorCode（与 statuses 等长、同序，成功字段可为 null）
     * @return 聚合结果
     */
    public static Result aggregate(Collection<Integer> statuses, Collection<String> errorCodes) {
        Integer successCode = RecognitionStatusEnum.SUCCESS.getCode();
        Integer failedCode = RecognitionStatusEnum.FAILED.getCode();

        if (statuses == null || statuses.isEmpty()) {
            return new Result(successCode, null);
        }

        boolean allSuccess = true;
        boolean allFailed = true;
        String firstErrorCode = null;

        Iterator<String> errIt = errorCodes == null ? null : errorCodes.iterator();
        for (Integer status : statuses) {
            if (!successCode.equals(status)) {
                allSuccess = false;
            }
            if (!failedCode.equals(status)) {
                allFailed = false;
            }
            if (firstErrorCode == null && failedCode.equals(status) && errIt != null && errIt.hasNext()) {
                firstErrorCode = errIt.next();
            } else if (errIt != null && errIt.hasNext()) {
                errIt.next();
            }
        }

        if (allFailed) {
            return new Result(failedCode, firstErrorCode);
        }
        if (allSuccess) {
            return new Result(successCode, null);
        }
        return new Result(RecognitionStatusEnum.PARTIAL.getCode(), firstErrorCode);
    }

    /**
     * 聚合结果：整笔状态 + 代表性错误码。
     */
    public static final class Result {
        private final int status;
        private final String errorCode;

        public Result(int status, String errorCode) {
            this.status = status;
            this.errorCode = errorCode;
        }

        public int getStatus() {
            return status;
        }

        public String getErrorCode() {
            return errorCode;
        }
    }
}
