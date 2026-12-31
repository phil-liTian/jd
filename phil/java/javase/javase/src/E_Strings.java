/**
 * 示例5：String、StringBuilder、StringBuffer 与常用方法
 */
public class E_Strings {
    public static void main(String[] args) {

        // ─────────────────────────────────────────
        // 1. String vs StringBuilder vs StringBuffer
        // ─────────────────────────────────────────
        // String：不可变（每次操作产生新对象），适合少量拼接
        String s1 = "Hello";
        String s2 = s1 + " World"; // 创建了新对象
        System.out.println("String 拼接: " + s2);

        // StringBuilder：可变、非线程安全，适合单线程大量拼接（推荐）
        StringBuilder sb = new StringBuilder("Hello");
        sb.append(" World").append("!");
        System.out.println("StringBuilder: " + sb);
        System.out.println("长度: " + sb.length());
        sb.insert(5, ",");           // 在索引5处插入
        sb.delete(5, 6);             // 删除索引[5,6)
        sb.reverse();
        System.out.println("reverse: " + sb);
        sb.reverse();                // 恢复

        // StringBuffer：可变、线程安全（方法加 synchronized），多线程用
        StringBuffer sbf = new StringBuffer("线程安全");
        sbf.append("-StringBuffer");
        System.out.println("StringBuffer: " + sbf);

        // ─────────────────────────────────────────
        // 2. String 常用方法
        // ─────────────────────────────────────────
        String str = "  Hello, Java World!  ";

        // trim / strip：去首尾空白（strip 支持 Unicode 空白，Java11+）
        String trimmed = str.trim();
        System.out.println("\ntrim: [" + trimmed + "]");

        // length / charAt / indexOf / lastIndexOf
        System.out.println("length: " + trimmed.length());
        System.out.println("charAt(7): " + trimmed.charAt(7));
        System.out.println("indexOf('o'): " + trimmed.indexOf('o'));
        System.out.println("lastIndexOf('o'): " + trimmed.lastIndexOf('o'));

        // contains / startsWith / endsWith
        System.out.println("contains 'Java': " + trimmed.contains("Java"));
        System.out.println("startsWith 'Hello': " + trimmed.startsWith("Hello"));
        System.out.println("endsWith '!': " + trimmed.endsWith("!"));

        // equals / equalsIgnoreCase（== 比较地址，equals 比较内容）
        String a = new String("java");
        String b = new String("JAVA");
        System.out.println("\n== 比较: " + (a == b));               // false
        System.out.println("equals: " + a.equals(b));              // false
        System.out.println("equalsIgnoreCase: " + a.equalsIgnoreCase(b)); // true

        // substring(begin) / substring(begin, end)
        System.out.println("\nsubstring(7): " + trimmed.substring(7));
        System.out.println("substring(7,11): " + trimmed.substring(7, 11));

        // split
        String csv = "apple,banana,,cherry";
        String[] parts = csv.split(",");          // 连续分隔符不合并
        System.out.println("\nsplit 结果共 " + parts.length + " 项:");
        for (String p : parts) System.out.println("  [" + p + "]");

        String[] parts2 = csv.split(",", -1);     // -1：保留尾部空串
        System.out.println("split(,-1) 共 " + parts2.length + " 项");

        // replace / replaceAll
        System.out.println("\nreplace: " + trimmed.replace("Java", "Python"));
        System.out.println("replaceAll(regex): " + trimmed.replaceAll("[aeiou]", "*"));

        // toUpperCase / toLowerCase
        System.out.println("toUpperCase: " + trimmed.toUpperCase());

        // toCharArray / String.valueOf
        char[] chars = "abc".toCharArray();
        System.out.println("toCharArray[0]: " + chars[0]);
        System.out.println("valueOf(42): " + String.valueOf(42));

        // ─────────────────────────────────────────
        // 3. 字符串常量池（intern）
        // ─────────────────────────────────────────
        String p1 = "hello";          // 字面量，放入常量池
        String p2 = "hello";          // 直接复用池中对象
        String p3 = new String("hello"); // 堆中新对象
        System.out.println("\np1 == p2: " + (p1 == p2));         // true
        System.out.println("p1 == p3: " + (p1 == p3));         // false
        System.out.println("p1 == p3.intern(): " + (p1 == p3.intern())); // true
    }
}
