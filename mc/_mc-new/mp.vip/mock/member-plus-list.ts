import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlus/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, cardNo, mobile, userID, keyword, extStatus, cardLevelName } = body;

      // 模拟数据
      const mockData = [
        {
          ID: 1,
          CardNo: 'VIP001',
          UserID: 1001,
          Mobile: '13800138000',
          CardLevelID: 1,
          RealName: '张三',
          IDNumber: '310101199001011234',
          EnableTime: '2024-01-01 10:00:00',
          ExpireTime: '2025-01-01 10:00:00',
          FirstBuyTime: '2024-01-01 10:00:00',
          Status: 1,
          MemberPlusStatus: 1
        },
        {
          ID: 2,
          CardNo: 'VIP002',
          UserID: 1002,
          Mobile: '13900139000',
          CardLevelID: 2,
          RealName: '李四',
          IDNumber: '310101199002022345',
          EnableTime: '2024-02-01 10:00:00',
          ExpireTime: '2025-02-01 10:00:00',
          FirstBuyTime: '2024-02-01 10:00:00',
          Status: 0,
          MemberPlusStatus: -1000
        },
        {
          ID: 3,
          CardNo: 'VIP003',
          UserID: 1003,
          Mobile: '13700137000',
          CardLevelID: 1,
          RealName: '王五',
          IDNumber: '310101199003033456',
          EnableTime: '2024-03-01 10:00:00',
          ExpireTime: '2025-03-01 10:00:00',
          FirstBuyTime: '2024-03-01 10:00:00',
          Status: 1,
          MemberPlusStatus: 1
        }
      ];

      // 模拟卡级数据
      const cardLevels = [
        {
          ID: 1,
          CardLevelName: '黄金会员'
        },
        {
          ID: 2,
          CardLevelName: '钻石会员'
        }
      ];

      // 模拟状态字典
      const extStatusDict = {
        1: '生效',
        2: '过期',
        '-1000': '已冻结',
        3: '未生效',
        4: '失效'
      };

      // 模拟权限
      const hasEdit = true;

      // 过滤逻辑
      let filteredData = [...mockData];
      
      if (cardNo) {
        filteredData = filteredData.filter(item => item.CardNo.includes(cardNo));
      }
      
      if (mobile) {
        filteredData = filteredData.filter(item => item.Mobile.includes(mobile));
      }
      
      if (userID) {
        filteredData = filteredData.filter(item => item.UserID == userID);
      }
      
      if (keyword) {
        filteredData = filteredData.filter(item => 
          item.RealName.includes(keyword) || item.IDNumber.includes(keyword)
        );
      }
      
      if (extStatus) {
        filteredData = filteredData.filter(item => {
          const status = MemberPlusStatusHelper.getExtStatus(item.MemberPlusStatus, item.Status);
          return status == extStatus;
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
          cardLevels: cardLevels,
          extStatusDict: extStatusDict,
          hasEdit: hasEdit,
          mallID: mallID || 10296,
          groupID: 4
        }
      };
    }
  }
] as MockMethod[];

// 模拟MemberPlus状态帮助类
class MemberPlusStatusHelper {
  static getExtStatus(memberPlusStatus: number, status: number): number {
    if (status === 0) return -1000; // 已冻结
    if (memberPlusStatus === 1) return 1; // 生效
    if (memberPlusStatus === 2) return 2; // 过期
    if (memberPlusStatus === 3) return 3; // 未生效
    if (memberPlusStatus === 4) return 4; // 失效
    return 1;
  }
}