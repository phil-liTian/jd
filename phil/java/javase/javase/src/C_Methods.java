/**
 * 示例3：方法——形参/实参、返回值、重载、可变参数
 */
public class C_Methods {

    // ─────────────────────────────────────────
    // 1. 基本方法：形参、实参、返回值
    // ─────────────────────────────────────────

    // 形参：方法定义时的参数（a, b 是形参）
    // 返回值：用 return 返回结果，类型必须匹配方法声明
    static int add(int a, int b) {
        return a + b;
    }

    // void 方法：无返回值
    static void greet(String name) {
        System.out.println("你好，" + name + "！");
    }

    // ─────────────────────────────────────────
    // 2. 方法重载（Overloading）
    //    同一个类中方法名相同，但参数列表不同（类型/数量/顺序）
    //    与返回值无关！
    // ─────────────────────────────────────────
    static double area(double radius) {
        return Math.PI * radius * radius;              // 圆面积
    }

    static double area(double width, double height) {
        return width * height;                         // 矩形面积
    }

    static double area(double a, double b, double c) {
        // 海伦公式：三角形面积
        double s = (a + b + c) / 2;
        return Math.sqrt(s * (s-a) * (s-b) * (s-c));
    }// ─────────────────────────────────────────
    // 3. 可变参数（Varargs）
    //    本质是数组，必须是方法的最后一个参数
    // ─────────────────────────────────────────
    static int sum(int... numbers) {          // int... 等价于 int[]
        int total = 0;
        for (int n : numbers) {
            total += n;
        }
        return total;
    }

    // 可变参数与普通参数混用（可变参数必须在末尾）
    static String join(String separator, String... parts) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < parts.length; i++) {
            sb.append(parts[i]);
            if (i < parts.length - 1) sb.append(separator);
        }
        return sb.toString();
    }

    // ─────────────────────────────────────────
    // 4. 值传递 vs 引用传递
    // ─────────────────────────────────────────

    // 基本类型：传值，方法内修改不影响外部
    static void tryModifyPrimitive(int x) {
        x = 999;
        System.out.println("  方法内 x=" + x);
    }

    // 引用类型：传引用（地址），方法内可修改对象内容
    static void tryModifyArray(int[] arr) {
        arr[0] = 999;
        System.out.println("  方法内 arr[0]=" + arr[0]);
    }

    // ─────────────────────────────────────────
    // 5. 递归
    // ─────────────────────────────────────────
    static long factorial(int n) {
        if (n <= 1) return 1;       // 终止条件
        return n * factorial(n - 1); // 递归调用
    }

    // ─────────────────────────────────────────
    // main 方法
    // ─────────────────────────────────────────
    public static void main(String[] args) {

        // 实参：调用方法时传入的具体值（5, 3 是实参）
        int result = add(5, 3);
        System.out.println("add(5, 3) = " + result);

        greet("张三"); // "张三" 是实参

        // 方法重载：同名方法，根据参数自动选择
        System.out.println("\n--- 方法重载（area）---");
        System.out.printf("圆 r=5    面积=%.2f%n",  area(5.0));
        System.out.printf("矩形 4×6  面积=%.2f%n",  area(4.0, 6.0));
        System.out.printf("三角形 3,4,5 面积=%.2f%n", area(3.0, 4.0, 5.0));

        // 可变参数
        System.out.println("\n--- 可变参数 ---");
        System.out.println("sum()         = " + sum());           // 0个参数
        System.out.println("sum(1,2,3)    = " + sum(1, 2, 3));
        System.out.println("sum(1..5)     = " + sum(1, 2, 3, 4, 5));

        // 也可以传入数组
        int[] arr = {10, 20, 30};
        System.out.println("sum(数组)      = " + sum(arr));

        System.out.println("join('-', a,b,c) = " + join("-", "a", "b", "c"));
        System.out.println("join(',', 只有一个) = " + join(",", "only"));

        // 值传递 vs 引用传递
        System.out.println("\n--- 值传递 vs 引用传递 ---");
        int num = 10;
        System.out.println("调用前 num=" + num);
        tryModifyPrimitive(num);
        System.out.println("调用后 num=" + num + "（未变，基本类型值传递）");

        int[] intArr = {1, 2, 3};
        System.out.println("调用前 intArr[0]=" + intArr[0]);
        tryModifyArray(intArr);
        System.out.println("调用后 intArr[0]=" + intArr[0] + "（已变，引用类型传地址）");

        // 递归
        System.out.println("\n--- 递归 ---");
        for (int i = 0; i <= 6; i++) {
            System.out.printf("%d! = %d%n", i, factorial(i));
        }
    }
}
