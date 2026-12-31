//index.js
import jumpUtil from '../../utils/jump';
//获取应用实例
import config from '../../utils/config'
import { getConfigUrl } from '../../utils/util'
import { addDistinctIdToUrl } from "../../utils/sensors/sensors"

Page({
  // 分享页面
  onShareAppMessage() {
    const data = this.data.sharingData || {};
    console.log("onShareAppMessage", data)
    return ({
      title: data.storeName || config.shareTitle || 'Ai室内导航',
      path: data.storeId ? getConfigUrl(`/aibee-vr/pages/guide/subview`, {
        store_id: data.storeId
      }) : getConfigUrl(config.sharePath || '/aibee-vr/pages/guide/subview'),
      imageUrl: data.image || config.shareImageUrl,
      success: function (res) {
        wx.showToast({
          title: '分享成功'
        });
      },
      fail: function (res) {
        wx.showToast({
          title: '分享失败'
        });
      }
    })
  },
  data: {
    webviewSrc: '',
  },
  handlePostMessage(e) {
    const lastSharingMessage = e.detail.data.filter(item => item.type === "sharing").slice(-1)[0]
    this.data.sharingData = lastSharingMessage ? lastSharingMessage.data : {}
    console.log("handlePostMessage", e.detail.data, this.data.sharingData)
  },
  getQueryParam(scene, key) {
    const reg = new RegExp('(^|&)' + key + '=([^&]*)(&|$)', 'i');
    const r = scene.match(reg);
    if (r != null) {
      return decodeURI(r[2]);
    }
    return '';
  },
  onLoad(query) {
    let scene = query.scene;
    let store_id = query.store_id
    let {
      project_id, // 项目ID
      group = '', // 后端导航场地所在的组 @ycao
    } = query;
    
    if (project_id) {
      config.project_id = project_id;
    }
    // 导航
    // 保持屏幕常量
    wx.setKeepScreenOn({
      keepScreenOn: true
    });
    // 获取场景值
    jumpUtil.getJumpInfo({
      project_id: project_id || group || config.project_id,
      qid: this.getQueryParam(decodeURIComponent(scene), 'qid') || ''
    })
      .then((res) => {
        const version = wx.getAccountInfoSync();
        const env = version.miniProgram.envVersion !== 'release' ? 'test' : 'prod'
        
        // 构建追踪参数 - 排除已知的基础参数
        const excludeParams = ['scene', 'store_id', 'project_id', 'group'];
        const trackingParams = Object.entries(query)
          .filter(([key, value]) => value && !excludeParams.includes(key))
          .map(([key, value]) => `${key}=${value}`)
          .join('&');
        const trackingSuffix = trackingParams ? `&${trackingParams}` : '';
        
        this.setData({
          webviewSrc: addDistinctIdToUrl(`${res.guide.h5_url_nav_list}?place_id=${res.place_id}&location_sharing_path=${encodeURIComponent("/aibee-vr/pages/location-sharing/index")}&vr_navigation_path=${encodeURIComponent("/aibee-vr/pages/map/index")}&sensor_source=${res.guide.sensor_source}&store_id=${store_id}&vr_h5_path=${encodeURIComponent(res.h5_url)}&env=${env}${trackingSuffix}`),
        })
      })
  },
})
