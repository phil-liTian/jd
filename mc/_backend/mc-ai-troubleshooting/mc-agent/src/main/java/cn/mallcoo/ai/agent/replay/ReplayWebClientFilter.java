package cn.mallcoo.ai.agent.replay;

import cn.mallcoo.ai.storage.replay.ToolAuditSnapshot;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Component;
import org.springframework.web.reactive.function.client.ClientRequest;
import org.springframework.web.reactive.function.client.ClientResponse;
import org.springframework.web.reactive.function.client.ExchangeFilterFunction;
import org.springframework.web.reactive.function.client.ExchangeFunction;
import reactor.core.publisher.Mono;

/**
 * 回放模式下拦截 WebClient 出站请求，按 auditIndex 顺序返回 toolAudits 中的 responseSnapshot。
 * auditIndex 递增加锁，兼容 ParallelQueryDispatcher 并行 dispatch。
 */
@Component
public class ReplayWebClientFilter implements ExchangeFilterFunction {

    @Override
    public Mono<ClientResponse> filter(ClientRequest request, ExchangeFunction next) {
        ReplayContext ctx = ReplayContextHolder.get();
        if (ctx == null || ctx.getToolAudits() == null) {
            return next.exchange(request);
        }
        ToolAuditSnapshot snap;
        synchronized (ctx) {
            int idx = ctx.getAuditIndex();
            if (idx >= ctx.getToolAudits().size()) {
                return Mono.error(new IllegalStateException("回放 Mock 快照已用完"));
            }
            snap = ctx.getToolAudits().get(idx);
            ctx.setAuditIndex(idx + 1);
        }
        String body = snap.getResponseSnapshot() != null ? snap.getResponseSnapshot() : "{}";
        ClientResponse response = ClientResponse.create(HttpStatus.OK)
                .header("Content-Type", "application/json")
                .body(body)
                .build();
        return Mono.just(response);
    }
}
