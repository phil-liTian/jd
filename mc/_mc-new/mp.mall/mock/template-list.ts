import { MockMethod } from 'vite-plugin-mock';

export default [
  // 模板列表视图接口
  {
    url: '/api-mock/mp/Template/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 20, title = '' } = body;

      // 模拟模板数据
      const mockData = [
        {
          ID: 1,
          TemplateID: 'T001',
          Title: '默认模板',
          TempContent: '<div>原始模板内容</div>',
          Content: '<div>模板内容</div>',
          CreaterID: 1,
          Creater: '管理员',
          CreateTime: '2024-01-01 10:00:00',
          UpdatorID: 1,
          Updator: '管理员',
          UpdateTime: '2024-01-15 15:30:00'
        },
        {
          ID: 2,
          TemplateID: 'T002',
          Title: '春节模板',
          TempContent: '<div>春节原始模板</div>',
          Content: '<div>春节模板内容</div>',
          CreaterID: 1,
          Creater: '管理员',
          CreateTime: '2024-01-05 09:00:00',
          UpdatorID: 2,
          Updator: '运营人员',
          UpdateTime: '2024-01-20 11:20:00'
        },
        {
          ID: 3,
          TemplateID: 'T003',
          Title: '夏季促销模板',
          TempContent: '<div>夏季促销原始模板</div>',
          Content: '<div>夏季促销模板内容</div>',
          CreaterID: 1,
          Creater: '管理员',
          CreateTime: '2024-02-10 14:00:00',
          UpdatorID: 1,
          Updator: '管理员',
          UpdateTime: '2024-02-25 16:45:00'
        },
        {
          ID: 4,
          TemplateID: 'T004',
          Title: '周年庆模板',
          TempContent: '<div>周年庆原始模板</div>',
          Content: '<div>周年庆模板内容</div>',
          CreaterID: 2,
          Creater: '运营人员',
          CreateTime: '2024-03-01 08:30:00',
          UpdatorID: 2,
          Updator: '运营人员',
          UpdateTime: '2024-03-05 10:00:00'
        },
        {
          ID: 5,
          TemplateID: 'T005',
          Title: '国庆模板',
          TempContent: '<div>国庆原始模板</div>',
          Content: '<div>国庆模板内容</div>',
          CreaterID: 1,
          Creater: '管理员',
          CreateTime: '2024-04-12 11:15:00',
          UpdatorID: 1,
          Updator: '管理员',
          UpdateTime: '2024-04-18 13:30:00'
        }
      ];

      // 标题筛选
      let filteredData = mockData;
      if (title) {
        filteredData = filteredData.filter(item => item.Title.includes(title));
      }

      const totalCount = filteredData.length;
      const start = (pageIndex - 1) * pageSize;
      const end = start + pageSize;
      const pageData = filteredData.slice(start, end);

      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: totalCount,
          page: pageIndex,
          pageSize: pageSize
        }
      };
    }
  },
  // 删除模板（更新状态）
  {
    url: '/api-mock/mp/Template/UpdateStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;

      return {
        m: 1,
        e: '',
        d: {
          success: true
        }
      };
    }
  }
] as MockMethod[];