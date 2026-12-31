/**
 * Gulpfile 2.0 - 模块化构建系统
 * 基于原gulpfile.js重构，将构建流程拆分为独立模块
 * 提供更好的可维护性和扩展性
 */

const { series, parallel } = require('gulp')
const { tsTask } = require('./bin/ts')

// 导入模块化任务
const { cleanDist, cleanUtils } = require('./build/tasks/clean')
const {
  copyExt,
  copyUtils,
  copyCustomComponents,
  copyAll,
} = require('./build/tasks/copy')
const {
  compileScss,
  prependScssVar,
  compileSvg,
} = require('./build/tasks/compile')
const {
  createRoutes,
  createPages,
  setAppId,
  devConfirm,
  releaseConfirm,
  applyReleaseConfig,
  checkLoginVersion,
  loadCustomBin,
} = require('./build/tasks/config')
const {
  watchCustom,
  watchCommon,
  watchScss,
  watchTs,
} = require('./build/tasks/watch')


// 加载自定义构建脚本
const { customBin, customBin2 } = loadCustomBin()

/**
 * 基础构建任务组合
 */
const baseBuild = series(
  cleanDist,
  copyAll,
  copyCustomComponents,
  setAppId,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, cb => createPages(cb), cleanUtils),
  customBin.act,
  customBin2.act2,
  compileScss,
  checkLoginVersion,
  compileSvg
)

/**
 * 开发环境构建任务
 * 包含文件监听功能
 */
const devBuild = series(
  devConfirm,
  baseBuild,
  parallel(watchCustom, watchCommon, watchScss)
)

/**
 * 生产环境构建任务
 * 包含发布配置
 */
const prodBuild = series(
  releaseConfirm,
  cleanDist,
  copyAll,
  copyCustomComponents,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, cb => createPages(cb, true), cleanUtils),
  customBin.act,
  customBin2.act2,
  compileScss,
  checkLoginVersion,
  applyReleaseConfig
)

/**
 * TypeScript构建任务
 */
const tsBuild = series(
  releaseConfirm,
  cleanDist,
  tsTask,
  copyAll,
  copyCustomComponents,
  setAppId,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, createPages, cleanUtils),
  customBin.act,
  customBin2.act2,
  checkLoginVersion,
  compileScss,
  applyReleaseConfig,
  parallel(watchCustom, watchCommon, watchScss, watchTs)
)

/**
 * 工具发布任务（无确认）
 */
const toolBuild = series(
  cleanDist,
  copyAll,
  copyCustomComponents,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, createPages, cleanUtils),
  customBin.act,
  customBin2.act2,
  checkLoginVersion,
  compileScss
)

/**
 * 快速构建任务（跳过确认和监听）
 */
const quickBuild = series(
  cleanDist,
  copyAll,
  copyCustomComponents,
  setAppId,
  parallel(copyUtils, prependScssVar, copyExt, createRoutes, createPages, cleanUtils),
  customBin.act,
  customBin2.act2,
  compileScss,
  checkLoginVersion
)

// 导出任务
exports.scripts2 = devBuild
exports.build2 = prodBuild
exports.release2 = prodBuild
exports.ts2 = tsBuild
exports.toolrelease2 = toolBuild
exports.quick2 = quickBuild
exports.iconfont2 = series(compileSvg)

// 单独的任务导出（用于调试和测试）
exports.clean = cleanDist
exports.copy = copyAll
exports.compile = series(compileScss, compileSvg)
exports.watch = parallel(watchCustom, watchCommon, watchScss)

// 默认任务
exports.default = devBuild