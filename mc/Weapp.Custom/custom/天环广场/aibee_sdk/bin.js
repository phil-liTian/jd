const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/aibee_sdk/aibee-vr/**/*`], { allowEmpty: true }).pipe(dest('dist/aibee-vr'))
      .on('end', resolve)
  })
}
function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/aibee_sdk/aibee-loading/**/*`], { allowEmpty: true }).pipe(dest('dist/aibee-loading'))
      .on('end', resolve)
  })
}
function task3 (group, project_id, place_id) {
  return new Promise(async resolve => {
    console.log(group, project_id, place_id)
    // //处理app.json
    // const aibeeObj = fs.readJsonSync(path.join(_root, `/custom/${customRoot}/aibee_sdk/aibee.json`))
    let packageObj = fs.readJsonSync(path.join(_root, '/dist/app.json'))

    // let app_subpackages = packageObj.subpackages || []
    // app_subpackages = app_subpackages.concat(aibeeObj);
    // packageObj.subpackages = app_subpackages
    //初始化requiredPrivateInfos 
    var aibeeRequiredPrivateInfos = ['onLocationChange', 'startLocationUpdate']
    var requiredPrivateInfos = packageObj.requiredPrivateInfos || []
    packageObj.requiredPrivateInfos = [...new Set(requiredPrivateInfos.concat(aibeeRequiredPrivateInfos))]
    fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
    //处理routeconfig
    let routeConfig = require(path.join(_root, '/dist/utils/route/routeConfig.js'))
    routeConfig.custom = routeConfig.custom || []
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/aibee\\/index',
      path: '/aibee-loading/index',
    })
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/Map',
      path: '/aibee-loading/index',
    })
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/shopMap',
      path: '/aibee-vr/pages/map/index',
    })
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/FindCar',
      path: '/aibee-vr/pages/mini-car-plate/index',
    })
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/THGC\\/Guide',
      path: '/aibee-vr/pages/guide/subview',
    })
    let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
    fs.outputFileSync(path.join(_root, '/dist/utils/route/routeConfig.js'), str_route_config)
    resolve()
  })
}
function act (group, project_id, place_id) {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2()])
    await task3(group, project_id, place_id)
    resolve()
  })
}

module.exports.act = act
