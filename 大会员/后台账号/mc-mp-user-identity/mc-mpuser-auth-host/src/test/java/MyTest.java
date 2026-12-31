import com.jd.mallcoo.mp.user.auth.web.ServiceInitializer;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.service.UserService;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

/**
 * @author yuanchengman
 * @date 2021-05-21
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class MyTest {
    @Autowired
    private UserService userService;

    @Test
    public void test1() {
        CMSUser user = userService.getUser(19876545L);
        System.out.println(1);
    }
}
