package cn.mallcoo.ai.gateway;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.scheduling.annotation.EnableScheduling;

/**
 * 扫描包扩展到 com.jd.mallcoo.mp.user.auth，使 mc-mpuser-auth-filter 内的 @Component 拦截器被装配；
 * @ServletComponentScan 注册 jar 内 @WebFilter LoginFilter（BodyReader 包装）；
 * @RetrofitScan 注册 AuthApi 远程客户端。
 */
@SpringBootApplication(scanBasePackages = {"cn.mallcoo.ai", "com.jd.mallcoo.mp.user.auth"})
@ServletComponentScan
@RetrofitScan({"com.jd.mallcoo.*"})
@EnableScheduling
public class GatewayApplication {

    public static void main(String[] args) {
        SpringApplication.run(GatewayApplication.class, args);
    }
}
