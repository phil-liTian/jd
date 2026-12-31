import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusConfigEditInit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          model: {
            ID: 0,
            Title: '超级会员',
            SubTitle: '会员',
            EnabledPhoto: 'https://i1-t.mallcoo.cn/sp_mall/64f7fc29-d3fa-4a97-b39c-69e2f1a9946f.png',
            DisabledPhoto: 'https://i1-t.mallcoo.cn/sp_mall/64f7fc29-d3fa-4a97-b39c-69e2f1a9946f.png',
            Label: 'https://i1-t.mallcoo.cn/sp_mall/64f7fc29-d3fa-4a97-b39c-69e2f1a9946f.png',
            AllowRenew: true,
            RebuyDayBeforeExpired: 7,
            AllowCoupon: false,
            CardSwitch: false,
            ChangeCardAdvanceDay: 3,
            Desc: '马上加入超级会员',
            DescType: 1,
            DescUrl: '',
            IsShowRedeem: true,
            IsShare: true,
            IsRefundAudit: false,
            AgreementSelected: false,
            AgreementName: '超级会员协议',
            Agreement: '欢迎使用超级会员服务！\n\n第一章 会员权益\n1.1 会员享受专属优惠\n1.2 会员优先参与活动\n\n第二章 服务条款\n2.1 会员服务说明\n2.2 会员义务\n\n第三章 免责声明\n3.1 服务中断说明\n3.2 用户责任',
            Del: false,
            Status: 0,
            MallID: 0,
            GroupID: 0,
            CreateTime: null,
            UpdateTime: null,
            CreateUserID: 0,
            UpdateUserID: 0
          },
          MallID: 10296,
          GroupID: 0,
          WaitAuditCount: 0,
          OpType: 1,
          SlideShowModelListJson: ''
        }
      };
    },
  },
] as MockMethod[];