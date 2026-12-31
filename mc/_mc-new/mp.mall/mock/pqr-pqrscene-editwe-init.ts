import { MockMethod } from 'vite-plugin-mock';

// 二维码业务类型字典
const businessTypeDict = [
  { key: 0, value: '全部' },
  { key: 1, value: '停车场' },
  { key: 2, value: '团购' },
  { key: 3, value: '活动' },
  { key: 4, value: '店铺' },
  { key: 5, value: '营销' },
  { key: 6, value: '地推人员' },
  { key: 7, value: '海报' },
];

// 模拟小程序列表
const weAppData = [
  { appID: 'wx1234567890abcdef', name: '测试小程序A' },
  { appID: 'wxabcdef1234567890', name: '测试小程序B' },
  { appID: 'wx9876543210fedcba', name: '测试小程序C' },
];

// 模拟位置列表
const mockLocations = [
  { id: 1, location: '项目正门入口', version: 'v1' },
  { id: 2, location: '一楼服务台', version: 'v1' },
  { id: 3, location: '二楼扶梯旁', version: 'v1' },
];

// 模板消息参数
const templateParamList = [
  { name: '消息头部', key: 'first', value: '您有一条新消息', color: '#173177' },
  { name: '关键词1', key: 'keyword1', value: '测试数据1', color: '#173177' },
  { name: '关键词2', key: 'keyword2', value: '测试数据2', color: '#173177' },
  { name: '关键词3', key: 'keyword3', value: '测试数据3', color: '#173177' },
  { name: '消息尾部', key: 'remark', value: '感谢您的使用', color: '#173177' },
];

// 模板消息
const templateMessage = {
  title: '模版消息标题',
  demo: '这是一条示例模板消息\n内容1：测试内容\n内容2：测试内容',
  templateId: 'TM00001',
  pqrTemplateParamList: templateParamList,
};

