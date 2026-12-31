const fs = require('fs')
const path = require('path')
const stripJsonComments = require('strip-json-comments')

// 反序列化后的pages.json对象
let pagesJson = {}
// 反序列化后的inset.json对象
let insetJson = {}
// 此loader配置对象
let insetLoader = {}
// pages.json文件所在目录
let rootPath = process.env.UNI_INPUT_DIR || process.env.INIT_CWD + '\\src'

// 获取默认需要嵌入的平台
const getInsetPlatform = function () {
  const platform = ['h5', 'mp-weixin', 'mp-alipay']
  return platform
}

// 页面首行插入style(全局皮肤主题色设置)
const firstLineAddGlobalThemeStyle = function (template, themeNames) {
  const reg1 = /^<.*?(:?style\s*?=\s*?(('[^']*'|"[^"]*")?))?.*?>/gi
  const reg2 = /:?style\s*?=\s*?('[^']*'|"[^"]*")/gi

  template = template.replace(reg1, function ($0) {
    if ($0.includes(':style')) {
      $0 = $0.replace(reg2, function ($0_, $1_) {
        const quotationMarks = $1_.slice(0, 1)
        const semicolon = quotationMarks === "'" ? '";"' : "';'"
        return ':style=' + quotationMarks + themeNames.join(' + ' + semicolon + ' + ') + ' + ' + semicolon + ' + ' + $1_.slice(1, -1) + quotationMarks
      })
      return $0
    } else if ($0.includes('style')) {
      $0 = $0.replace(reg2, function ($0_, $1_) {
        const quotationMarks = $1_.slice(0, 1)
        const semicolon = quotationMarks === "'" ? '";"' : "';'"
        const quotationMarks2 = quotationMarks === "'" ? '"' : "'"
        return ':style=' + quotationMarks + themeNames.join(' + ' + semicolon + ' + ') + ' + ' + semicolon + ' + ' + quotationMarks2 + $1_.slice(1, -1) + quotationMarks2 + quotationMarks
      })
      return $0
    } else {
      const semicolon = "';'"
      return $0.slice(0, -1) + ' ' + ':style="' + themeNames.join(' + ' + semicolon + ' + ') + '">'
    }
  })

  return template
}

// 在template中用正则匹配并替换一段代码
const generateHtmlCode = (template, labelCode, regLabel) => {
  // 去除html所有注释和首尾空白
  const regNotes = /<!--((?!(#ifdef|#ifndef|#endif)).|[\r\n])*?-->/g
  const regBlank = /^\s+|\s+$/g

  template = template.replace(regNotes, '').replace(regBlank, '')

  // 每一个页面首行插入全局主题样式
  if (insetLoader.insetGlobalThemeStyle && insetLoader.insetGlobalThemeStyle.length) {
    const themeNames = insetLoader.insetGlobalThemeStyle.map((item) => item.name)
    template = firstLineAddGlobalThemeStyle(template, themeNames)
  }

  return template.replace(regLabel, `${labelCode}$1`)
}

const getTargetEle = (label) => insetLoader.config.find((item) => item.label === label)

// 获取到需要插入的所有label标签
const generateLabelCode = (insetLabels, routePath) =>
  insetLabels
    .map((e) => {
      const target = getTargetEle(e)
      if (target) {
        if (target.excludeRoutePath && target.excludeRoutePath.includes(routePath)) {
          return ''
        }
        if (target.platform && target.platform.length && !target.platform.includes(process.env.VUE_APP_PLATFORM)) {
          return ''
        }
        return target.template || ''
      } else {
        return ''
      }
    })
    .join('')

// 根据compiler组合成style标签字符串代码
const generateStyleCode = (styles) =>
  styles.reduce((str, item, i) => {
    return (str += `<style ${item.lang ? "lang='" + item.lang + "'" : ''} ${item.scoped ? "scoped='" + item.scoped + "'" : ''}>
		${item.content}
	</style>`)
  }, '')

// 分析pages.json，生成路由和配置的映射对象
const getPagesMap = () => {
  // 获取主包路由配置
  const pages = pagesJson.pages || []
  const subpackages = pagesJson.subpackages || pagesJson.subPackages || []
  const pageMap = pages.reduce(
    (obj, item) => {
      const curPage = getLabelConfig(item)
      curPage.insetLabels && (obj['/' + item.path] = curPage)
      return obj
    },
    subpackages.reduce((obj, item) => {
      // 获取分包路由配置
      const root = item.root
      item.pages.forEach((item) => {
        const curPage = getLabelConfig(item)
        curPage.insetLabels && (obj['/' + root + '/' + item.path] = curPage)
      })
      return obj
    }, {})
  )

  return pageMap
}

// 生成path对应的对象结构
const getLabelConfig = (json) => {
  return {
    insetLabels: json.style && json.style.insetLabels ? Array.from(new Set([...json.style.insetLabels, ...insetLoader.insetLabels])) : insetLoader.insetLabels,
    insetRootEle: (json.style && json.style.insetRootEle) || insetLoader.insetRootEle,
  }
}

// 反序列化page.json并缓存，
// 并根据page.json分析是否有效并且需要后续逻辑处理
const initPages = (that) => {
  let insetPath = (that.query || {}).insetPath
  let pagesPath = (that.query || {}).pagesPath

  if (!pagesPath) {
    // 默认读取pages.json
    insetPath = path.resolve(rootPath, 'inset.json')
    pagesPath = path.resolve(rootPath, 'pages.json')
  } else {
    // 如有传自定义pagesPath，则截取出所在目录作为rootPath，用于后续匹配路由
    rootPath = path.resolve(pagesPath, '../')
  }

  // 监听配置文件变化，修改 inset.json/pages.json 后可触发 watch 重新编译
  that.addDependency(insetPath)
  that.addDependency(pagesPath)

  insetJson = JSON.parse(stripJsonComments(fs.readFileSync(insetPath, 'utf8')))
  pagesJson = JSON.parse(stripJsonComments(fs.readFileSync(pagesPath, 'utf8')))

  return initInsetLoader()
}

// 给非必填项设置缺省值，缺少主要对象返回false
const initInsetLoader = () => {
  insetLoader = insetJson || {}

  // insetLabels、insetRootEle,也支持正则,如匹配任意标签.*
  insetLoader.insetLabels = insetLoader.insetLabels || []
  insetLoader.insetRootEle = insetLoader.insetRootEle || 'view'
  insetLoader.insetGlobalThemeStyle = insetLoader.insetGlobalThemeStyle || []

  // 检查config是否配置
  const effective = (insetLoader.config && insetLoader.config.length) || insetLoader.insetGlobalThemeStyle.length
  return effective
}

// 根据resourcePath获取路由
const getRoute = (resourcePath) => resourcePath.replace(rootPath, '').replace('.vue', '').replace(/\\/g, '/')

// 是否配置了全局主题样式注入
const hasGlobalThemeStyle = () => !!(insetLoader.insetGlobalThemeStyle && insetLoader.insetGlobalThemeStyle.length)

module.exports = {
  getInsetPlatform,
  generateHtmlCode,
  generateLabelCode,
  generateStyleCode,
  initInsetLoader,
  getPagesMap,
  initPages,
  getRoute,
  hasGlobalThemeStyle,
}
