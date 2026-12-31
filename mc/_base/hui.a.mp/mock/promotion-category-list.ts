import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/page/promotion-category/init',
    method: 'post',
    response: ({ query, body }) => {
      const { path, params } = body;
      
      // 根据路径和参数返回相应的初始化数据
      const usedForType = params.usedForType || (path.includes('Activity') ? 'Activity' : 'Promotion');
      const its = usedForType === 'Activity' ? '1' : '2';
      const typeString = usedForType === 'Activity' ? '活动' : '优惠';
      const categoryTitle = usedForType === 'Activity' ? '首页标题' : '分类名称';

      return {
        success: true,
        data: {
          title: typeString + '分类列表',
          parentMenuName: typeString + '分类管理',
          parentMenuUrl: `/a/hui/Promotion/PromotionCategoryList?mallID=${params.mallID || 0}&__its=${its}`,
          mallID: params.mallID || 0,
          mallName: params.mallName || '',
          usedForType: usedForType,
          its: its,
          typeString: typeString,
          categoryTitle: categoryTitle,
          hasPermission: true, // 假设有权限
          hasModifyPower: true, // 假设有修改图片尺寸权限
          hasActivityMerchantCreation: true, // 假设有活动商户创建权限
          hasMerchantReview: true, // 假设有商户活动审核权限
          environmentVersion: '',
          siteDomainRes: '//res.mallcoo.net',
          siteDomainMP: '//mp.mallcoo.net',
          siteDomainPMSN: '//pmsn.mallcoo.net',
          siteDomainLogin: '//passport.mallcoo.net',
          siteDomainCurrent: '//mp.mallcoo.net',
          siteDomainMPAuth: '//mpauth.mallcoo.net',
          siteDomainCardVoucherMP: '//cardvoucher.mallcoo.net',
          siteAPIHome: '//apihome.mallcoo.net',
          currentPagesUrl: window.location.href,
          mgroupID: params.groupID || 0,
          shopID: 0,
          siteAppletsUrl: '//applets.mallcoo.net',
          siteHomeUrl: '//home.mallcoo.net',
          siteUserCenterUrl: '//usercenter.mallcoo.net',
          siteHuiUrl: '//hui.mallcoo.net',
          appID: 5,
          uploadBasePath: '/upload',
          videoFilePath: '/video',
          dynamicImagePath: '//img.mallcoo.net',
          imgFolder: '/images',
          defaultSrc: '/default.png',
          siteDomainClientUserMP: '//clientuser.mallcoo.net',
          version: Math.random(),
          isMall: true,
          isIndex: false
        }
      };
    }
  },
  {
    url: '/api/promotion/category/tree',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, usedForType } = body;
      
      // 模拟树形结构数据
      const mockTreeData = {
        id: "-1",
        text: usedForType === 'Activity' ? "活动分类" : "优惠分类",
        icon: "root",
        children: [
          {
            id: "1",
            text: "一级分类1",
            icon: "onetree",
            children: [
              {
                id: "11",
                text: "二级分类1-1",
                icon: "twotree",
                children: []
              },
              {
                id: "12",
                text: "二级分类1-2",
                icon: "twotree",
                children: []
              }
            ]
          },
          {
            id: "2",
            text: "一级分类2",
            icon: "onetree",
            children: [
              {
                id: "21",
                text: "二级分类2-1",
                icon: "twotree",
                children: []
              }
            ]
          }
        ]
      };

      return {
        success: true,
        err: "",
        data: [mockTreeData]
      };
    }
  },
  {
    url: '/api/promotion/category/detail',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;
      
      // 模拟分类详情数据
      const mockDetail = {
        ID: parseInt(id),
        Name: "分类名称",
        ParentID: -1,
        MallID: 1,
        NotShowInList: false,
        PromotionDisplayStyle: 1,
        TypeIcon: "",
        Photo: "",
        CalendarBGImg: "",
        Level: 1,
        Rank: 1,
        PhotoWidth: 300,
        PhotoHeight: 200,
        MidPhotoForListWidth: 150,
        MidPhotoForListHeight: 100,
        SendTimeType: 0,
        PreDays: "",
        PreTime: "",
        PreHours: 24,
        IsLookBackShow: true,
        IsNotShowInHome: false,
        IsSupportMerchantCreation: false,
        IsOpenMerchantReview: false,
        IsAntiBrushing: false,
        IsSupportBilling: false,
        GoodsClassifyNo: "",
        GoodsNo: 0,
        GoodsName: "",
        GoodsRate: 0,
        NormsName: "",
        Unit: ""
      };

      return {
        success: true,
        data: mockDetail
      };
    }
  },
  {
    url: '/api/promotion/category/save',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        err: ""
      };
    }
  },
  {
    url: '/api/promotion/category/delete',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        err: ""
      };
    }
  }
] as MockMethod[];