import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.mp.user.auth.AuthHelper;
import org.junit.Test;

import java.util.Optional;

/**
 * @author yuanchengman
 * @date 2020-12-31
 */
//@RunWith(SpringJUnit4ClassRunner.class)
//@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class CookieTest {
    @Test
    public void getToken() {
        String session = "6452E372DF1A58362F56D01E5569ED7AF41847FDF11AF1BC6DB95413E592A273D77BB66082BE807994E8D1FA7DF9542F7DA38F61370651CF";
        JsonNode jsonNode = AuthHelper.parseSession(session);
        String token = Optional.ofNullable(jsonNode).map(p -> p.get("Token")).filter(p -> p != null).map(p -> p.asText()).orElse(null);
        System.out.printf(token);
    }
}
