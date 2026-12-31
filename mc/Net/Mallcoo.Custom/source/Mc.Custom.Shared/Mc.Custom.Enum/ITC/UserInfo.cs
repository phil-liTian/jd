using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.ITC
{
    /// <summary>
    /// 性别
    /// </summary>
    public enum GenderType
    {
        /// <summary>
        ///  不明的|0
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 男性|1
        /// </summary>
        [Description("男")]
        Male = 1,
        /// <summary>
        ///  女性|2
        /// </summary>
        [Description("女")]
        Female = 2
    }
    ///<summary>
    ///婚姻状况
    /// </summary> 
    public enum Marital
    {
        /// <summary>
        ///  未婚
        /// </summary>     
        [Description("未婚")]
        Unmarried = 0,
        /// <summary>
        /// 已婚
        /// </summary>
        [Description("已婚")]
        Married = 1,
        /// <summary>
        ///  保密
        /// </summary>
        [Description("保密")]
        Secret = 2
    }

    /// <summary>
    /// 是否有子女
    /// </summary>    
    public enum HasChildren
    {
        /// <summary>
        ///  否
        /// </summary> 
        [Description("否")]
        No = 0,
        /// <summary>
        /// 是
        /// </summary>
        [Description("是")]
        Yes = 1,
        /// <summary>
        ///  保密
        /// </summary>   
        [Description("保密")]
        Secret = 2
    }

    /// <summary>
    ///   收入
    /// </summary>
    public enum Income
    {
        /// <summary>
        ///  3000以下
        /// </summary>
        [Description("3000以下")]
        LessThree = 0,
        /// <summary>
        ///   3000-5000
        /// </summary>
        [Description("3000-5000")]
        ThreeFive = 1,
        /// <summary>
        ///  5000-8000
        /// </summary>    
        [Description("5000-8000")]
        FiveEight = 2,
        /// <summary>
        ///  8000-15000
        /// </summary>
        [Description("8000-15000")]
        EightFifteen = 3,
        /// <summary>
        ///    15000-25000
        /// </summary>
        [Description("15000-25000")]
        FifteenTwentyFive = 4,
        /// <summary>
        ///  25000以上
        /// </summary>
        [Description("25000以上")]
        HighTwentyFive = 5,
        /// <summary>
        ///  保密
        /// </summary>  
        [Description("保密")]
        Secret = 6
    }
    /// <summary>
    ///  交通工具
    /// </summary>
    public enum Conveyance
    {
        /// <summary>
        ///   地铁
        /// </summary>       
        [Description("地铁")]
        Metro = 0,
        /// <summary>
        ///  公交
        /// </summary>  
        [Description("公交")]
        Bus = 1,
        /// <summary>
        ///  自驾
        /// </summary>   
        [Description("自驾")]
        Car = 2,
        /// <summary>
        ///    骑行
        /// </summary>
        [Description("骑行")]
        Bike = 3,
        /// <summary>
        ///  步行
        /// </summary>
        [Description("步行")]
        Walk = 4
    }
    /// <summary>
    ///  业务爱好
    /// </summary>    
    public enum Hobby
    {
        /// <summary>
        ///  运动健身
        /// </summary>      
        [Description("运动健身")]
        Sports = 0,
        /// <summary>
        ///   DIY
        /// </summary>    
        [Description("DIY")]
        DIY = 1,
        /// <summary>
        ///   看电影
        /// </summary>  
        [Description("看电影")]
        Movie = 2,
        /// <summary>
        ///    吃美食
        /// </summary>
        [Description("吃美食")]
        Food = 3,
        /// <summary>
        ///   美容护肤
        /// </summary>      
        [Description("美容护肤")]
        Cosmetics = 4,
        /// <summary>
        ///   逛街购物
        /// </summary>、
        [Description("逛街购物")]
        Shopping = 5,
        /// <summary>
        ///  摄影
        /// </summary>      
        [Description("摄影")]
        Photography = 6,
        /// <summary>
        ///     旅行
        /// </summary>
        [Description("旅行")]
        Travel = 7
    }
    /// <summary>
    /// 关注信息
    /// </summary>
    public enum FocusInfo
    {
        /// <summary>
        ///  衣服
        /// </summary>    
        [Description("衣服")]
        Clothes = 0,
        /// <summary>
        /// 箱包鞋履
        /// </summary>
        [Description("箱包鞋履")]
        BagShoes = 1,
        /// <summary>
        ///   化妆护肤
        /// </summary>    
        [Description("化妆护肤")]
        Cosmetics = 2,
        /// <summary>
        /// 珠宝首饰
        /// </summary>
        [Description("珠宝首饰")]
        Jewelry = 3,
        /// <summary>
        ///  数码产品
        /// </summary>   
        [Description("数码产品")]
        Digital = 4,
        /// <summary>
        /// 家居个护
        /// </summary>  
        [Description("家居个护")]
        Household = 5,
        /// <summary>
        ///  美食
        /// </summary>  
        [Description("美食")]
        Food = 6,
        /// <summary>
        ///  配饰
        /// </summary>  
        [Description("配饰")]
        Accessories = 7,
        /// <summary>
        ///  母婴
        /// </summary> 
        [Description("母婴")]
        Maternal = 8,
        /// <summary>
        ///  亲子
        /// </summary>      
        [Description("亲子")]
        Parenting = 9
    }
    /// <summary>
    /// 接受信息方式
    /// </summary>   
    public enum AcceptInfoType
    {
        /// <summary>
        ///  邮件
        /// </summary>  
        [Description("邮件")]
        Email = 0,
        /// <summary>
        ///   邮递
        /// </summary>   
        [Description("邮递")]
        Post = 1,
        /// <summary>
        ///   短信
        /// </summary>  
        [Description("短信")]
        Message = 2,
        /// <summary>
        ///    微信
        /// </summary>   
        [Description("微信")]
        Wechat = 3
    }
    /// <summary>
    /// 购物喜好
    /// </summary>    
    public enum ShoppingInterest
    {
        /// <summary>
        ///  衣服
        /// </summary>   
        [Description("衣服")]
        Clothes = 0,
        /// <summary>
        ///  箱包鞋履
        /// </summary>
        [Description("箱包鞋履")]
        BagShoes = 1,
        /// <summary>
        /// 化妆护肤
        /// </summary>   
        [Description("化妆护肤")]
        Cosmetics = 2,
        /// <summary>
        ///  珠宝首饰
        /// </summary>
        [Description("珠宝首饰")]
        Jewelry = 3,
        /// <summary>
        /// 数码产品
        /// </summary>
        [Description("数码产品")]
        Digital = 4,
        /// <summary>
        /// 家居个护
        /// </summary>
        [Description("家居个护")]
        Household = 5,
        /// <summary>
        ///  美食
        /// </summary>
        [Description("美食")]
        Food = 6,
        /// <summary>
        ///  配饰
        /// </summary>
        [Description("配饰")]
        Accessories = 7,
        /// <summary>
        ///  母婴
        /// </summary>
        [Description("母婴")]
        Maternal = 8,
        /// <summary>
        /// 亲子
        /// </summary>
        [Description("亲子")]
        Parenting = 9
    }
    /// <summary>
    /// 活动喜好
    /// </summary>
    public enum ActiveInterest
    {
        /// <summary>
        /// 美容养生
        /// </summary>
        [Description("美容养生")]
        Beauty = 0,
        /// <summary>
        ///  K歌
        /// </summary>
        [Description("K歌")]
        KTV = 1,
        /// <summary>
        /// 聚餐
        /// </summary>
        [Description("聚餐")]
        Dine = 2,
        /// <summary>
        /// 看电影
        /// </summary>
        [Description("看电影")]
        Movie = 3
    }
    /// <summary>
    ///  证件类型
    /// </summary>
    public enum CredentialsType
    {
        /// <summary>
        /// 未配置
        /// </summary>
        [Description("未配置")]
        Nil = 0,
        /// <summary>
        ///  身份证
        /// </summary>
        [Description("身份证")]
        IDCard = 1,
        /// <summary>
        /// 军官证
        /// </summary>
        [Description("军官证")]
        Officer = 2,
        /// <summary>
        ///  护照
        /// </summary>
        [Description("护照")]
        Passport = 3,
        /// <summary>
        /// 港澳居民通行证
        /// </summary>
        [Description("港澳居民通行证")]
        HangkongAndMacaoResidentPass = 4,
        /// <summary>
        /// 台湾居民通行证
        /// </summary>
        [Description("台湾居民通行证")]
        TaiwanResidentPass = 5,
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 6
    }
    /// <summary>
    /// 学历
    /// </summary>
    public enum Education
    {
        /// <summary>
        /// 初中
        /// </summary>
        [Description("初中")]
        MiddleSchool = 0,
        /// <summary>
        /// 高中
        /// </summary>
        [Description("高中")]
        HighSchool = 1,
        /// <summary>
        /// 专科
        /// </summary>
        [Description("专科")]
        JuniorCollege = 3,
        /// <summary>
        /// 本科
        /// </summary>
        [Description("本科")]
        Unergraduate = 2,

        /// <summary>
        /// 研究生
        /// </summary>
        [Description("研究生")]
        Postgraduate = 4,
        /// <summary>
        /// 博士
        /// </summary>
        [Description("博士")]
        Doctor = 5,
        /// <summary>
        /// 保密
        /// </summary>
        [Description("保密")]
        Secret = 6

    }
}
