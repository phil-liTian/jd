import org.junit.Test;

import java.util.ArrayList;
import java.util.Collection;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * @author yuanchengman
 * @date 2020-12-29
 */
public class ThreadPoolTest {

    @Test
    public void test1() throws InterruptedException {
        ExecutorService executorService = Executors.newFixedThreadPool(10);

        List<Callable<String>> tasks = new ArrayList<>();
        for (int i = 0; i < 10; i++) {
            tasks.add(new Callable() {
                @Override
                public String call() throws Exception {
                    System.out.printf("1");
                    return "1";
                }
            });
        }

        executorService.invokeAll(tasks);
        System.out.printf("a");
    }
}
