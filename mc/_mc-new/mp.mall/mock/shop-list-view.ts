import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Shop/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 20, mallID, keyword, status, shopType, commercialTypeID, floorID, blockID, doorNo, shopCode, shelfOffStatus = 0, opStatus = 0 } = body;

      // 模拟商户数据
      const mockData = [
        {
          ID: 1001,
          Name: '星巴克咖啡',
          SecondaryName: 'Starbucks',
          PinYin: 'xingbake',
          CommercialTypeID: 1,
          SubCommercialTypeID: 1,
          CommercialTypeName: '餐饮',
          Logo: 'https://i0.mallcoo.net/n/1/10296/1001_logo.jpg',
          LogoUrl: 'https://i0.mallcoo.net/n/1/10296/1001_logo.jpg',
          Photo: 'https://i0.mallcoo.net/n/1/10296/1001_photo.jpg',
          PhotoUrl: 'https://i0.mallcoo.net/n/1/10296/1001_photo.jpg',
          Desc: '全球最大的咖啡连锁店',
          TelphoneList: ['400-888-8888'],
          Status: 1,
          ShelfOff: false,
          Rank: 100,
          PraiseSum: 50,
          CommentCount: 20,
          UpdateTime: '2024-01-15 10:30:00',
          Updator: 'admin',
          MallID: mallID || 10296,
          ShopFloorList: [
            { FloorID: 1, FloorName: '一楼', DoorNo: 'A101' }
          ],
          FloorUrl: '/a/floor/MallFP/FloorPlan/?mallID=' + (mallID || 10296) + '&floorID=1',
          InfoStatus: '完整'
        },
        {
          ID: 1002,
          Name: '优衣库',
          SecondaryName: 'UNIQLO',
          PinYin: 'yiyiku',
          CommercialTypeID: 2,
          SubCommercialTypeID: 2,
          CommercialTypeName: '服装',
          Logo: 'https://i0.mallcoo.net/n/1/10296/1002_logo.jpg',
          LogoUrl: 'https://i0.mallcoo.net/n/1/10296/1002_logo.jpg',
          Photo: 'https://i0.mallcoo.net/n/1/10296/1002_photo.jpg',
          PhotoUrl: 'https://i0.mallcoo.net/n/1/10296/1002_photo.jpg',
          Desc: '',
          TelphoneList: [],
          Status: 1,
          ShelfOff: true,
          Rank: 90,
          PraiseSum: 30,
          CommentCount: 10,
          UpdateTime: '2024-01-14 15:20:00',
          Updator: 'admin',
          MallID: mallID || 10296,
          ShopFloorList: [
            { FloorID: 2, FloorName: '二楼', DoorNo: 'B201' }
          ],
          FloorUrl: '/a/floor/MallFP/FloorPlan/?mallID=' + (mallID || 10296) + '&floorID=2',
          InfoStatus: '缺失'
        },
        {
          ID: 1003,
          Name: '海底捞火锅',
          SecondaryName: 'Haidilao',
          PinYin: '',
          CommercialTypeID: 0,
          SubCommercialTypeID: 0,
          CommercialTypeName: '餐饮',
          Logo: '',
          LogoUrl: '',
          Photo: 'https://i0.mallcoo.net/n/1/10296/1003_photo.jpg',
          PhotoUrl: 'https://i0.mallcoo.net/n/1/10296/1003_photo.jpg',
          Desc: '',
          TelphoneList: [],
          Status: 0,
          ShelfOff: false,
          Rank: 80,
          PraiseSum: 100,
          CommentCount: 50,
          UpdateTime: '2024-01-13 09:00:00',
          Updator: 'admin',
          MallID: mallID || 10296,
          ShopFloorList: [],
          FloorUrl: '/a/floor/MallFP/FloorPlan/?mallID=' + (mallID || 10296),
          InfoStatus: '缺失'
        }
      ];

      // 模拟过滤
      let filteredData = mockData;
      if (keyword) {
        filteredData = filteredData.filter(item =>
          item.Name.includes(keyword) ||
          item.SecondaryName.includes(keyword) ||
          String(item.ID).includes(keyword)
        );
      }
      if (status) {
        filteredData = filteredData.filter(item => item.Status === parseInt(status));
      }

      return {
        m: 1,
        e: '',
        d: {
          data: filteredData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
          pager: '<div class="paginationGroup"><button class="btn default">1</button></div>',
          SortFiled: 'Rank',
          SortDirection: 'desc'
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/ListInit',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;

      // 模拟楼层数据
      const floorList = [
        { ID: 1, Name: '一楼' },
        { ID: 2, Name: '二楼' },
        { ID: 3, Name: '三楼' },
        { ID: 4, Name: '四楼' }
      ];

      // 模拟街区数据
      const blockList = [
        { ID: 1, Name: 'A区' },
        { ID: 2, Name: 'B区' },
        { ID: 3, Name: 'C区' }
      ];

      return {
        m: 1,
        e: '',
        d: {
          floorList: floorList,
          blockList: blockList,
          mallcategorylist: []
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/UpdateShopStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { mallid, shopid, status } = body;
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/UpdateShopShelfOff',
    method: 'post',
    response: ({ query, body }) => {
      const { mallid, shopid, shelfOff } = body;
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/ChangeStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/ChangeRank',
    method: 'post',
    response: ({ query, body }) => {
      const { id, rank } = body;
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/FrozenShop',
    method: 'post',
    response: ({ query, body }) => {
      const { mallid, sid, status } = body;
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/EditV2Init',
    method: 'get',
    response: ({ query }) => {
      const { mallID, shopID } = query;

      const shop = {
        ID: shopID || 0,
        Name: shopID > 0 ? '星巴克咖啡' : '',
        SecondaryName: '',
        PinYin: '',
        ShopCode: '',
        MainID: '',
        BlockID: 0,
        BlockName: '',
        Address: '',
        SearchNum: '',
        Desc: '',
        CommercialTypeID: 0,
        CommercialTypeName: '',
        SubCommercialTypeID: 0,
        SubCommercialTypeName: '',
        ShopType: 1,
        ShopMode: 1,
        ShopLeaseType: 1,
        OpStatus: '',
        BusinessHours: '',
        Area: 0,
        Logo: '',
        Photo: '',
        PerCost: 0,
        Rank: 0,
        PraiseSum: 0,
        TagList: '',
        Corner: '',
        ConerColor: '',
        PromotionEndTime: '',
        PromotionInfo: '',
        TelphoneList: []
      };

      const shopFloorString = shopID > 0 ? '一楼,A101;二楼,B201' : '';

      const level1Categories = [
        { Code: 1, Name: '餐饮' },
        { Code: 2, Name: '服装' },
        { Code: 3, Name: '休闲娱乐' }
      ];

      const level2Categories = [
        { Code: 101, Name: '咖啡厅' },
        { Code: 102, Name: '快餐' },
        { Code: 201, Name: '男装' },
        { Code: 202, Name: '女装' }
      ];

      return {
        m: 1,
        e: '',
        d: {
          title: shopID > 0 ? '编辑商户' : '新增商户',
          shop: shop,
          mall: {
            ID: mallID || 10296,
            BlockList: [
              { ID: 1, Name: 'A区' },
              { ID: 2, Name: 'B区' }
            ]
          },
          shopConfig: {
            PasswordForVerify: '',
            IsComment: true
          },
          isMallMap: false,
          isHaveBlock: true,
          shopFloorString: shopFloorString,
          defaultLogoSrc: 'https://i0.mallcoo.net/n/1/10296/default.jpg',
          defaultPhotoSrc: 'https://i0.mallcoo.net/n/1/10296/default_photo.jpg',
          bonusRuleUrl: 'https://user.mallcoo.cn/Member/MBonusRuleList?mallID=' + (mallID || 10296) + '&groupID=1',
          PMSNUrl: 'https://pmsn.mallcoo.cn/',
          level1Categories: level1Categories,
          level2Categories: level2Categories
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/DoEdit',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/UpdateShopConfigStatus',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        mess: '同步成功'
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/CubeShopUpdate',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 20 } = body;

      const mockCubeData = [
        { ID: 1, CubeID: 'C001', PosID: 'P001', ShopName: '星巴克' },
        { ID: 2, CubeID: 'C002', PosID: 'P002', ShopName: '优衣库' }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockCubeData,
          totalCount: mockCubeData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/CubeShopDoUpdate',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/CubeShopDelete',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/AddMallCMSUsers',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        err: ''
      };
    }
  }
] as MockMethod[];