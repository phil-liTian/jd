import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import { getNJGHMuralSpaceConfig } from '../../../../extra/apis/customv3'

// 写死的静态资源 URL（接口不返回，前端固定）
const IMAGE2 = 'https://i1-t.mallcoo.cn/sp_mall/8ec6oa14-4e4c-4b8e-ac66-278588596016.png'
const BOTTOM_BG = 'https://i1-t.mallcoo.cn/sp_mall/8fcbo92f-0b69-4977-a419-e6438362d83a.png'
const TEXT_COLOR = 'rgb(240, 239, 233)'

Page(master.build({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    headTitle: '',
    displayType: 2,
    richTextContent: '',
    muralData: [],
    // 接口请求成功后才渲染页面内容，无兜底数据
    loaded: false,
  },

  onLoad (options) {
    // Id 通过页面带参带入
    const id = options && options.Id ? options.Id : ''
    this.loadMuralSpaceConfig(id)
  },

  /**
   * 加载壁画空间配置，对接 /NJGH/GetMuralSpaceConfig
   * 入参 Id 通过页面带参带入
   * 返回结构：data.name 头部标题；data.displayType 展示类型（1 富文本 / 2 图文列表）
   * displayType=1 时展示 data.richTextContent；displayType=2 时展示 data.imageItems
   * imageUrl 为相对路径，需 formatImgUrl 格式化；image2/bottomBg/textColor 前端写死
   */
  loadMuralSpaceConfig (id) {
    getNJGHMuralSpaceConfig({ Id: id })
      .then(res => {
        // 接口返回完整结构 {m,e,d:{bizCode,msg,data:{...}}}，业务数据在 res.d.data
        const data = (res && res.d && res.d.data) || {}
        const items = Array.isArray(data.imageItems) ? data.imageItems : []
        const muralData = items.map((item, index) => ({
          id: index + 1,
          image1: common.formatImgUrl(item.imageUrl, null, null, 1, 100, '_raw'),
          image2: IMAGE2,
          bottomBg: BOTTOM_BG,
          title: item.title || '',
          desc: item.subtitle || '',
          textColor: TEXT_COLOR,
        }))
        this.setData({
          headTitle: data.name || '',
          displayType: data.displayType || 2,
          richTextContent: data.richTextContent || '',
          muralData,
          loaded: true,
        })
      })
      .catch(err => {
        console.error('[mural-space] loadMuralSpaceConfig error', err)
      })
  },
}))