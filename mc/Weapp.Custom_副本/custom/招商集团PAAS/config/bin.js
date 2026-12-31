const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
const replace = require('gulp-replace')
const del = require('del')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}

function replaceTask () {
  return new Promise(resolve => {
    src(['dist/**/*.js', 'dist/**/*.css', 'dist/**/*.scss', 'dist/**/*.wxml', '!./node_modules/**'])
      .pipe(replace(/i1.mallcoo.cn/g, 'i1-bms.cmsk1979.com'))
      .pipe(dest('dist'))
      .on('end', resolve)
  })
}

//去除变更接口返的
function task1 () {
  return new Promise(resolve => {
    let js = fs.readFileSync('dist/utils/util/netUtil.js', 'utf8')
    js = js.replace(/getApp\(\)\.globalData\.jifen/g, '\"荟豆\"')
    fs.writeFileSync('dist/utils/util/netUtil.js', js, 'utf8')
    resolve()
  })
}

// function act () {
//   return new Promise(async resolve => {
//     await Promise.all([copy('utils'), copy('pages/redirect'), copy('views/tuan/detail'),copy('views/user/selfintegral'),copy('views/general/wxBusinessCircle'),
//       copy('views/user/selfintegralguide'),copy('views/gift/detail'),copy('views/content'),copy('views/user/right'),copy('components'),copy('views/user'),copy('views/shop'),
//       copy('views/newPoints'),copy('views/service'),copy('views/tuan'),copy('static/asset'),copy('views/park')])
//     await replaceTask()
//     await task1()
//     resolve()
//   })
// }
function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('utils'), copy('views'),copy('components'),copy('template'),copy('static'),copy('pages'),copy('extra')])
    await replaceTask()
    await task1()
    await injectGlobalComponents()
    resolve()
  })
}

/**
 * 全局组件注册注入
 * dist/app.json 由 Mall/app.json 复制 + 路由页注入生成，custom 层没有 app.json 覆盖机制；
 * 而 custom 下的页面 json 是「整文件覆盖」，一旦为某个页面新建 json 就必须把基线原有注册项抄全，
 * 所以问卷入口组件统一走全局注册，8 个结果页无需各自维护 json。
 * 该步骤在 createPages 之后、applyReleaseConfig 之前执行，注入结果不会被后续步骤覆盖。
 */
const GLOBAL_COMPONENTS = {
  'mc-questionnaire-entry': '/extra/components/mc-questionnaire-entry/index',
}

function injectGlobalComponents () {
  return new Promise(resolve => {
    const appJsonPath = path.join(_root, 'dist/app.json')
    if (!fs.existsSync(appJsonPath)) {
      console.log('[injectGlobalComponents] 未找到 dist/app.json，跳过')
      resolve()
      return
    }
    const appJson = fs.readJsonSync(appJsonPath)
    const usingComponents = appJson.usingComponents || {}
    let changed = false
    Object.keys(GLOBAL_COMPONENTS).forEach(name => {
      if (usingComponents[name] !== GLOBAL_COMPONENTS[name]) {
        usingComponents[name] = GLOBAL_COMPONENTS[name]
        changed = true
      }
    })
    if (changed) {
      appJson.usingComponents = usingComponents
      fs.writeJsonSync(appJsonPath, appJson)
      console.log(`[injectGlobalComponents] 已注入全局组件:${Object.keys(GLOBAL_COMPONENTS).join(',')}`)
    }
    resolve()
  })
}

module.exports.act = act
