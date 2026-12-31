import java.io.BufferedReader;
import java.io.FileReader;
import java.io.IOException;

/**
 * H_Exceptions.java - 异常处理
 *
 * 涵盖：
 *   1. try-catch-finally 基本用法
 *   2. try-with-resources 自动关闭资源
 *   3. throw / throws
 *   4. 自定义受检异常 & 非受检异常
 *   5. 异常链
 *   6. 受检 vs 非受检异常对比
 */
public class H_Exceptions {

    // ─────────────────────────────────────────
    // 1. try-catch-finally
    // ─────────────────────────────────────────
    static void tryCatchFinally() {
        System.out.println("=== 1. try-catch-finally ===");
        try {
            int[] arr = new int[3];
            arr[5] = 10;                          // 抛出 ArrayIndexOutOfBoundsException
            System.out.println("不会执行到这里");
        } catch (ArrayIndexOutOfBoundsException e) {
            System.out.println("捕获异常: " + e.getMessage());
        } catch (Exception e) {
            // 父类放后面，否则编译错误
            System.out.println("通用异常: " + e.getMessage());
        } finally {
            // 无论是否异常，finally 必执行 —— 常用于关闭资源
            System.out.println("finally 块执行");
        }
    }

    // finally 中的 return 会覆盖 try 中的 return
    static int finallyReturnDemo() {
        try {
            return 1;
        } finally {
            return 2;  // 实际返回 2
        }
    }

    // ─────────────────────────────────────────
    // 2. try-with-resources（推荐替代 finally 关闭资源）
    // ─────────────────────────────────────────
    static void tryWithResources() {
        System.out.println("\n=== 2. try-with-resources ===");
        // 实现 AutoCloseable 的资源会在 try 块结束后自动关闭
        try (BufferedReader br = new BufferedReader(new FileReader("nonexistent.txt"))) {
            System.out.println(br.readLine());
        } catch (IOException e) {
            System.out.println("文件未找到（资源已自动关闭）: " + e.getMessage());
        }
    }

    // ─────────────────────────────────────────
    // 3. throw / throws
    //    throw  - 手动抛出一个异常对象
    //    throws - 声明方法可能抛出的异常，由调用方处理
    // ─────────────────────────────────────────
    static void throwAndThrows() throws IOException {
        System.out.println("\n=== 3. throw / throws ===");
        String path = null;
        if (path == null) {
            throw new IllegalArgumentException("路径不能为 null");
        }
        // 声明了 throws IOException，调用方必须处理
        throw new IOException("模拟：文件不存在");
    }

    // ─────────────────────────────────────────
    // 4. 自定义异常
    // ─────────────────────────────────────────
    static void customExceptions() {
        System.out.println("\n=== 4. 自定义异常 ===");
        BankAccount account = new BankAccount(100.0);

        // 受检异常：必须 try-catch
        try {
            account.withdraw(200.0);
        } catch (InsufficientFundsException e) {
            System.out.println(e.getMessage());
            System.out.printf("缺少金额: %.1f%n", e.getShortfall());
        }

        // 非受检异常：可以不处理，运行时崩溃
        try {
            account.setAge(-1);
        } catch (InvalidAgeException e) {
            System.out.println(e.getMessage());
        }
    }

    // ─────────────────────────────────────────
    // 5. 异常链（保留原始异常）
    // ─────────────────────────────────────────
    static void exceptionChaining() {
        System.out.println("\n=== 5. 异常链 ===");
        try {
            simulateDbOperation();
        } catch (RuntimeException e) {
            System.out.println("业务异常: " + e.getMessage());
            System.out.println("原始原因: " + e.getCause().getClass().getSimpleName());
        }
    }

    static void simulateDbOperation() {
        try {
            throw new java.sql.SQLException("连接超时");
        } catch (java.sql.SQLException e) {
            // 包装成业务异常，同时保留原始异常供排查
            throw new RuntimeException("数据库操作失败", e);
        }
    }

    // ─────────────────────────────────────────
    // 6. 受检 vs 非受检对比说明
    // ─────────────────────────────────────────
    static void checkedVsUnchecked() {
        System.out.println("\n=== 6. 受检 vs 非受检 ===");
        System.out.println("""
            受检异常 (Checked)   继承 Exception         编译器强制处理  适合：IO、网络、数据库
            非受检异常 (Unchecked) 继承 RuntimeException  无需强制处理   适合：编程错误、参数非法

            选择原则：
              - 调用者能合理恢复  → 受检异常
              - 属于编程错误      → 非受检异常
            """);
    }

    public static void main(String[] args) {
        tryCatchFinally();
        System.out.println("finallyReturnDemo() = " + finallyReturnDemo());  // 2

        tryWithResources();

        try {
            throwAndThrows();
        } catch (IllegalArgumentException e) {
            System.out.println("捕获: " + e.getMessage());
        } catch (IOException e) {
            System.out.println("捕获: " + e.getMessage());
        }

        customExceptions();
        exceptionChaining();
        checkedVsUnchecked();
    }
}

// ─────────────────────────────────────────
// 自定义受检异常：继承 Exception
// 适用场景：调用者可以合理处理（如提示用户充值）
// ─────────────────────────────────────────
class InsufficientFundsException extends Exception {
    private final double shortfall;

    public InsufficientFundsException(double shortfall) {
        super("余额不足，缺少: " + shortfall);
        this.shortfall = shortfall;
    }

    public double getShortfall() {
        return shortfall;
    }
}

// ─────────────────────────────────────────
// 自定义非受检异常：继承 RuntimeException
// 适用场景：编程错误，调用者传入了非法参数
// ─────────────────────────────────────────
class InvalidAgeException extends RuntimeException {
    public InvalidAgeException(int age) {
        super("年龄无效: " + age);
    }
}

// ─────────────────────────────────────────
// 演示自定义异常的业务类
// ─────────────────────────────────────────
class BankAccount {
    private double balance;

    public BankAccount(double balance) {
        this.balance = balance;
    }

    // 受检异常：声明 throws，调用者必须处理
    public void withdraw(double amount) throws InsufficientFundsException {
        if (amount > balance) {
            throw new InsufficientFundsException(amount - balance);
        }
        balance -= amount;
    }

    // 非受检异常：不需要声明 throws
    public void setAge(int age) {
        if (age < 0 || age > 150) {
            throw new InvalidAgeException(age);
        }
    }
}
