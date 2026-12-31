import { MockMethod } from 'vite-plugin-mock';

export default [
  // 基础数据列表
  {
    url: '/api-mock/mp/Basic/BasicDataListView',
    method: 'post',
    response: ({ query, body }) => {
      const { parentId, pageIndex = 1, pageSize = 10, jsFunc } = body;
      
      // 模拟数据
      const mockData = [
        {
          ID: '1',
          Name: '商品分类',
          SortNum: '1',
          Desc: '商品分类描述',
          Code: 'A01',
          Status: 1,
          CreateTime: '2024-01-15 14:30:25',
          Creator: '管理员'
        },
        {
          ID: '2',
          Name: '支付方式',
          SortNum: '2',
          Desc: '支付方式描述',
          Code: 'A02',
          Status: 1,
          CreateTime: '2024-01-16 09:15:42',
          Creator: '张三'
        },
        {
          ID: '3',
          Name: '订单状态',
          SortNum: '3',
          Desc: '订单状态描述',
          Code: 'A03',
          Status: 1,
          CreateTime: '2024-01-17 16:45:18',
          Creator: '李四'
        },
        {
          ID: '4',
          Name: '会员等级',
          SortNum: '4',
          Desc: '会员等级描述',
          Code: 'A04',
          Status: 2,
          CreateTime: '2024-01-18 11:20:33',
          Creator: '王五'
        }
      ];
      
      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },

  // 基础数据树
  {
    url: '/api-mock/mp/Basic/GetBasicDataTree',
    method: 'post',
    response: ({ query, body }) => {
      const mockTreeData = [
        {
          id: 0,
          name: '全部数据',
          pareId: 0,
          isParent: true,
          Code: '',
          level: 0,
          open: true
        },
        {
          id: 1,
          name: '商品分类',
          pareId: 0,
          Code: 'A01',
          level: 1
        },
        {
          id: 2,
          name: '支付方式',
          pareId: 0,
          Code: 'A02',
          level: 1
        },
        {
          id: 3,
          name: '订单状态',
          pareId: 0,
          Code: 'A03',
          level: 1
        }
      ];
      
      return mockTreeData;
    },
  },

  // 获取最大Code
  {
    url: '/api-mock/mp/Basic/BasicGetMaxCode',
    method: 'post',
    response: ({ query, body }) => {
      const { parentId } = body;
      
      // 根据parentId返回不同的最大code
      if (parentId == 1) {
        return 'A02';
      } else if (parentId == 2) {
        return 'B01';
      } else if (parentId == 3) {
        return 'C01';
      } else {
        return '1';
      }
    },
  },

  // 更新状态（删除）
  {
    url: '/api-mock/mp/Basic/UpdateStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;
      
      return {
        m: 1,
        e: '',
      };
    },
  },

  // 新增/编辑基础数据
  {
    url: '/api-mock/mp/Basic/BasicDataDoEdit',
    method: 'post',
    response: ({ query, body }) => {
      const { postData, similarCode, similarName } = body;
      const formData = JSON.parse(decodeURIComponent(postData));
      
      // 模拟新增
      if (!formData.ID || formData.ID == 0) {
        return {
          m: 1,
          e: '',
          d: {
            success: true,
            backBasicDict: {
              ID: '1001',
              Name: formData.Name,
              ParentID: formData.ParentID,
              Code: formData.Code,
              Desc: formData.Desc,
              SortNum: '1'
            }
          }
        };
      } 
      // 模拟编辑
      else {
        return {
          m: 1,
          e: '',
          d: {
            success: true,
            backBasicDict: {
              ID: formData.ID,
              Name: formData.Name,
              ParentID: formData.ParentID,
              Code: formData.Code,
              Desc: formData.Desc,
              SortNum: formData.SortNum
            }
          }
        };
      }
    },
  },

  // 保存排序
  {
    url: '/api-mock/mp/Basic/BasicDataSortSave',
    method: 'post',
    response: ({ query, body }) => {
      const { postData } = body;
      const array = JSON.parse(postData);
      
      return {
        m: 1,
        e: '',
        d: {
          success: true
        }
      };
    },
  },
] as MockMethod[];