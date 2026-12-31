import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusPrivilege/GrantRecordListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, cardNo, mobile, useChannel, privilegeType, privilegeGrantType, privilegeID, startCreateTime, endCreateTime } = body;

      // 模拟数据
      const mockData = [
        {
          ID: 1,
          CardNo: 'VIP001',
          UserID: 1001,
          Mobile: '13800138000',
          PrivilegeID: 101,
          PrivilegeName: '生日特权',
          Type: 1,
          GrantType: 1,
          GrantChannel: 1,
          GrantContent: '生日当天享受8折优惠，包含所有商品',
          Cost: 50.00,
          CreateTime: '2024-03-01 10:00:00',
          Status: 1
        },
        {
          ID: 2,
          CardNo: 'VIP002',
          UserID: 1002,
          Mobile: '13900139000',
          PrivilegeID: 102,
          PrivilegeName: '专属客服',
          Type: 2,
          GrantType: 2,
          GrantChannel: 2,
          GrantContent: '提供7x24小时专属客服支持，快速响应问题',
          Cost: 100.00,
          CreateTime: '2024-03-02 10:00:00',
          Status: 1
        },
        {
          ID: 3,
          CardNo: 'VIP003',
          UserID: 1003,
          Mobile: '13700137000',
          PrivilegeID: 103,
          PrivilegeName: '积分翻倍这是一个很长的权益发放详情内容，用于测试文本截断功能',
          Type: 1,
          GrantType: 1,
          GrantChannel: 1,
          GrantContent: '积分翻倍这是一个很长的权益发放详情内容，用于测试文本截断功能，当内容超过20个字符时应该显示省略号',
          Cost: 30.50,
          CreateTime: '2024-03-03 10:00:00',
          Status: 1
        }
      ];

      // 模拟字典数据
      const grantChannelDict = [
        {
          key: 1,
          value: '系统自动发放'
        },
        {
          key: 2,
          value: '人工发放'
        },
        {
          key: 3,
          value: '活动发放'
        }
      ];

      const privilegeTypeDict = [
        {
          key: 1,
          value: '智能营销'
        },
        {
          key: 2,
          value: '只展示'
        },
        {
          key: 3,
          value: '第三方权益'
        }
      ];

      const privilegeGrantTypeDict = [
        {
          key: 1,
          value: '新用户发放'
        },
        {
          key: 2,
          value: '升级发放'
        },
        {
          key: 3,
          value: '续费发放'
        },
        {
          key: 4,
          value: '活动发放'
        }
      ];

      // 过滤逻辑
      let filteredData = [...mockData];
      
      if (cardNo) {
        filteredData = filteredData.filter(item => item.CardNo.includes(cardNo));
      }
      
      if (mobile) {
        filteredData = filteredData.filter(item => item.Mobile.includes(mobile));
      }
      
      if (useChannel) {
        filteredData = filteredData.filter(item => item.GrantChannel == useChannel);
      }
      
      if (privilegeType) {
        filteredData = filteredData.filter(item => item.Type == privilegeType);
      }
      
      if (privilegeGrantType) {
        filteredData = filteredData.filter(item => item.GrantType == privilegeGrantType);
      }
      
      if (privilegeID) {
        filteredData = filteredData.filter(item => item.PrivilegeID == privilegeID);
      }
      
      if (startCreateTime && endCreateTime) {
        filteredData = filteredData.filter(item => {
          const createTime = new Date(item.CreateTime);
          const start = new Date(startCreateTime);
          const end = new Date(endCreateTime);
          return createTime >= start && createTime <= end;
        });
      }

      // 分页处理
      const totalCount = filteredData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: totalCount,
          page: pageIndex,
          pageSize: pageSize,
          grantChannelDict: grantChannelDict,
          privilegeTypeDict: privilegeTypeDict,
          privilegeGrantTypeDict: privilegeGrantTypeDict,
          mallID: mallID || 10296,
          groupID: 4
        }
      };
    }
  }
] as MockMethod[];