using Mc.Mall.Enum;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Es
{
    public class User : IEntity<long>
    {
        //
        // 摘要:
        //     自增主键
        public long ID { get; set; }

        //
        // 摘要:
        //     平台版本 1：标准版，项目版
        public int PlatForm { get; set; }

        //
        // 摘要:
        //     用户Token
        public string Token { get; set; }

        //
        // 摘要:
        //     昵称
        public string NickName { get; set; }

        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }

        //
        // 摘要:
        //     商场id
        public long MallID { get; set; }

        //
        // 摘要:
        //     项目类型
        public long ProjectType { get; set; }

        //
        // 摘要:
        //     猫酷账号
        public long MallcooNo { get; set; }

        //
        // 摘要:
        //     密码
        public string Pwd { get; set; }

        //
        // 摘要:
        //     手机（登录账号）(密文)
        public string Mobile_enc { get; set; }
        //
        // 摘要:
        //     手机（登录账号）（明文）
        public string Mobile { get; set; }

        //
        // 摘要:
        //     最后登录的ip
        public string IP { get; set; }

        //
        // 摘要:
        //     状态
        public Status Status { get; set; }

        //
        // 摘要:
        //     更新时间
        public DateTime UpdateTime { get; set; }

        //
        // 摘要:
        //     修改人ID
        public long UpdatorID { get; set; }

        //
        // 摘要:
        //     修改人
        public string Updator { get; set; }

        //
        // 摘要:
        //     创建时间
      
        public DateTime CreateTime { get; set; }

        //
        // 摘要:
        //     最后登录时间
        
        public DateTime? LastLoginTime { get; set; }

        //
        // 摘要:
        //     手机认证状态
        public MobileVerStatus MobileVerStatus { get; set; }

        //
        // 摘要:
        //     登录次数
        public long LoginCount { get; set; }

        //
        // 摘要:
        //     项目版来源UID
        public long PPUID { get; set; }

        //
        // 摘要:
        //     邀请人UID
        public long InvitedUID { get; set; }

        //
        // 摘要:
        //     设备来源
        public DataSource? DataSource { get; set; }

        //
        // 摘要:
        //     业务来源ID{开放平台：1}
        public int BusinessSourceID { get; set; }

        //
        // 摘要:
        //     业务来源自定义数据
        public string BusinessSourceData { get; set; }

        //
        // 摘要:
        //     BI同步数据时间
        
        public DateTime BISyncTime { get; set; }

        //
        // 摘要:
        //     是否是用户自行注销
        public bool IsUserLoginOff { get; set; }

        //
        // 摘要:
        //     注销时间
       
        public DateTime LoginOffTime { get; set; }

        //
        // 摘要:
        //     是否注销(2021-11-8 与会员表统一使用)
        public bool IsLoginOff { get; set; }

        //
        // 摘要:
        //     LogicID
        public long? LogicID { get; set; }

        public User()
        {
            PlatForm = 1;
            Status = Status.Normal;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            BISyncTime = DateTime.Now;
            Mobile_enc = "";
        }
    }
}
