const { parseComponent } = require('vue-template-compiler')
const { getInsetPlatform, generateHtmlCode, generateLabelCode, generateStyleCode, getPagesMap, initPages, getRoute, hasGlobalThemeStyle } = require('./utils')

// 是否初始化过
let _init = false
// 是否需要做处理
let needHandle = false
// 路由和配置的映射关系
let pagesMap = {}

module.exports = function (content) {
  if (!_init) {
    _init = true
    init(this)
  }

  // 显式声明处理结果可缓存，提升增量编译复用率
  this.cacheable()

  // 配置无效不予处理
  if (!needHandle) {
    return content
  }

  // 获取当前文件的小程序路由
  const route = getRoute(this.resourcePath)
  // 根据路由并找到对应配置
  const curPage = pagesMap[route]
  if (curPage) {
    // 先生成标签代码
    const labelCode = generateLabelCode(curPage.insetLabels, route)
    // 标签为空且无需注入全局主题样式时，直接跳过，避免无效的 SFC 全量解析
    if (!labelCode && !hasGlobalThemeStyle()) {
      return content
    }
    // 解析sfc
    const compiler = parseComponent(content)
    // 匹配标签位置
    const insertReg = new RegExp(`(<\/${curPage.insetRootEle}>$)`)
    // 在匹配的标签之前插入额外标签代码
    const templateCode = generateHtmlCode(compiler.template.content, labelCode, insertReg)
    // 重组style标签及内容
    const style = generateStyleCode(compiler.styles || [])
    content = `
			<template>
				${templateCode}
			</template>
			<script>
				${compiler.script.content}
			</script>
			${style}
		`
  }
  return content
}

function init(that) {
  // 设置嵌入环境
  const platform = getInsetPlatform()
  const isInset = platform.includes(process.env.VUE_APP_PLATFORM)
  // 首次需要对pages配置文件做解析，并判断是否为有效配置
  needHandle = isInset && initPages(that)
  // 转换为路由和配置的映射对象
  needHandle && (pagesMap = getPagesMap())
}
