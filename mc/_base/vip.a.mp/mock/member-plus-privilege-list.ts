import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusPrivilege/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 20, mallID, status } = body;

      // 模拟数据
      const mockData = [
        {
          ID: 1,
          Name: '生日特权',
          PrivilegeType: 1,
          PrivilegeTypeDesc: '智能营销',
          Updator: '管理员张三',
          UpdateTime: '2024-03-01 10:00:00',
          Status: 1,
          StatusCss: 'label-success',
          Del: false
        },
        {
          ID: 2,
          Name: '专属客服',
          PrivilegeType: 2,
          PrivilegeTypeDesc: '只展示',
          Updator: '管理员李四',
          UpdateTime: '2024-03-02 11:30:00',
          Status: 1,
          StatusCss: 'label-success',
          Del: false
        },
        {
          ID: 3,
          Name: '积分翻倍',
          PrivilegeType: 1,
          PrivilegeTypeDesc: '智能营销',
          Updator: '管理员王五',
          UpdateTime: '2024-03-03 14:20:00',
          Status: 0,
          StatusCss: 'label-warning',
          Del: false
        },
        {
          ID: 4,
          Name: '免费配送',
          PrivilegeType: 3,
          PrivilegeTypeDesc: '第三方权益',
          Updator: '管理员赵六',
          UpdateTime: '2024-03-04 16:45:00',
          Status: 1,
          StatusCss: 'label-success',
          Del: true
        }
      ];

      // 模拟状态字典
      const extStatusDict = {
        1: '启用',
        2: '禁用',
        3: '已删除',
        4: '启用'
      };

      // 过滤逻辑
      let filteredData = [...mockData];
      
      if (status !== undefined && status !== '') {
        filteredData = filteredData.filter(item => item.Status == status);
      }

      // 分页处理
      const totalCount = filteredData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      return {
        Code: 1,
        Data: {
          data: pageData,
          totalCount: totalCount,
          page: pageIndex,
          pageSize: pageSize,
          extStatusDict: extStatusDict,
          hasEdit: true,
          mallID: mallID || 10296,
          groupID: 4,
          privilegeSiteUrl: 'https://mp-t.mallcoo.cn/'
        }
      };
    }
  }
] as MockMethod[];