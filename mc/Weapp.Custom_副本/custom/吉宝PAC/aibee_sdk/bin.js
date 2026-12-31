const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
const stripJsonComments = require('strip-json-comments')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/aibee_sdk/aibee-vr/**/*`], { allowEmpty: true }).pipe(dest('dist/aibee-vr'))
      .on('end', resolve)
  })
}
function task2() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/aibee_sdk/aibee-loading/**/*`], { allowEmpty: true }).pipe(dest('dist/aibee-loading'))
      .on('end', resolve)
  })
}
function task3(group, project_id, place_id) {
  return new Promise(resolve => {
    console.log(group, project_id, place_id)
    //处理app.json
    // aibee.json 允许带 // 注释，readJsonSync 无法解析，先 strip 注释再 parse
    const aibeeObj = JSON.parse(stripJsonComments(fs.readFileSync(path.join(_root, `/custom/${customRoot}/aibee_sdk/aibee.json`), 'utf8')))
    let packageObj = fs.readJsonSync(path.join(_root, '/dist/app.json'))

    let app_subpackages = packageObj.subpackages || []
    // 标准版 Mall/app.json 已内置 aibee-vr 分包，直接 concat 会产生重复 root 导致小程序上传失败
    // 用 aibee.json 的定制声明覆盖同名 root
    const aibeeRoots = aibeeObj.map(item => item.root)
    app_subpackages = app_subpackages.filter(item => !aibeeRoots.includes(item.root))
    app_subpackages = app_subpackages.concat(aibeeObj)
    packageObj.subpackages = app_subpackages
    //初始化requiredPrivateInfos 
    var aibeeRequiredPrivateInfos = ['onLocationChange', 'startLocationUpdate']
    var requiredPrivateInfos = packageObj.requiredPrivateInfos || []
    packageObj.requiredPrivateInfos = [...new Set(requiredPrivateInfos.concat(aibeeRequiredPrivateInfos))]
    fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
    //处理routeconfig
    let routeConfig = require(path.join(_root, `/dist/utils/route/routeConfig.js`))
    routeConfig.custom = routeConfig.custom || []
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/aibee\\/index',
      path: '/aibee-loading/index'
    })
    let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
    fs.outputFileSync(path.join(_root, `/dist/utils/route/routeConfig.js`), str_route_config)
    //初始化参数abiee参数
    let config = fs.readFileSync(path.join(_root, '/dist/aibee-vr/utils/config.js'), 'utf8')
    config = config.replace("${group}", group)
    config = config.replace("${project_id}", project_id)
    config = config.replace("'${place_id}'", place_id)
    console.log(config)
    fs.writeFileSync(path.join(_root, '/dist/aibee-vr/utils/config.js'), config, 'utf8')
    resolve()
  })
}
function act(group, project_id, place_id) {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2()])
    await task3(group, project_id, place_id)
    resolve()
  })
}

module.exports.act = act
