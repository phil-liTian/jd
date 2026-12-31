/**
 * 示例2：变量、常量、运算符、分支（if/switch）、循环（for/while）
 */
public class B_ControlFlow {
    public static void main(String[] args) {

        // ─────────────────────────────────────────
        // 1. 变量与常量
        // ─────────────────────────────────────────
        int count = 0;                    // 变量：可修改
        final double PI = 3.14159265;     // 常量：final 修饰，不可再赋值
        final String APP_NAME = "JavaSE";

        count = 10;
        // PI = 3.0; // ❌ 编译错误：无法为 final 变量赋值

        System.out.println("count=" + count + ", PI=" + PI + ", APP=" + APP_NAME);

        // ─────────────────────────────────────────
        // 2. 运算符
        // ─────────────────────────────────────────
        System.out.println("\n--- 算术运算符 ---");
        int a = 10, b = 3;
        System.out.println("a+b=" + (a+b) + "  a-b=" + (a-b));
        System.out.println("a*b=" + (a*b) + "  a/b=" + (a/b) + "(整除)  a%b=" + (a%b));
        System.out.println("++a=" + (++a) + "(前置，先加后用)  a++=" + (a++) + "(后置，先用后加)  a=" + a);

        System.out.println("\n--- 比较与逻辑运算符 ---");
        boolean t = true, f = false;
        System.out.println("t && f = " + (t && f) + "  t || f = " + (t || f) + "  !t = " + (!t));
        System.out.println("10 > 3 : " + (10 > 3) + "  10 == 10 : " + (10 == 10) + "  10 != 5 : " + (10 != 5));

        System.out.println("\n--- 位运算符 ---");
        System.out.println("5 & 3 = " + (5 & 3));   // 101 & 011 = 001 = 1
        System.out.println("5 | 3 = " + (5 | 3));   // 101 | 011 = 111 = 7
        System.out.println("5 ^ 3 = " + (5 ^ 3));   // 101 ^ 011 = 110 = 6
        System.out.println("~5   = " + (~5));         // 按位取反 = -6
        System.out.println("8 >> 1 = " + (8 >> 1));  // 右移1位 = 4（除以2）
        System.out.println("1 << 3 = " + (1 << 3));  // 左移3位 = 8（乘以8）

        System.out.println("\n--- 三元运算符 ---");
        int score = 75;
        String grade = (score >= 60) ? "及格" : "不及格";
        System.out.println("score=" + score + " → " + grade);

        // ─────────────────────────────────────────
        // 3. if / else if / else
        // ─────────────────────────────────────────
        System.out.println("\n--- if 分支 ---");
        int temperature = 22;
        if (temperature < 0) {
            System.out.println("结冰");
        } else if (temperature < 15) {
            System.out.println("偏冷");
        } else if (temperature < 30) {
            System.out.println("舒适");
        } else {
            System.out.println("炎热");
        }

        // ─────────────────────────────────────────
        // 4. switch
        // ─────────────────────────────────────────
        System.out.println("\n--- switch 分支 ---");
        int day = 3;

        // 传统 switch（注意 break，否则穿透到下一个 case）
        switch (day) {
            case 1: System.out.println("周一"); break;
            case 2: System.out.println("周二"); break;
            case 3: System.out.println("周三"); break;
            case 6:
            case 7: System.out.println("周末"); break; // 两个 case 共用一个分支
            default: System.out.println("未知");
        }

        // Switch 也可以用于 String
        String lang = "Java";
        switch (lang) {
            case "Java":   System.out.println("后端王者"); break;
            case "Python": System.out.println("AI利器");  break;
            default:       System.out.println("其他语言");
        }

        // ─────────────────────────────────────────
        // 5. for 循环
        // ─────────────────────────────────────────
        System.out.println("\n--- for 循环 ---");
        int sum = 0;
        for (int i = 1; i <= 100; i++) {
            sum += i;
        }
        System.out.println("1+2+...+100 = " + sum);

        // 增强 for（for-each）遍历数组
        int[] nums = {10, 20, 30, 40, 50};
        int total = 0;
        for (int n : nums) {
            total += n;
        }
        System.out.println("数组之和 = " + total);

        // 嵌套 for：打印乘法表（部分）
        System.out.println("--- 乘法表 ---");
        for (int i = 1; i <= 3; i++) {
            for (int j = 1; j <= 3; j++) {
                System.out.printf("%d×%d=%-3d", i, j, i * j);
            }
            System.out.println();
        }

        // ─────────────────────────────────────────
        // 6. while 与 do-while
        // ─────────────────────────────────────────
        System.out.println("\n--- while 循环 ---");
        int n = 1, product = 1;
        while (n <= 5) {
            product *= n;
            n++;
        }
        System.out.println("5! = " + product);

        System.out.println("\n--- do-while（至少执行一次）---");
        int x = 10;
        do {
            System.out.println("do-while: x=" + x);
            x--;
        } while (x > 8); // x=10,9 各执行一次，x=8 时退出

        // ─────────────────────────────────────────
        // 7. break 与 continue
        // ─────────────────────────────────────────
        System.out.println("\n--- break / continue ---");
        for (int i = 0; i < 10; i++) {
            if (i == 3) continue; // 跳过3
            if (i == 7) break;    // 遇到7退出
            System.out.print(i + " ");
        }
        System.out.println("(跳过3，到7结束)");

        // 带标签的 break：跳出外层循环
        outer:
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                if (i == 1 && j == 1) break outer; // 直接跳出双层循环
                System.out.print("(" + i + "," + j + ") ");
            }
        }
        System.out.println("\n(i=1,j=1 时 break outer)");
    }
}
