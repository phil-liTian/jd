package com.jd.mallcoo.cardvoucher.mp.service.log.oplog;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.transaction.support.TransactionSynchronization;
import org.springframework.transaction.support.TransactionSynchronizationManager;

import java.util.List;

@Aspect
@Component
@Order(Ordered.LOWEST_PRECEDENCE - 100)
public class OpLogAspect {

    private final OpLogWriter writer;

    public OpLogAspect(OpLogWriter writer) {
        this.writer = writer;
    }

    @Around("@annotation(opLog)")
    public Object around(ProceedingJoinPoint joinPoint, OpLog opLog) throws Throwable {
        try {
            Object returnValue = joinPoint.proceed();
            if (!isSuccess(returnValue)) {
                return returnValue;
            }

            OpLogContext.Holder holder = OpLogContext.take();
            if (holder == null || !holder.hasContent()) {
                return returnValue;
            }

            List<OpLogContext.WriteItem> items = holder.toWriteItems(opLog.table(), opLog.type());
            long operatingId = 0L;
            String operatingName = "";
            try {
                CMSUserDTO user = AuthContextUtil.getCurrentUser();
                if (user != null) {
                    operatingId = user.getId();
                    operatingName = user.getName() == null ? "" : user.getName();
                }
            } catch (Exception ignored) {
                // 无登录上下文时忽略
            }

            long finalOperatingId = operatingId;
            String finalOperatingName = operatingName;
            Runnable write = () -> {
                for (OpLogContext.WriteItem item : items) {
                    writer.write(item.table, item.type, item.contentBefore, item.contentAfter,
                            finalOperatingId, finalOperatingName);
                }
            };
            if (TransactionSynchronizationManager.isSynchronizationActive()) {
                TransactionSynchronizationManager.registerSynchronization(new TransactionSynchronization() {
                    @Override
                    public void afterCommit() {
                        write.run();
                    }
                });
            } else {
                write.run();
            }
            return returnValue;
        } finally {
            OpLogContext.clear();
        }
    }

    private static boolean isSuccess(Object returnValue) {
        if (returnValue == null) {
            return true;
        }
        if (returnValue instanceof Result<?> result) {
            return result.getCode() == Code.Success.getCode();
        }
        if (returnValue instanceof MPResponse<?> mpResponse) {
            return mpResponse.getCode() == Code.Success.getCode();
        }
        if (returnValue instanceof BizResult<?> bizResult) {
            return BizResultUtil.isSuccess(bizResult);
        }
        return true;
    }
}
