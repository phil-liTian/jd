const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
const stripJsonComments = require('strip-json-comments')
let _root = path.join(__dirname, '../../')
let distRoot = path.join(__dirname, '../../../dist')
function task1 () {
  return new Promise(resolve => {
    src(['./custom/前滩太古里/aibee_sdk/aibee-vr/**/*'], { allowEmpty: true }).pipe(dest('dist/aibee-vr'))
      .on('end', resolve)
  })
}
function task2 () {
  return new Promise(resolve => {
    src(['./custom/前滩太古里/aibee_sdk/aibee-loading/**/*'], { allowEmpty: true }).pipe(dest('dist/aibee-loading'))
      .on('end', resolve)
  })
}
function task3 () {
  return new Promise(resolve => {
    //处理app.json
    // aibee.json 带 // 注释，readJsonSync 无法解析，先 strip 注释再 parse
    const aibeeObj = JSON.parse(stripJsonComments(fs.readFileSync(path.join(_root, '/aibee_sdk/aibee.json'), 'utf8')))
    let packageObj = fs.readJsonSync(path.join(distRoot, 'app.json'))

    let app_subpackages = packageObj.subpackages || []
    // 标准版 Mall/app.json 已内置 aibee-vr 分包，直接 concat 会产生重复 root 导致小程序上传失败
    // 用 aibee.json 的定制声明覆盖同名 root（定制版 pages 更全，含 forward-car 等）
    const aibeeRoots = aibeeObj.map(item => item.root)
    app_subpackages = app_subpackages.filter(item => !aibeeRoots.includes(item.root))
    app_subpackages = app_subpackages.concat(aibeeObj)
    packageObj.subpackages = app_subpackages
    //初始化requiredPrivateInfos 
    var aibeeRequiredPrivateInfos = ['onLocationChange', 'startLocationUpdate']
    var requiredPrivateInfos = packageObj.requiredPrivateInfos || []
    packageObj.requiredPrivateInfos = [...new Set(requiredPrivateInfos.concat(aibeeRequiredPrivateInfos))]
    fs.writeJsonSync(path.join(distRoot, 'app.json'), packageObj)
    //处理routeconfig
    let routeConfig = require(path.join(distRoot, 'utils/route/routeConfig.js'))
    routeConfig.custom = routeConfig.custom || []
    routeConfig.custom.unshift({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/QTTGL\\/FindCarV2',
      path: '/aibee-vr/pages/map/index',
    })
    let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
    fs.outputFileSync(path.join(distRoot, 'utils/route/routeConfig.js'), str_route_config)
    resolve()
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2()])
    await task3()
    resolve()
  })
}

module.exports.act = act