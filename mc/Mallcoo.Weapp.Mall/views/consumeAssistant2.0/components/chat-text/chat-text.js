const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    ui: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal?.content) {
          this.handleUIObj(newVal)
        }
      },
    },
    onlyText: {
      type: Boolean,
      value: false,
    },
    message: {
      type: Object,
      value: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    richTextNodes: [],
    richText: '',
    isCopyLink: false,
    isLazyLoad: true,
    isSelectable: true,
    isScrollTable: true,
    loading: false,
    mdText: ``,
    popshow: false,
  },
  ready() {},

  /**
   * 组件的方法列表
   */
  methods: {
    handleUIObj(data) {
      const markdownText = this.replacePhone(data.content ? data.content + '' : '')
      this.setData({
        richText: markdownText,
      })
      // this.processText(data.content)
    },
    // replacePhone(htmlString) {
    //   if (this.isRichText(htmlString)) {
    //     return htmlString.replace(/((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8}))/g, match => {
    //       return `<a href='tel:${match}'>${match}</a>`
    //     })
    //   } else {
    //     // 使用正则表达式匹配 <a> 标签
    //     return htmlString.replace(/((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8}))/g, match => {
    //       return `[${match}](tel:${match})`
    //     })
    //   }
    // },
    replacePhone(htmlString = '') {
      // 将~替换为~加空格
      htmlString = htmlString.replace ? htmlString.replace(/~/g, '~ ') : htmlString
      // 占位符计数
      let linkPlaceholders = []
      let placeholderIdx = 0

      // 富文本处理
      if (this.isRichText(htmlString)) {
        // 1. 提取并替换 <a ...>...</a> 为占位符
        htmlString = htmlString.replace(/<a[\s\S]*?<\/a>/gi, match => {
          linkPlaceholders.push(match)
          return `__LINK_PLACEHOLDER_${placeholderIdx++}__`
        })
        // 2. 替换手机号/电话号
        // htmlString = htmlString.replace(/((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8}))/g, match => {
        //   return `<a href='tel:${match}'>${match}</a>`
        // })
        // 3. 还原 <a> 标签
        htmlString = htmlString.replace(/__LINK_PLACEHOLDER_(\d+)__/g, (m, idx) => linkPlaceholders[idx])
        return htmlString
      } else {
        // markdown 处理
        // 1. 提取并替换 [xxx](url) 为占位符
        htmlString = htmlString.replace(/\[[^\]]+\]\([^)]+\)/g, match => {
          linkPlaceholders.push(match)
          return `__LINK_PLACEHOLDER_${placeholderIdx++}__`
        })
        // 2. 替换手机号/电话号
        // htmlString = htmlString.replace(/((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8}))/g, match => {
        //   return `[${match}](tel:${match})`
        // })
        // 3. 还原 markdown 链接
        htmlString = htmlString.replace(/__LINK_PLACEHOLDER_(\d+)__/g, (m, idx) => linkPlaceholders[idx])
        return htmlString
      }
    },
    isRichText(str) {
      // 简单的HTML标签正则表达式
      const htmlRegex = /<([A-Za-z][A-Za-z0-9]*)\b[^>]*>(.*?)<\/\1>/

      // 检查是否包含HTML标签
      if (htmlRegex.test(str)) {
        return true
      }

      // 检查是否包含常见的HTML实体
      const entityRegex = /&[a-z]+;|&#[0-9]+;/i
      if (entityRegex.test(str)) {
        return true
      }

      // 如果既不包含HTML标签也不包含HTML实体，则可能不是富文本
      return false
    },
    _click(e) {
      console.log(e)
    },

    callPhone(e) {
      const phone = e.target.dataset.content
      wx.makePhoneCall({
        phoneNumber: phone,
      })
    },
    show() {
      this.setData({
        popshow: true,
      })
    },
    gotoPage(e) {
      const url = e.target.dataset.content
      console.log(url)
      common.goRoutePage(url)
    },
    processText: function(text) {
      const Regex = /((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8})|<a href="(.*?)">(.*?)<\/a>)/gi // 匹配大陆手机号和座机号（含区号）
      const phoneRegex = /((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8}))/g
      const urlRegex = /<a href="(.*?)">(.*?)<\/a>/g
      let match
      let offset = 0
      const richTextNodes = []

      while ((match = Regex.exec(text)) !== null) {
        console.log(match)
        if (offset !== match.index) {
          richTextNodes.push({ type: 'text', text: text.slice(offset, match.index) })
        }
        let obj = {}
        if (phoneRegex.test(match[0])) {
          obj = {
            type: match[0].match(phoneRegex) ? 'phone' : 'text',
            phone: match[0],
          }
        } else {
          let matches
          while ((matches = urlRegex.exec(match[0])) !== null) {
            obj = {
              type: 'link',
              url: matches[1],
              text: matches[2],
            }
          }
        }
        richTextNodes.push(obj)
        offset = match.index + match[0].length
      }

      if (offset < text.length) {
        richTextNodes.push({ type: 'text', text: text.slice(offset) })
      }
      console.log(richTextNodes)
      this.setData({ richTextNodes })
    },
    handleLinkTap: function(e) {
      console.log(e)
      let { href, track_action } = e.detail
      if (track_action) {
        try {
          const d = JSON.parse(track_action.replace(/'/g, '"'))
          common.saAddEventArg(d)
        } catch (ex) {}
      }
      if (href) {
        if (href.indexOf('sysFuncId=') != -1) {
          const regex = /\d+/g
          const matches = href.match(regex)
          this.gotoFunctionId(matches[0])
          // this.gotoFunctionId(href.replace(/sysFuncId=/g, ''))
        } else if (href.indexOf('tel:') != -1) {
          wx.makePhoneCall({
            phoneNumber: href.replace(/tel:/g, ''),
            success: function() {
              console.log('成功拨打电话')
            },
          })
        } else {
          common.goRoutePage(href)
        }
      }
    },
    gotoFunctionId(sysFuncId) {
      let data = {
        mallId: getApp().globalData.mallId,
        sysFunctionResIds: [sysFuncId],
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistant2//common/getSysFunctionUrl`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            common.goRoutePage(res.d.data[0].Url)
          } else {
            wx.showTost({
              title: res.m == 1 ? res.d.msg : '获取失败',
              icon: 'none',
            })
          }
        },
      })
    },
    handleLoad() {
      console.log('mp-html load!!!')
      if (this.data.loading) {
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
      }
    },
    handleReady() {
      console.log('mp-html ready!!!')
      this.triggerEvent('ready')
      if (this.data.loading) {
        wx.hideLoading()
      }
    },
    handleError() {
      console.log('mp-html error!!!')
    },
  },
  pageLifetimes: {},
  lifetimes: {
    attached() {},
    detached() {},
  },
})