export default [
  // PQRSceneEditWe 接口
  {
    url: '/api1/mp/PQRCode/PQRSceneEditWe',
    method: 'get',
    response: ({ query }) => {
      const id = query.id || '';
      const mallId = query.mallID || '0';
      const bussinessType = query.businessType ? parseInt(query.businessType) : 0;
      const activityId = query.activityId ? parseInt(query.activityId) : null;

      // 判断是新增还是编辑
      const isNew = !id || id === '';

      // 是否显示店铺选择
      const showShop = bussinessType === 4;

      // 是否显示跳转链接和备注
      const showTiaoZhuanLianJieAndBeizhu = (isNew && bussinessType !== 1 && !activityId) || (!isNew && bussinessType !== 1 && !activityId);

      // 根据isNew返回不同的数据
      if (isNew) {
        return {
          m: 1,
          e: '',
          d: {
            // 页面标题
            title: '新增二维码',
            // 是否新增
            isNew: true,
            // 业务类型
            bussinessType: bussinessType,
            // 是否显示店铺
            showShop: showShop,
            // 是否显示跳转链接和备注
            showTiaoZhuanLianJieAndBeizhu: showTiaoZhuanLianJieAndBeizhu,
            // 是否是地推人员
            isGroundStaff: bussinessType === 6,
            // 业务类型字典
            businessTypeDict: businessTypeDict,
            // 小程序列表
            weAppData: weAppData,
            // 默认选中的小程序ID
            weAppID: '',
            // 默认图片路径
            defaultSrc: '//i0.mallcoo.net/i/mall/default.png',
            // 消息内容图片URL
            messageContentImgUrl: '//i0.mallcoo.net/i/mall/default.png',
            // 模板ID
            templateId: '',
            // 位置列表JSON
            locationListJson: JSON.stringify(mockLocations),
            // 商城ID
            mallID: mallId,
            // 商城名称
            mallName: '测试商城',
            // 模型数据
            model: {
              id: '',
              scene: '',
              businessType: bussinessType || 0,
              openModeType: 0,
              appletMsgType: 1,
              activityId: activityId,
              activityStartTime: '',
              activityEndTime: '',
              activityType: null,
              activityName: '',
              articleRefID: '',
              sysfunctionResID: null,
              weAppType: null,
              weAppID: '',
              url: '',
              messageContent: null,
            },
          },
        };
      } else {
        // 编辑模式
        return {
          m: 1,
          e: '',
          d: {
            // 页面标题
            title: '编辑二维码',
            // 是否新增
            isNew: false,
            // 业务类型
            bussinessType: bussinessType || 4,
            // 是否显示店铺
            showShop: showShop,
            // 是否显示跳转链接和备注
            showTiaoZhuanLianJieAndBeizhu: showTiaoZhuanLianJieAndBeizhu,
            // 是否是地推人员
            isGroundStaff: bussinessType === 6,
            // 业务类型字典
            businessTypeDict: businessTypeDict,
            // 小程序列表
            weAppData: weAppData,
            // 默认选中的小程序ID
            weAppID: weAppData[0]?.appID || '',
            // 默认图片路径
            defaultSrc: '//i0.mallcoo.net/i/mall/default.png',
            // 消息内容图片URL
            messageContentImgUrl: '//i0.mallcoo.net/i/mall/pqr-demo.jpg',
            // 模板ID
            templateId: 'TM00001',
            // 位置列表JSON
            locationListJson: JSON.stringify(mockLocations),
            // 商城ID
            mallID: mallId,
            // 商城名称
            mallName: '测试商城',
            // 模型数据
            model: {
              id: id,
              scene: '测试场景名称',
              businessType: bussinessType || 4,
              openModeType: 0,
              appletMsgType: 1,
              activityId: activityId,
              activityStartTime: '2026-01-01',
              activityEndTime: '2026-12-31',
              activityType: null,
              activityName: '',
              articleRefID: 'article123',
              sysfunctionResID: null,
              weAppType: null,
              weAppID: weAppData[0]?.appID || '',
              url: '/pages/index/index',
              messageContent: {
                title: '小程序卡片标题',
                imgUrl: '/i/pqr/card.jpg',
                content: '小程序卡片内容',
              },
              // 模板消息
              templateMessage: templateMessage,
            },
          },
        };
      }
    },
  },

  {
    url: '/api-mock/mp/PQRCode/PQRSceneEditWeInit',
    method: 'get',
    response: ({ query }) => {
      const id = query.id || '';
      const mallId = query.mallID || '0';
      const bussinessType = query.bussinessType ? parseInt(query.bussinessType) : 0;
      const activityId = query.activityId ? parseInt(query.activityId) : null;

      // 判断是新增还是编辑
      const isNew = !id || id === '';

      // 是否显示店铺选择
      const showShop = bussinessType === 4;

      // 是否显示跳转链接和备注
      const showTiaoZhuanLianJieAndBeizhu = (isNew && bussinessType !== 1 && !activityId) || (!isNew && bussinessType !== 1 && !activityId);

      // 根据isNew返回不同的数据
      if (isNew) {
        return {
          m: 1,
          e: '',
          d: {
            // 页面标题
            title: '新增二维码',
            // 是否新增
            isNew: true,
            // 业务类型
            bussinessType: bussinessType,
            // 是否显示店铺
            showShop: showShop,
            // 是否显示跳转链接和备注
            showTiaoZhuanLianJieAndBeizhu: showTiaoZhuanLianJieAndBeizhu,
            // 是否是地推人员
            isGroundStaff: bussinessType === 6,
            // 业务类型字典
            businessTypeDict: businessTypeDict,
            // 小程序列表
            weAppData: weAppData,
            // 默认选中的小程序ID
            weAppID: '',
            // 默认图片路径
            defaultSrc: '//i0.mallcoo.net/i/mall/default.png',
            // 消息内容图片URL
            messageContentImgUrl: '//i0.mallcoo.net/i/mall/default.png',
            // 模板ID
            templateId: '',
            // 位置列表JSON
            locationListJson: JSON.stringify(mockLocations),
            // 商城ID
            mallID: mallId,
            // 商城名称
            mallName: '测试商城',
            // 模型数据
            model: {
              id: '',
              scene: '',
              businessType: bussinessType || 0,
              openModeType: 0,
              appletMsgType: 1,
              activityId: activityId,
              activityStartTime: '',
              activityEndTime: '',
              activityType: null,
              activityName: '',
              articleRefID: '',
              sysfunctionResID: null,
              weAppType: null,
              weAppID: '',
              url: '',
              messageContent: null,
            },
          },
        };
      } else {
        // 编辑模式
        return {
          m: 1,
          e: '',
          d: {
            // 页面标题
            title: '编辑二维码',
            // 是否新增
            isNew: false,
            // 业务类型
            bussinessType: bussinessType || 4,
            // 是否显示店铺
            showShop: showShop,
            // 是否显示跳转链接和备注
            showTiaoZhuanLianJieAndBeizhu: showTiaoZhuanLianJieAndBeizhu,
            // 是否是地推人员
            isGroundStaff: bussinessType === 6,
            // 业务类型字典
            businessTypeDict: businessTypeDict,
            // 小程序列表
            weAppData: weAppData,
            // 默认选中的小程序ID
            weAppID: weAppData[0]?.appID || '',
            // 默认图片路径
            defaultSrc: '//i0.mallcoo.net/i/mall/default.png',
            // 消息内容图片URL
            messageContentImgUrl: '//i0.mallcoo.net/i/mall/pqr-demo.jpg',
            // 模板ID
            templateId: 'TM00001',
            // 位置列表JSON
            locationListJson: JSON.stringify(mockLocations),
            // 商城ID
            mallID: mallId,
            // 商城名称
            mallName: '测试商城',
            // 模型数据
            model: {
              id: id,
              scene: '测试场景名称',
              businessType: bussinessType || 4,
              openModeType: 0,
              appletMsgType: 1,
              activityId: activityId,
              activityStartTime: '2026-01-01',
              activityEndTime: '2026-12-31',
              activityType: null,
              activityName: '',
              articleRefID: 'article123',
              sysfunctionResID: null,
              weAppType: null,
              weAppID: weAppData[0]?.appID || '',
              url: '/pages/index/index',
              messageContent: {
                title: '小程序卡片标题',
                imgUrl: '/i/pqr/card.jpg',
                content: '小程序卡片内容',
              },
              // 模板消息
              templateMessage: templateMessage,
            },
          },
        };
      }
    },
  },

  // 保存二维码场景
  {
    url: '/api-mock/mp/PQRCode/DoSavePQRScene',
    method: 'post',
    response: ({ body }) => {
      const { ID, Scene, BusinessType, MallID } = body;

      // 模拟保存
      if (!Scene) {
        return {
          m: 0,
          e: '场景名称不能为空',
          d: null,
        };
      }

      return {
        m: 1,
        e: '',
        d: {
          id: ID || 'pqr_' + Date.now(),
          scene: Scene,
          businessType: BusinessType,
          mallID: MallID,
          message: '保存成功',
        },
      };
    },
  },

  // 获取模板消息详情
  {
    url: '/api-mock/mp/PQRCode/GetTemplateInfo',
    method: 'get',
    response: ({ query }) => {
      const templateId = query.templateId || '';

      if (!templateId) {
        return {
          m: 0,
          e: '模板ID不能为空',
          d: null,
        };
      }

      return {
        m: 1,
        e: '',
        d: {
          templateMessage: templateMessage,
        },
      };
    },
  },

  // 获取店铺列表
  {
    url: '/api-mock/mp/PQRCode/GetShopList',
    method: 'get',
    response: ({ query }) => {
      const mallID = query.mallID || '0';

      // 模拟店铺数据
      const shopData = [
        {
          Name: '餐饮',
          Shops: [
            { ShopId: 1, ShopName: '肯德基', status: 'normal' },
            { ShopId: 2, ShopName: '麦当劳', status: 'picked' },
            { ShopId: 3, ShopName: '星巴克', status: 'normal' },
          ],
        },
        {
          Name: '服装',
          Shops: [
            { ShopId: 4, ShopName: '优衣库', status: 'normal' },
            { ShopId: 5, ShopName: 'ZARA', status: 'normal' },
          ],
        },
        {
          Name: '娱乐',
          Shops: [
            { ShopId: 6, ShopName: '电影院', status: 'normal' },
            { ShopId: 7, ShopName: '健身房', status: 'normal' },
          ],
        },
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: shopData,
          totalCount: shopData.length,
        },
      };
    },
  },

  // 导出投放点
  {
    url: '/api-mock/mp/PQRCode/ExportLocation',
    method: 'get',
    response: ({ query }) => {
      const pqrId = query.id || '';

      return {
        m: 1,
        e: '',
        d: {
          fileUrl: '/a/pqr/export/location_' + pqrId + '.xlsx',
          fileName: '投放点导出_' + new Date().toLocaleDateString() + '.xlsx',
        },
      };
    },
  },

  // 批量上传投放点
  {
    url: '/api-mock/mp/PQRCode/BatchUploadLocation',
    method: 'post',
    response: ({ body }) => {
      // 模拟批量上传结果
      return {
        m: 1,
        e: '',
        d: {
          successCount: 10,
          failCount: 0,
          locations: mockLocations,
        },
      };
    },
  },

  // 获取投放点列表
  {
    url: '/api-mock/mp/PQRCode/GetLocationList',
    method: 'get',
    response: ({ query }) => {
      const pqrId = query.id || '';

      return {
        m: 1,
        e: '',
        d: {
          data: mockLocations,
          totalCount: mockLocations.length,
        },
      };
    },
  },

  // 添加投放点
  {
    url: '/api-mock/mp/PQRCode/AddLocation',
    method: 'post',
    response: ({ body }) => {
      const { pqrId, locations } = body;

      if (!locations || locations.length === 0) {
        return {
          m: 0,
          e: '投放点不能为空',
          d: null,
        };
      }

      // 模拟添加成功
      const newLocations = locations.map((loc: string, index: number) => ({
        id: Date.now() + index,
        location: loc,
        version: 'v1',
      }));

      return {
        m: 1,
        e: '',
        d: {
          locations: newLocations,
        },
      };
    },
  },

  // 删除投放点
  {
    url: '/api-mock/mp/PQRCode/DeleteLocation',
    method: 'post',
    response: ({ body }) => {
      const { id, pqrId } = body;

      if (!id) {
        return {
          m: 0,
          e: '投放点ID不能为空',
          d: null,
        };
      }

      return {
        m: 1,
        e: '',
        d: {
          id: id,
          message: '删除成功',
        },
      };
    },
  },

  // 上传图片
  {
    url: '/api-mock/mp/PQRCode/UploadImage',
    method: 'post',
    response: () => {
      // 模拟上传成功
      return {
        m: 1,
        e: '',
        d: {
          url: '/i/pqr/uploaded_' + Date.now() + '.jpg',
          fileName: 'uploaded.jpg',
        },
      };
    },
  },
] as MockMethod[];