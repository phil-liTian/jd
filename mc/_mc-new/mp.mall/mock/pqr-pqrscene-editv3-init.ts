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

// 模拟小程序数据
const mockWeAppData = [
  { AppID: 'wx123456789', Name: '示例小程序A', Version: '1.0.0' },
  { AppID: 'wx987654321', Name: '示例小程序B', Version: '1.2.0' },
];

// 模拟场景数据(编辑模式)
const mockSceneEdit = {
  ID: '59004df5697ef7c614777d48',
  Scene: '五一促销活动',
  BusinessType: 4,
  ReplyTitle: '五一欢乐购',
  ReplyContent: '活动期间全场商品五折起，快来抢购吧！',
  ReplyPhoto: '/upload/2024/05/reply_photo.jpg',
  URL: 'https://example.com/activity',
  Remarks: '这是五一劳动节的促销活动',
  LocationList: ['一楼中庭', '二号门入口', '美食广场'],
  ShopIDList: [1001, 1002, 1003],
  ActivityID: 12345,
  ActivityName: '五一欢乐购',
  ActivityStartTime: '2024-05-01T00:00:00',
  ActivityEndTime: '2024-05-07T23:59:59',
  ActivityType: 2,
  ReplyType: 1,
  ArticleRefID: '',
  OpenModeType: 0,
  WeAppID: '',
  WeAppType: 0,
  SysfunctionResID: '',
  QrCodeStatus: 0,
};

// 模拟场景数据(新增模式)
const mockSceneNew = {
  ID: '',
  Scene: '',
  BusinessType: 0,
  ReplyTitle: '',
  ReplyContent: '',
  ReplyPhoto: '',
  URL: '',
  Remarks: '',
  LocationList: [],
  ShopIDList: [],
  ActivityID: null,
  ActivityName: '',
  ActivityStartTime: '',
  ActivityEndTime: '',
  ActivityType: null,
  ReplyType: 1,
  ArticleRefID: '',
  OpenModeType: 0,
  WeAppID: '',
  WeAppType: 0,
  SysfunctionResID: '',
  QrCodeStatus: 0,
};

export default [
  {
    url: '/api-mock/mp/PQRCode/PQRSceneEditV3Init',
    method: 'get',
    response: ({ query }) => {
      const { mallID = 10001, _its = 0, sceneId, activityId, activityName, activityEndTime, activityStartTime, activityType } = query;

      const isNewScene = !sceneId;
      const bussinessType = parseInt(_its) || 0;

      // 根据场景决定使用编辑数据还是新增数据
      let model = isNewScene ? { ...mockSceneNew } : { ...mockSceneEdit };

      // 如果是从业务跳转过来的新增
      if (isNewScene && activityId) {
        model.ActivityID = parseInt(activityId);
        model.ActivityName = activityName || '';
        model.ActivityStartTime = activityStartTime || '';
        model.ActivityEndTime = activityEndTime || '';
        model.ActivityType = activityType ? parseInt(activityType) : null;
        model.BusinessType = bussinessType;
      }

      const showShop = bussinessType === 4 || (model.BusinessType === 4);

      // 判断是否显示跳转链接和备注
      let showTiaoZhuanLianJieAndBeizhu = false;
      if (isNewScene) {
        showTiaoZhuanLianJieAndBeizhu = bussinessType !== 1 && !activityId;
      } else {
        showTiaoZhuanLianJieAndBeizhu = model.BusinessType !== 1 && !model.ActivityID;
      }

      // 处理活动时间格式
      let formattedStartTime = '';
      let formattedEndTime = '';
      if (model.ActivityStartTime && model.ActivityEndTime) {
        if (isNewScene) {
          formattedStartTime = model.ActivityStartTime;
          formattedEndTime = model.ActivityEndTime;
        } else {
          // 模拟转换为本地时间
          const start = new Date(model.ActivityStartTime);
          const end = new Date(model.ActivityEndTime);
          formattedStartTime = start.toLocaleString('zh-CN', {
            year: 'numeric', month: '2-digit', day: '2-digit',
            hour: '2-digit', minute: '2-digit',
            hour12: false
          }).replace(/\//g, '-');
          formattedEndTime = end.toLocaleString('zh-CN', {
            year: 'numeric', month: '2-digit', day: '2-digit',
            hour: '2-digit', minute: '2-digit',
            hour12: false
          }).replace(/\//g, '-');
        }
      }

      // 序列化JSON
      const shopIdJson = JSON.stringify(model.ShopIDList || []);
      const locationListJson = JSON.stringify(isNewScene ? [] : [
        { ID: 1, Location: '一楼中庭', Version: 1 },
        { ID: 2, Location: '二号门入口', Version: 1 },
        { ID: 3, Location: '美食广场', Version: 1 },
      ]);

      // 处理封面图片
      const dynamicDefaultSrc = 'https://i0.mallcoo.net/public/cms/mp/img/nopic.png';
      const replyPhotoSrc = model.ReplyPhoto ? `https://i0.mallcoo.net${model.ReplyPhoto}` : dynamicDefaultSrc;

      // 设置页面标题
      const title = isNewScene ? '新增二维码' : '编辑二维码';

      return {
        m: 1,
        e: '',
        d: {
          title,
          MallID: parseInt(mallID),
          MallName: '测试项目',
          BussinessType: parseInt(bussinessType),
          model: {
            ID: model.ID,
            Scene: model.Scene,
            BusinessType: model.BusinessType,
            ReplyTitle: model.ReplyTitle,
            ReplyContent: model.ReplyContent,
            ReplyPhoto: model.ReplyPhoto,
            ReplyPhotoSrc: replyPhotoSrc,
            URL: model.URL,
            Remarks: model.Remarks,
            ActivityID: model.ActivityID,
            ActivityName: model.ActivityName,
            ActivityStartTime: model.ActivityStartTime,
            ActivityEndTime: model.ActivityEndTime,
            ActivityType: model.ActivityType,
            ReplyType: model.ReplyType,
            ArticleRefID: model.ArticleRefID,
            OpenModeType: model.OpenModeType,
            WeAppID: model.WeAppID,
            WeAppType: model.WeAppType,
            SysfunctionResID: model.SysfunctionResID,
            QrCodeStatus: model.QrCodeStatus,
          },
          isNewScene,
          ShowShop: showShop,
          ShowTiaoZhuanLianJieAndBeizhu: showTiaoZhuanLianJieAndBeizhu,
          PQRBusinessTypeDict: pqrBusinessTypeDict,
          ShopIDJson: shopIdJson,
          locationListJson,
          ActivityStartTime: formattedStartTime,
          ActivityEndTime: formattedEndTime,
          DynamicDefaultSrc: dynamicDefaultSrc,
          SiteDomain_CMS_XMB: 'https://cms-xmb.mallcoo.cn/',
          SiteDomain_Current: 'https://mp.mallcoo.cn/',
          SiteDomain_Lottery: 'https://lottery.mallcoo.cn/',
          SiteDomain_Incentive: 'https://incentive.mallcoo.cn/',
          WeAppData: mockWeAppData,
          locations: isNewScene ? [] : [
            { ID: 1, Location: '一楼中庭', Version: 1 },
            { ID: 2, Location: '二号门入口', Version: 1 },
            { ID: 3, Location: '美食广场', Version: 1 },
          ],
        },
      };
    },
  },
] as MockMethod[];