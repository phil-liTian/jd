const { src, dest } = require('gulp')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-calendar/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-calendar'))
      .on('end', resolve)
  })
}
function copyViewIndexC () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/index_c/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/index_c'))
      .on('end', resolve)
  })
}
function copyNewPackage () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/newPackage/**/*`], { allowEmpty: true })
      .pipe(dest('dist/newPackage'))
      .on('end', resolve)
  })
}


function task2 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-calendar'])
    resolve()
  })
}

function forMeTask () {
  return new Promise(resolve => {
    // 处理文件
    src(['./custom/TaiKooLi_ForMe/formePackage/**/*'], { allowEmpty: true }).pipe(dest('dist/formePackage'))
    // 处理app.json
    let packageObj = fs.readJsonSync('dist/app.json')
    const formePackageObj = fs.readJsonSync('./custom/TaiKooLi_ForMe/formePackage.json')
    let app_subpackages = packageObj.subpackages
    // 分包配置
    let sub = app_subpackages.find(i => {
      return i.root === 'formePackage'
    })

    if (sub) {
      for (var i = 0; i < formePackageObj.length; i++) {
        sub.pages.push(formePackageObj[i])
      }
    } else {
      app_subpackages.push({
        root: 'formePackage',
        pages: formePackageObj,
      })
    }
    packageObj.subpackages = app_subpackages
    packageObj.preloadRule= {
      'views/user/center_c/center': {
        'network': 'all',
        'packages': ['formePackage'],
      },
      'pages/index/index': {
        'network': 'all',
        'packages': ['formePackage'],
      },
    }
    fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
    // 处理routeconfig
    let routeConfig = require(path.join(_root, '/dist/utils/route/routeConfig.js'))
    routeConfig.custom = routeConfig.custom || []
    routeConfig.custom.push({
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/forme\\/index',
      path: '/formePackage/pages/mc_loading/index',
      auth: true,
    })
    let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
    fs.outputFileSync(path.join(_root, '/dist/utils/route/routeConfig.js'), str_route_config)
    resolve()
  })
}

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))

      .on('end', resolve)
  })
}

function redirectUtils() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/redirect/utils/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/redirect/utils'))
      .on('end', resolve)
      .on('error', console.log)
  })
}

function yuanjing () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/yuanjing/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/yuanjing'))
        .on('end', resolve)
        .on('error', console.log)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([copyViewIndexC(), task1(), task2(),forMeTask(),copyNewPackage(), copy('views/activity'),redirectUtils(),yuanjing()])
    resolve()
  })
}

module.exports.act = act
