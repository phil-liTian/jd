// components/mc-usertags/index.js
// 用户标签组件：登录后匹配用户拥有的标签并展示对应 icon，最多展示 4 个
// 配置中心 V2 key: xtdUserTagsConfig
// 配置项 tags (list 类型)，子项: tagName(input) + icon(image) + link(input,supportLink)
import common from '../../../utils/common.js'
import { getUserTagsConfig } from '../../apis/config'
import { getUserTagList } from '../../apis/user/index'

const MAX_SHOW_COUNT = 4

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    tagList: [], // 最终展示的标签列表 [{ tagName, icon, link }]
  },

  lifetimes: {
    attached () {
      this.initTags()
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 获取用户拥有的标签列表（返回 tag_name 数组）
    getUserTags () {
      return getUserTagList({ group: false })
        .then(res => {
          if (res && res.d && res.d.bizCode === 1 && Array.isArray(res.d.data)) {
            return res.d.data
          }
          return []
        })
        .catch(() => [])
    },

    // 初始化：匹配用户标签与配置，最多展示 4 个
    async initTags () {
      if (!common.isLogin()) {
        this.setData({ tagList: [] })
        return
      }
      const [cfg, userTags] = await Promise.all([getUserTagsConfig(), this.getUserTags()])
      const cfgTags = Array.isArray(cfg.tags) ? cfg.tags : []
      if (!cfgTags.length || !userTags.length) {
        this.setData({ tagList: [] })
        return
      }
      // 用户拥有的标签名集合
      const ownedNames = {}
      userTags.forEach(item => {
        if (item && item.tag_name) {
          ownedNames[item.tag_name] = true
        }
      })
      // 按配置顺序过滤出用户拥有的标签，最多 4 个
      const matched = []
      for (let i = 0; i < cfgTags.length; i++) {
        const t = cfgTags[i]
        if (t && t.tagName && t.icon && ownedNames[t.tagName]) {
          matched.push({
            tagName: t.tagName,
            icon: t.icon, // 原始值（含 |宽|高 后缀），交给 mc-image 的 dealWidthImage 处理
            link: (t.link && t.link.Url) || '',
          })
        }
        if (matched.length >= MAX_SHOW_COUNT) {
          break
        }
      }
      this.setData({ tagList: matched })
    },

    // 点击标签跳转
    onTagTap (e) {
      const url = e.currentTarget.dataset.url
      if (url) {
        common.goRoutePage(url)
      }
    },
  },
})