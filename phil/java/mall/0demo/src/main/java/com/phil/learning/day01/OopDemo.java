package com.phil.learning.day01;

/**
 * 用支付场景观察面向对象：把不同支付方式建模为对象，由对象提供支付行为。
 *
 * 三个主要特征在本例中的位置：
 * 1. 封装：AbstractPayment 隐藏 owner 字段，通过 receipt 方法统一生成回执和校验金额。
 * 2. 继承：CardPayment、WalletPayment extends AbstractPayment，复用父类的公共逻辑。
 * 3. 多态：Payment 引用可以指向不同支付对象，同样调用 pay，运行时进入不同实现。
 *
 * 相关概念：Payment 接口抽象出支付契约，AbstractPayment 抽象类承载公共实现；
 * 子类重写 pay(int)，CardPayment 另外重载 pay(int, String)。
 */
public class OopDemo {
    public static void main(String[] args) {
        System.out.println("\n=== 05 面向对象 ===");
        // 【对象】new 创建两个具体对象，各自保存自己的 owner，并提供自己的支付行为。
        // 【面向接口编程】数组元素的声明类型是 Payment，实际对象是不同的实现类。
        // 具体对象可以当作 Payment 使用，这是向上转型，不需要显式强制转换。
        Payment[] payments = {new CardPayment("张三"), new WalletPayment("李四")};
        for (Payment payment : payments) {
            // 【多态】编译时根据 Payment 检查是否有 pay(int)，运行时按实际对象选择实现。
            // 第一轮调用 CardPayment.pay，第二轮调用 WalletPayment.pay。
            // 调用方只依赖支付契约；新增实现类放入数组后，这段循环仍可复用。
            // 断点：F7 进入 pay，观察同一行代码进入不同子类的方法。
            System.out.println(payment.pay(100));
        }
        // 这里使用具体类型 CardPayment，因此还可以调用它特有的带备注重载方法。
        CardPayment card = new CardPayment("王五");
        System.out.println(card.pay(200));
        // 【重载】方法都叫 pay，但参数列表不同；编译时根据参数选择对应方法。
        // 重载与上面的运行时多态是两个概念。
        System.out.println(card.pay(200, "新用户订单"));
        // 若声明为 Payment p = card，则 p.pay(200, "备注") 不能编译：接口没有这个方法。
        // new AbstractPayment("张三"); // 抽象类不能直接实例化。
    }

    // 【抽象：接口】只约定“可以支付”，不要求调用者了解银行卡、钱包的具体处理方式。
    // 接口中的这个方法隐式为 public abstract；所有具体实现都要提供它。
    public interface Payment {
        String pay(int amountInCents);       // 接口定义行为契约；以分为单位避免浮点金额
    }

    // 【抽象类】implements 表示遵守 Payment 接口契约；abstract 表示本类不能直接 new。
    // 它既能保存对象状态、提供公共实现，也能把支付方式留给子类实现。
    // 此处 static 仅表示这是静态嵌套类，创建对象时无需先创建一个 OopDemo 对象。
    public abstract static class AbstractPayment implements Payment {
        // 【封装】private 隐藏对象状态，owner 不作为对外公开的字段，也不会被子类继承。
        // final 表示构造完成后 owner 不能重新赋值，每个对象都有自己的 owner。
        private final String owner;

        // 抽象类也有构造方法，用于初始化子类对象中的父类状态。
        // protected 允许子类通过 super(owner) 调用，也允许同包访问。
        protected AbstractPayment(String owner) {
            this.owner = owner; // this.owner 是当前对象的字段，owner 是传入的参数。
        }

        // 【封装行为 + 代码复用】对外提供 pay，内部通过 receipt 统一校验和生成回执。
        // protected 让子类复用该方法，无需直接读取父类的 private owner 字段。
        protected String receipt(String channel, int amountInCents) {
            if (amountInCents <= 0) {
                throw new IllegalArgumentException("支付金额必须大于 0");
            }
            return owner + "通过" + channel + "支付了 " + amountInCents + " 分";
        }

        // 【抽象方法】承接接口的 pay 契约，但不提供方法体；具体子类必须完成实现。
        // @Override 让编译器检查该方法确实对应接口中已有的方法。
        @Override
        public abstract String pay(int amountInCents);
    }

    // 【继承】银行卡支付“是一种”抽象支付，继承公共行为，也间接实现 Payment 接口。
    public static class CardPayment extends AbstractPayment {
        public CardPayment(String owner) {
            // 初始化父类中的 owner；构造方法本身不会被子类继承。
            super(owner);
        }

        // 【重写】方法名和参数与父类相同，提供银行卡支付的具体行为。
        // 当 Payment 引用实际指向 CardPayment 时，多态调用就会进入这个实现。
        @Override
        public String pay(int amountInCents) {
            // 复用继承来的 receipt 方法：校验和回执格式不用在各个子类重复编写。
            return receipt("银行卡", amountInCents);
        }

        // 【重载】同一个类中另一个 pay 方法，多了 String 参数；它不是重写 pay(int)。
        // 仅返回值类型不同不足以构成重载；这里的区别在参数列表。
        public String pay(int amountInCents, String note) {
            // 先调用本类的单参数 pay(int)，复用支付逻辑，再补上备注。
            return pay(amountInCents) + "，备注：" + note;
        }
    }

    // 【继承】钱包支付与银行卡支付是同一父类的不同子类，共享公共逻辑。
    public static class WalletPayment extends AbstractPayment {
        public WalletPayment(String owner) {
            super(owner);
        }

        // 【重写 + 多态】同样实现 pay(int)，但支付渠道不同。
        // 外部通过 Payment.pay 调用时，无需在循环中用 if 判断是不是钱包。
        @Override
        public String pay(int amountInCents) {
            return receipt("钱包", amountInCents);
        }
    }
}
