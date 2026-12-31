import org.junit.Test;

import java.math.BigDecimal;


public class Test1 {

    @Test
    public void runTest() {

    }

    @Test
    public void run() {

        //region 注释

        BigDecimal b1 = new BigDecimal("100.2");
        BigDecimal b2 = new BigDecimal("100.3");
        if (b1.compareTo(b2) == -1) {
            System.out.println("b1<b2");
        } else {
            System.out.println("0");
        }
    }
}
