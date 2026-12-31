import master from '../../../../utils/app/master'
import { getNJGHAudioGuideDetail } from '../../../../extra/apis/customv3'

// 静态资源 URL（设计稿导出，750 画布 1px = 1rpx）
const ASSETS = {
  // 语言切换胶囊背景
  langPillBg: 'https://i1.mallcoo.cn/sp_mall/8ddc06fc-1ad1-4606-a927-ff8dcb91a878.png',
  // 语言切换胶囊内小箭头
  langIcon: 'https://i1.mallcoo.cn/sp_mall/85d70686-97b5-4d2c-a756-3a17a72d4b9d.png',
  // 语言下拉面板底层背景图（含 English 层）
  dropdownBgBottom: 'https://i1.mallcoo.cn/sp_mall/83de0d84-b43b-4796-8c9e-de86d4b2b736.png',
  // 语言下拉面板顶层背景图（含头部箭头/Language/中文层）
  dropdownBgTop: 'https://i1.mallcoo.cn/sp_mall/83d90b68-ef3e-460b-ba8f-61b9d1bef425.png',
  // 下拉面板头部箭头
  dropdownIcon: 'https://i1.mallcoo.cn/sp_mall/8ddc088d-38c5-4b7d-ac96-4b5d5651f83c.png',
}

Page(master.build({
  data: {
    // 状态栏 + 导航栏高度（px），与同包其他页面保持一致
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    langPillBg: ASSETS.langPillBg,
    langIcon: ASSETS.langIcon,
    dropdownBgBottom: ASSETS.dropdownBgBottom,
    dropdownBgTop: ASSETS.dropdownBgTop,
    dropdownIcon: ASSETS.dropdownIcon,
    // 当前讲解语言：zh 中文 / en 英文
    lang: 'zh',
    // 语言下拉面板显隐
    showLangDropdown: false,
    // 中英双语讲解内容：richTextContent 富文本、videoId/feedId/feedToken 视频号视频
    zh: {},
    en: {},
    // 接口请求成功后才渲染富文本与视频，无兜底数据
    loaded: false,
  },

  onLoad (options) {
    // Id 通过页面带参带入
    const id = options && options.Id ? options.Id : ''
    this.loadAudioGuideDetail(id)
  },

  /**
   * 加载语音讲解详情，对接 /NJGH/GetAudioGuideDetail
   * 入参 Id 通过页面带参带入；导航栏标题固定为「语音讲解」，不使用 data.name
   * 返回结构：data.zh / data.en 中英双语内容
   * 各语种包含 richTextContent（富文本讲解内容）与 videoId/feedId/feedToken（视频号视频）
   */
  loadAudioGuideDetail (id) {
    getNJGHAudioGuideDetail({ Id: id })
      .then(res => {
        // 接口返回完整结构 {m,e,d:{bizCode,msg,data:{...}}}，业务数据在 res.d.data
        const data = (res && res.d && res.d.data) || {}
        this.setData({
          zh: data.zh || {},
          en: data.en || {},
          loaded: true,
        })
      })
      .catch(() => {
        wx.showToast({ title: '加载失败，请稍后重试', icon: 'none' })
      })
  },

  /** 点击语言胶囊：展开/收起下拉面板 */
  onLanguageTap () {
    this.setData({ showLangDropdown: !this.data.showLangDropdown })
  },

  /** 点击下拉面板头部：收起 */
  onCloseLangDropdown () {
    this.setData({ showLangDropdown: false })
  },

  /** 下拉面板选择语言：切换 zh/en 后富文本与视频号内容随之联动 */
  onSelectLang (e) {
    const lang = e.currentTarget.dataset.lang
    if (!lang || lang === this.data.lang) {
      this.setData({ showLangDropdown: false })
      return
    }
    this.setData({ lang, showLangDropdown: false })
  },
}))