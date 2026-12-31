package cn.mallcoo.ai.agent.config;

import cn.mallcoo.ai.agent.replay.ReplayWebClientFilter;
import org.springframework.boot.autoconfigure.AutoConfiguration;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Primary;
import org.springframework.web.reactive.function.client.WebClient;

/** 回放测试：为 WebClient 注入 Mock HTTP 过滤器 */
@AutoConfiguration
public class ReplayAutoConfiguration {

    @Bean
    @Primary
    public WebClient.Builder replayAwareWebClientBuilder(ReplayWebClientFilter filter) {
        return WebClient.builder().filter(filter);
    }
}
