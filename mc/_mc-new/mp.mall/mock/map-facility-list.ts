import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Map/FacilityList',
    method: 'post',
    response: ({ query, body }) => {
      // 模拟地图公共设施数据
      const mockFacilityList = [
        {
          ID: 1,
          ClassID: 'facility_001',
          Name: '停车场',
          IconForSearch: '//i1.mallcoo.cn/sp_mall/6e0ef6f7-fb63-4f1b-8761-b6dd0536f3d3_60x60_2_0_0.png',
          IconForMap: '//i1.mallcoo.cn/sp_mall/6f05fa6e-02bb-4909-be64-bf9eef6d9c71_60x60_2_0_0.png',
          IsDefault: true,
          SortNum: 1
        },
        {
          ID: 2,
          ClassID: 'facility_002',
          Name: '洗手间',
          IconForSearch: '//i1.mallcoo.cn/sp_mall/7a2ef6f7-fb63-4f1b-8761-b6dd0536f3d4_60x60_2_0_0.png',
          IconForMap: '//i1.mallcoo.cn/sp_mall/8b15fa6e-02bb-4909-be64-bf9eef6d9c72_60x60_2_0_0.png',
          IsDefault: false,
          SortNum: 2
        },
        {
          ID: 3,
          ClassID: 'facility_003',
          Name: '电梯',
          IconForSearch: '//i1.mallcoo.cn/sp_mall/9c3ef6f7-fb63-4f1b-8761-b6dd0536f3d5_60x60_2_0_0.png',
          IconForMap: '//i1.mallcoo.cn/sp_mall/ad25fa6e-02bb-4909-be64-bf9eef6d9c73_60x60_2_0_0.png',
          IsDefault: false,
          SortNum: 3
        },
        {
          ID: 4,
          ClassID: 'facility_004',
          Name: '服务台',
          IconForSearch: '//i1.mallcoo.cn/sp_mall/be4ef6f7-fb63-4f1b-8761-b6dd0536f3d6_60x60_2_0_0.png',
          IconForMap: '//i1.mallcoo.cn/sp_mall/ce35fa6e-02bb-4909-be64-bf9eef6d9c74_60x60_2_0_0.png',
          IsDefault: false,
          SortNum: 4
        },
        {
          ID: 5,
          ClassID: 'facility_005',
          Name: 'ATM',
          IconForSearch: '//i1.mallcoo.cn/sp_mall/df5ef6f7-fb63-4f1b-8761-b6dd0536f3d7_60x60_2_0_0.png',
          IconForMap: '//i1.mallcoo.cn/sp_mall/df45fa6e-02bb-4909-be64-bf9eef6d9c75_60x60_2_0_0.png',
          IsDefault: false,
          SortNum: 5
        }
      ];

      return {
        code: 0,
        Message: 'success',
        Data: {
          data: mockFacilityList,
          totalCount: mockFacilityList.length,
          page: 1,
          pageSize: 10,
        },
      };
    },
  },
] as MockMethod[];