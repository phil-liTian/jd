package com.jd.mallcoo.task.service;

import com.jd.mallcoo.task.repository.EvaluationOrderNoSequenceRepository;
import org.springframework.stereotype.Component;

import java.math.BigInteger;
import java.time.Year;
import java.time.ZoneId;
import java.util.Locale;

/** 生成评估系统调用模型引擎时使用的订单号。 */
@Component
public class EvaluationOrderNoGenerator {
    private static final String PREFIX = "ev";
    private static final ZoneId BUSINESS_ZONE_ID = ZoneId.of("Asia/Shanghai");
    private static final long SEQUENCE_LIMIT = 1_000_000_000_000_000L;
    private static final BigInteger MODULUS = BigInteger.valueOf(SEQUENCE_LIMIT);
    /** 与 10^15 互质，使打散结果在序列范围内保持一一对应。 */
    private static final BigInteger MULTIPLIER = BigInteger.valueOf(636_413_622_384_679L);
    private static final BigInteger OFFSET = BigInteger.valueOf(144_269_504_088_896L);

    private final EvaluationOrderNoSequenceRepository sequenceRepository;

    public EvaluationOrderNoGenerator(EvaluationOrderNoSequenceRepository sequenceRepository) {
        this.sequenceRepository = sequenceRepository;
    }

    public String nextOrderNo() {
        return format(Year.now(BUSINESS_ZONE_ID).getValue(), sequenceRepository.nextSequence());
    }

    static String format(int year, long sequence) {
        if (sequence <= 0L || sequence >= SEQUENCE_LIMIT) {
            throw new IllegalStateException("评估订单号序列超出15位数字范围");
        }
        var randomizedNumber = BigInteger.valueOf(sequence)
                .multiply(MULTIPLIER)
                .add(OFFSET)
                .mod(MODULUS)
                .longValueExact();
        return PREFIX + year + String.format(Locale.ROOT, "%015d", randomizedNumber);
    }
}
