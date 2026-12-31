import { MockMethod } from 'vite-plugin-mock';

// PQR业务类型字典
const pqrBusinessTypeDict = [
  { key: 1, value: '停车场' },
  { key: 2, value: '海报' },
  { key: 3, value: '活动' },
  { key: 4, value: '商铺' },
  { key: 5, value: '海报(商铺)' },
  { key: 6, value: '地推人员' },
];

// 模拟场景数据
const mockScene = {
  id: '59004df5697ef7c614777d48',
  scene: '五一促销活动',
  businessType: 4,
  replyTitle: '五一欢乐购',
  replyContent: '活动期间全场商品五折起，快来抢购吧！',
  replyPhoto: '',
  url: 'https://example.com/activity',
  remarks: '这是五一劳动节的促销活动',
  locationList: ['一楼中庭', '二号门入口', '美食广场'],
  shopIDList: [1001, 1002, 1003],
  activityId: 12345,
  activityName: '五一欢乐购',
  activityStartTime: '2024-05-01 00:00',
  activityEndTime: '2024-05-07 23:59',
  activityType: 2, // Promotion
};

export default [
  {
    url: '/api-mock/mp/PQR/PQRCode/PQRSceneEditInit',
    method: 'get',
    response: ({ query }) => {
      const { mallID = 10001, _its = 0, sceneId, activityId, activityName, activityEndTime, activityStartTime, activityType } = query;
      
      const isNewScene = !sceneId && activityId;
      const bussinessType = parseInt(_its) || 0;
      
      // 准备模型数据
      let model = { ...mockScene };
      if (isNewScene && activityId) {
        model = {
          id: '',
          scene: '',
          businessType: bussinessType,
          replyTitle: '',
          replyContent: '',
          replyPhoto: '',
          url: '',
          remarks: '',
          locationList: [],
          shopIDList: [],
          activityId: parseInt(activityId),
          activityName: activityName || '',
          activityStartTime: activityStartTime || '',
          activityEndTime: activityEndTime || '',
          activityType: activityType ? parseInt(activityType) : undefined,
        };
      }
      
      const showShop = bussinessType === 4 || (model.businessType === 4);
      
      // 判断是否显示跳转链接和备注
      let showTiaoZhuanLianJieAndBeizhu = false;
      if (isNewScene) {
        showTiaoZhuanLianJieAndBeizhu = bussinessType !== 1 && !activityId;
      } else {
        showTiaoZhuanLianJieAndBeizhu = model.businessType !== 1 && !activityId;
      }
      
      // 处理活动时间格式
      let formattedStartTime = '';
      let formattedEndTime = '';
      if (model.activityStartTime && model.activityEndTime) {
        if (isNewScene) {
          formattedStartTime = model.activityStartTime;
          formattedEndTime = model.activityEndTime;
        } else {
          // 模拟转换为本地时间
          formattedStartTime = model.activityStartTime;
          formattedEndTime = model.activityEndTime;
        }
      }
      
      // 序列化JSON
      const shopIdJson = JSON.stringify(model.shopIDList || []);
      const locationListJson = JSON.stringify(model.locationList || []);
      
      // 设置页面标题
      const title = isNewScene ? '新增二维码' : '编辑二维码';
      
      return {
        m: 1,
        e: '',
        d: {
          title,
          mallID: parseInt(mallID),
          mallName: '测试项目',
          bussinessType: parseInt(bussinessType),
          model: {
            id: model.id,
            scene: model.scene,
            businessType: model.businessType,
            replyTitle: model.replyTitle,
            replyContent: model.replyContent,
            replyPhoto: model.replyPhoto,
            replyPhotoSrc: model.replyPhoto || 'https://i0.mallcoo.net/public/cms/mp/img/nopic.png',
            url: model.url,
            remarks: model.remarks,
            activityId: model.activityId,
            activityName: model.activityName,
            activityStartTime: model.activityStartTime,
            activityEndTime: model.activityEndTime,
            activityType: model.activityType,
          },
          isNewScene,
          showShop,
          showTiaoZhuanLianJieAndBeizhu,
          pqrBusinessTypeDict,
          shopIdJson,
          locationListJson,
          activityStartTime: formattedStartTime,
          activityEndTime: formattedEndTime,
          DynamicDefaultSrc: 'https://i0.mallcoo.net/public/cms/mp/img/nopic.png',
          SiteDomain_CMS_XMB: 'https://cms-xmb.mallcoo.cn/',
          SiteDomain_Current: 'https://mp.mallcoo.cn/',
          SiteDomain_Lottery: 'https://lottery.mallcoo.cn/',
          weAppData: [],
        },
      };
    },
  },
] as MockMethod[];