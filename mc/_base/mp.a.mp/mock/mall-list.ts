import { MockMethod } from 'vite-plugin-mock';

export default [
  // 项目列表初始化（城市列表数据）
  {
    url: '/api-mock/mp/Mall/ListInit',
    method: 'post',
    response: () => {
      return {
        m: 1,
        e: '',
        d: {
          cityList: [
            '上海', '北京', '广州', '深圳', '成都', '杭州',
            '武汉', '南京', '重庆', '西安', '天津', '苏州',
            '长沙', '郑州', '东莞', '青岛', '沈阳', '宁波',
            '昆明', '大连'
          ]
        }
      };
    }
  },
  // 项目列表数据
  {
    url: '/api-mock/mp/Mall/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 20 } = body || {};

      const mockData = [
        {
          ID: 10001,
          Name: '万达广场（五角场店）',
          City: '上海',
          CreatorID: 1001,
          Creator: '张三',
          CreateTime: '2023-01-15 10:30:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 100
        },
        {
          ID: 10002,
          Name: '龙湖天街（北京长楹店）',
          City: '北京',
          CreatorID: 1002,
          Creator: '李四',
          CreateTime: '2023-02-20 14:20:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 90
        },
        {
          ID: 10003,
          Name: '太古里（成都店）',
          City: '成都',
          CreatorID: 1003,
          Creator: '王五',
          CreateTime: '2023-03-10 09:15:00',
          IsOnline: false,
          MallType: 2,
          Status: 0,
          StatusText: 'Freezed',
          Rank: 80
        },
        {
          ID: 10004,
          Name: '华润万象城（深圳店）',
          City: '深圳',
          CreatorID: 1004,
          Creator: '赵六',
          CreateTime: '2023-04-05 16:45:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 95
        },
        {
          ID: 10005,
          Name: '银泰百货（杭州武林店）',
          City: '杭州',
          CreatorID: 1005,
          Creator: '孙七',
          CreateTime: '2023-05-18 11:30:00',
          IsOnline: false,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 70
        },
        {
          ID: 10006,
          Name: '天河城（广州店）',
          City: '广州',
          CreatorID: 1006,
          Creator: '周八',
          CreateTime: '2023-06-22 13:00:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 85
        },
        {
          ID: 10007,
          Name: '测试项目A',
          City: '上海',
          CreatorID: 1007,
          Creator: '测试员',
          CreateTime: '2024-01-10 08:00:00',
          IsOnline: false,
          MallType: 2,
          Status: 0,
          StatusText: 'Freezed',
          Rank: 10
        },
        {
          ID: 10008,
          Name: '大悦城（天津店）',
          City: '天津',
          CreatorID: 1008,
          Creator: '吴九',
          CreateTime: '2023-07-30 15:20:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 75
        },
        {
          ID: 10009,
          Name: '凯德来福士（重庆店）',
          City: '重庆',
          CreatorID: 1009,
          Creator: '郑十',
          CreateTime: '2023-08-12 09:00:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 88
        },
        {
          ID: 10010,
          Name: '中粮大悦城（西安店）',
          City: '西安',
          CreatorID: 1010,
          Creator: '冯十一',
          CreateTime: '2023-09-05 10:15:00',
          IsOnline: false,
          MallType: 1,
          Status: 0,
          StatusText: 'Freezed',
          Rank: 60
        },
        {
          ID: 10011,
          Name: '恒隆广场（上海店）',
          City: '上海',
          CreatorID: 1011,
          Creator: '陈十二',
          CreateTime: '2023-09-18 14:30:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 92
        },
        {
          ID: 10012,
          Name: 'SKP（北京店）',
          City: '北京',
          CreatorID: 1012,
          Creator: '褚十三',
          CreateTime: '2023-10-01 11:00:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 98
        },
        {
          ID: 10013,
          Name: '金鹰国际购物中心（南京店）',
          City: '南京',
          CreatorID: 1013,
          Creator: '卫十四',
          CreateTime: '2023-10-15 16:20:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 78
        },
        {
          ID: 10014,
          Name: '苏州中心项目',
          City: '苏州',
          CreatorID: 1014,
          Creator: '蒋十五',
          CreateTime: '2023-11-02 08:45:00',
          IsOnline: false,
          MallType: 2,
          Status: 1,
          StatusText: 'Normal',
          Rank: 20
        },
        {
          ID: 10015,
          Name: '正佳广场（广州店）',
          City: '广州',
          CreatorID: 1015,
          Creator: '沈十六',
          CreateTime: '2023-11-20 13:30:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 82
        },
        {
          ID: 10016,
          Name: '武汉天地壹方购物中心',
          City: '武汉',
          CreatorID: 1016,
          Creator: '韩十七',
          CreateTime: '2023-12-05 09:30:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 72
        },
        {
          ID: 10017,
          Name: 'IFS国际金融中心（成都店）',
          City: '成都',
          CreatorID: 1017,
          Creator: '杨十八',
          CreateTime: '2023-12-18 15:00:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 91
        },
        {
          ID: 10018,
          Name: '测试项目B',
          City: '深圳',
          CreatorID: 1018,
          Creator: '测试员B',
          CreateTime: '2024-02-01 10:00:00',
          IsOnline: false,
          MallType: 2,
          Status: -1,
          StatusText: 'Deleted',
          Rank: 5
        },
        {
          ID: 10019,
          Name: '长沙IFS',
          City: '长沙',
          CreatorID: 1019,
          Creator: '朱十九',
          CreateTime: '2024-01-08 11:20:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 68
        },
        {
          ID: 10020,
          Name: '万象汇（郑州店）',
          City: '郑州',
          CreatorID: 1020,
          Creator: '秦二十',
          CreateTime: '2024-01-22 14:10:00',
          IsOnline: false,
          MallType: 1,
          Status: 0,
          StatusText: 'Freezed',
          Rank: 55
        },
        {
          ID: 10021,
          Name: '海岸城（深圳店）',
          City: '深圳',
          CreatorID: 1021,
          Creator: '尤二一',
          CreateTime: '2024-02-15 09:45:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 86
        },
        {
          ID: 10022,
          Name: '印象城（杭州余杭店）',
          City: '杭州',
          CreatorID: 1022,
          Creator: '许二二',
          CreateTime: '2024-03-01 16:30:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 65
        },
        {
          ID: 10023,
          Name: '测试项目C',
          City: '北京',
          CreatorID: 1023,
          Creator: '测试员C',
          CreateTime: '2024-03-10 08:00:00',
          IsOnline: false,
          MallType: 2,
          Status: 0,
          StatusText: 'Freezed',
          Rank: 8
        },
        {
          ID: 10024,
          Name: '东方新天地（北京店）',
          City: '北京',
          CreatorID: 1024,
          Creator: '何二四',
          CreateTime: '2024-03-20 10:50:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 77
        },
        {
          ID: 10025,
          Name: '海上世界（深圳蛇口店）',
          City: '深圳',
          CreatorID: 1025,
          Creator: '吕二五',
          CreateTime: '2024-04-01 13:15:00',
          IsOnline: true,
          MallType: 1,
          Status: 1,
          StatusText: 'Normal',
          Rank: 83
        }
      ];

      // 分页处理
      const start = (Number(pageIndex) - 1) * Number(pageSize);
      const end = start + Number(pageSize);
      const pageData = mockData.slice(start, end);

      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  // 修改项目状态
  {
    url: '/api-mock/mp/Mall/UpdateMallStatus',
    method: 'post',
    response: () => {
      return { success: true, err: '' };
    }
  },
  // 修改上线状态
  {
    url: '/api-mock/mp/Mall/UpdateMallOnline',
    method: 'post',
    response: () => {
      return { success: true, err: '' };
    }
  },
  // 修改项目类型
  {
    url: '/api-mock/mp/Mall/UpdateMallType',
    method: 'post',
    response: () => {
      return { success: true, err: '' };
    }
  },
  // 修改权重
  {
    url: '/api-mock/mp/Mall/ChangeRank',
    method: 'post',
    response: () => {
      return { success: true, err: '' };
    }
  },
  // 状态修改记录
  {
    url: '/api-mock/mp/Mall/FindStatusLog',
    method: 'post',
    response: () => {
      return {
        success: true,
        logList: [
          {
            CreateTime: '/Date(1710488425000)/',
            BeforeStatus: 1,
            AfterStatus: 0,
            Creator: '管理员',
            Remark: '项目装修中，暂时冻结'
          },
          {
            CreateTime: '/Date(1710554400000)/',
            BeforeStatus: 0,
            AfterStatus: 1,
            Creator: '管理员',
            Remark: '装修完成，恢复正常'
          },
          {
            CreateTime: '/Date(1710640800000)/',
            BeforeStatus: 1,
            AfterStatus: 0,
            Creator: '运营经理',
            Remark: '合同到期，暂停服务'
          },
          {
            CreateTime: '/Date(1710900000000)/',
            BeforeStatus: 0,
            AfterStatus: 1,
            Creator: '运营经理',
            Remark: '合同续签完成，恢复正常运营'
          }
        ]
      };
    }
  },
  // 删除项目
  {
    url: '/api-mock/mp/Mall/DeleteMall',
    method: 'post',
    response: () => {
      return { success: true };
    }
  },
  // 导出项目列表
  {
    url: '/api-mock/mp/Mall/ExportMallListByCondition',
    method: 'get',
    response: () => {
      return {
        m: 1,
        e: '',
        Message: '任务创建成功，请稍后至下载列表页查看'
      };
    }
  }
] as MockMethod[];