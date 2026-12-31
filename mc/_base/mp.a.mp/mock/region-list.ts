import { MockMethod } from 'vite-plugin-mock';

export default [
  // 省份列表接口（用于下拉框）
  {
    url: '/api-mock/mp/Region/ProvinceList',
    method: 'post',
    response: ({ query, body }) => {
      // 模拟省份数据
      const mockData = [
        { ID: 110000, Name: '北京市', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 120000, Name: '天津市', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 130000, Name: '河北省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 140000, Name: '山西省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 150000, Name: '内蒙古自治区', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 210000, Name: '辽宁省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 220000, Name: '吉林省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 230000, Name: '黑龙江省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 310000, Name: '上海市', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 320000, Name: '江苏省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 330000, Name: '浙江省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 340000, Name: '安徽省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 350000, Name: '福建省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 360000, Name: '江西省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 370000, Name: '山东省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 410000, Name: '河南省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 420000, Name: '湖北省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 430000, Name: '湖南省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 440000, Name: '广东省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 450000, Name: '广西壮族自治区', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 460000, Name: '海南省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 500000, Name: '重庆市', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 510000, Name: '四川省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 520000, Name: '贵州省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 530000, Name: '云南省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 540000, Name: '西藏自治区', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 610000, Name: '陕西省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 620000, Name: '甘肃省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 630000, Name: '青海省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 640000, Name: '宁夏回族自治区', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 650000, Name: '新疆维吾尔自治区', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 710000, Name: '台湾省', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 810000, Name: '香港特别行政区', Depth: 1, ParentID: 0, Status: 1 },
        { ID: 820000, Name: '澳门特别行政区', Depth: 1, ParentID: 0, Status: 1 }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: 1,
          pageSize: 100
        }
      };
    }
  },
  // 区域列表视图接口
  {
    url: '/api-mock/mp/Region/RegionListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, province, city, status = 1, keyword = '', depth } = body;

      // 模拟区域数据
      const mockData = [
        {
          ID: 110000,
          Name: '北京市',
          Depth: 1,
          ParentID: 0,
          CityLevel: null,
          CityLevelName: '',
          ZipCode: '100000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-15 10:30:00'
        },
        {
          ID: 110100,
          Name: '北京市',
          Depth: 2,
          ParentID: 110000,
          CityLevel: 1,
          CityLevelName: '一线城市',
          ZipCode: '100000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-15 10:30:00'
        },
        {
          ID: 110101,
          Name: '东城区',
          Depth: 3,
          ParentID: 110100,
          CityLevel: null,
          CityLevelName: '',
          ZipCode: '100010',
          HasDeveloped: false,
          IsHot: false,
          Status: 1,
          CreateTime: '2024-01-15 10:30:00'
        },
        {
          ID: 110102,
          Name: '西城区',
          Depth: 3,
          ParentID: 110100,
          CityLevel: null,
          CityLevelName: '',
          ZipCode: '100032',
          HasDeveloped: false,
          IsHot: false,
          Status: 1,
          CreateTime: '2024-01-15 10:30:00'
        },
        {
          ID: 310000,
          Name: '上海市',
          Depth: 1,
          ParentID: 0,
          CityLevel: null,
          CityLevelName: '',
          ZipCode: '200000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-16 14:20:00'
        },
        {
          ID: 310100,
          Name: '上海市',
          Depth: 2,
          ParentID: 310000,
          CityLevel: 1,
          CityLevelName: '一线城市',
          ZipCode: '200000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-16 14:20:00'
        },
        {
          ID: 440000,
          Name: '广东省',
          Depth: 1,
          ParentID: 0,
          CityLevel: null,
          CityLevelName: '',
          ZipCode: '510000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-17 09:15:00'
        },
        {
          ID: 440100,
          Name: '广州市',
          Depth: 2,
          ParentID: 440000,
          CityLevel: 1,
          CityLevelName: '一线城市',
          ZipCode: '510000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-17 09:15:00'
        },
        {
          ID: 440300,
          Name: '深圳市',
          Depth: 2,
          ParentID: 440000,
          CityLevel: 1,
          CityLevelName: '一线城市',
          ZipCode: '518000',
          HasDeveloped: true,
          IsHot: true,
          Status: 1,
          CreateTime: '2024-01-17 09:15:00'
        },
        {
          ID: 320000,
          Name: '江苏省',
          Depth: 1,
          ParentID: 0,
          CityLevel: null,
          CityLevelName: '',
          ZipCode: '210000',
          HasDeveloped: true,
          IsHot: false,
          Status: 1,
          CreateTime: '2024-01-18 11:00:00'
        },
        {
          ID: 320100,
          Name: '南京市',
          Depth: 2,
          ParentID: 320000,
          CityLevel: 2,
          CityLevelName: '二线城市',
          ZipCode: '210000',
          HasDeveloped: true,
          IsHot: false,
          Status: 1,
          CreateTime: '2024-01-18 11:00:00'
        },
        {
          ID: 320500,
          Name: '苏州市',
          Depth: 2,
          ParentID: 320000,
          CityLevel: 2,
          CityLevelName: '二线城市',
          ZipCode: '215000',
          HasDeveloped: true,
          IsHot: false,
          Status: 0,
          CreateTime: '2024-01-18 11:00:00'
        }
      ];

      // 筛选处理
      let filteredData = mockData;
      
      if (province) {
        filteredData = filteredData.filter(item => item.ParentID === province || item.ID === province);
      }
      
      if (city) {
        filteredData = filteredData.filter(item => item.ParentID === city);
      }
      
      if (status !== undefined && status !== '') {
        filteredData = filteredData.filter(item => item.Status === parseInt(status));
      }
      
      if (keyword) {
        filteredData = filteredData.filter(item => item.Name.includes(keyword));
      }
      
      if (depth) {
        filteredData = filteredData.filter(item => item.Depth === parseInt(depth));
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
  // 城市列表接口
  {
    url: '/api-mock/mp/Region/CityList',
    method: 'post',
    response: ({ query, body }) => {
      const { provinceID } = body;

      // 模拟城市数据
      const cityData: { [key: number]: any[] } = {
        110000: [
          { ID: 110100, Name: '北京市', ParentID: 110000, Depth: 2, Status: 1 }
        ],
        310000: [
          { ID: 310100, Name: '上海市', ParentID: 310000, Depth: 2, Status: 1 }
        ],
        440000: [
          { ID: 440100, Name: '广州市', ParentID: 440000, Depth: 2, Status: 1 },
          { ID: 440300, Name: '深圳市', ParentID: 440000, Depth: 2, Status: 1 },
          { ID: 441200, Name: '珠海市', ParentID: 440000, Depth: 2, Status: 1 }
        ],
        320000: [
          { ID: 320100, Name: '南京市', ParentID: 320000, Depth: 2, Status: 1 },
          { ID: 320500, Name: '苏州市', ParentID: 320000, Depth: 2, Status: 1 },
          { ID: 320600, Name: '南通市', ParentID: 320000, Depth: 2, Status: 1 }
        ]
      };

      const mockData = cityData[provinceID] || [];

      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: 1,
          pageSize: 100
        }
      };
    }
  },
  // 区域保存接口
  {
    url: '/api-mock/mp/Region/RegionSave',
    method: 'post',
    response: ({ query, body }) => {
      const { ID, Name, Depth, ParentID, ZipCode, HasDeveloped, IsHot, isAdd, beforRegionID } = body;

      if (!ID || !Name) {
        return {
          code: 0,
          mess: '区域ID与区域名称不能为空'
        };
      }

      if (Depth != 1 && !ParentID) {
        return {
          code: 0,
          mess: '请选择所属父类'
        };
      }

      if (isAdd === 0) {
        // 新增
        if (ID < 100000 || ID > 999999) {
          return {
            code: 0,
            mess: `区域ID【${ID}】不正确,只能六位数`
          };
        }
      } else {
        // 编辑
        if (ID != beforRegionID) {
          return {
            code: 0,
            mess: `区域ID【${beforRegionID}】不能被修改`
          };
        }
      }

      return {
        code: 1,
        mess: '保存成功'
      };
    }
  },
  // 修改状态接口
  {
    url: '/api-mock/mp/Region/UpdateMallStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { regionid, status } = body;

      if (!regionid) {
        return {
          success: false,
          err: '参数错误，不存在此省市区数据'
        };
      }

      return {
        success: true,
        err: ''
      };
    }
  },
  // 修改是否已开发城市接口
  {
    url: '/api-mock/mp/Region/ChangeHasDeveloped',
    method: 'post',
    response: ({ query, body }) => {
      const { id, hasDeveloped } = body;

      if (!id) {
        return {
          success: false,
          err: '参数错误'
        };
      }

      return {
        success: true,
        err: ''
      };
    }
  },
  // 修改城市等级接口
  {
    url: '/api-mock/mp/Region/ChangeCityLevel',
    method: 'post',
    response: ({ query, body }) => {
      const { id, cityLevel } = body;

      if (!id) {
        return {
          success: false,
          err: '参数错误'
        };
      }

      return {
        success: true,
        err: ''
      };
    }
  }
] as MockMethod[];