const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
const stripJsonComments = require('strip-json-comments')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
function task1() {
  return new Promise(resolve => {
    console.log("同步文件")
    src([`./custom/${customRoot}/aibee_sdk/svo-entry/**/*`], { allowEmpty: true }).pipe(dest('dist/svo-entry'))
      .on('end', resolve)
  })
}
function task2() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/aibee_sdk/aibee-loading/**/*`], { allowEmpty: true }).pipe(dest('dist/aibee-loading'))
      .on('end', resolve)
  })
}
function task3() {
  return new Promise(async resolve => {
    //处理app.json
    // aibee.json 允许带 // 注释，readJsonSync 无法解析，先 strip 注释再 parse
    const aibeeObj = JSON.parse(stripJsonComments(fs.readFileSync(path.join(_root, `/custom/${customRoot}/aibee_sdk/aibee.json`), 'utf8')))
    let packageObj = fs.readJsonSync(path.join(_root, '/dist/app.json'))

    let app_subpackages = packageObj.subpackages || []
    // 合并前按 root 去重，避免与标准版 Mall/app.json 内置分包重复导致上传失败
    // 当前本商场用 svo-entry，与基座无冲突；去重是防止 aibee.json 改 root 后复现
    const aibeeRoots = aibeeObj.map(item => item.root)
    app_subpackages = app_subpackages.filter(item => !aibeeRoots.includes(item.root))
    app_subpackages = app_subpackages.concat(aibeeObj)
    packageObj.subpackages = app_subpackages
    //初始化requiredPrivateInfos 
    fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
    //处理routeconfig
        let routeConfig = require(path.join(_root, `/dist/utils/route/routeConfig.js`))
        routeConfig.custom = routeConfig.custom || []
        routeConfig.custom.push({
          rule:'ar-activitys-version.aibee.cn\\/universal\\/#\\/ar_v4',
          path: '/aibee-loading/index'
        })
        let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
        fs.outputFileSync(path.join(_root, `/dist/utils/route/routeConfig.js`), str_route_config)
    resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    await Promise.all([task1(),task2()])
    await task3()
    resolve()
  })
}

module.exports.act = act
