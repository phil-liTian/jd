import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitScan;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.autoconfigure.data.mongo.MongoDataAutoConfiguration;
import org.springframework.boot.autoconfigure.jdbc.DataSourceAutoConfiguration;
import org.springframework.boot.web.servlet.ServletComponentScan;
import org.springframework.context.annotation.ComponentScan;


/**
 * @author fanweihua3
 */
@ComponentScan(basePackages = {"com.jd.mallcoo.*"})
@SpringBootApplication(exclude = {DataSourceAutoConfiguration.class, MongoDataAutoConfiguration.class})
@ServletComponentScan
@RetrofitScan("com.jd.mallcoo.*")
public class ServiceInitializer {

    public static void main(String[] args) {

        SpringApplication.run(ServiceInitializer.class, args);
    }

}
