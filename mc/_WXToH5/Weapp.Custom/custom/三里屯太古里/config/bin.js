const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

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
    packageObj.preloadRule = {
      'views/user/center_c/center': {
        network: 'all',
        packages: ['formePackage'],
      },
      'pages/index/index': {
        network: 'all',
        packages: ['formePackage'],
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

// 任务 - 搬动park到主包
function taskPark () {
  return new Promise(resolve => {
    function park_test1 () {
      src([`./custom/${customRoot}/views/park/assets/wxss/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park/assets/wxss'))
        .on('end', park_test2)
    }
    function park_test2 () {
      src([`./custom/${customRoot}/views/park/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park'))
        .on('end', park_test3)
    }
    function park_test3 () {
      src([`./custom/${customRoot}/views/park/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park/components'))
        .on('end', park_test4)
    }
    function park_test4 () {
      src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/components'))
        .on('end', resolve)
    }
    park_test1()
  })
}

// 任务 - 满赠模块内统一样式搬动
function taskIncentive () {
  return new Promise(resolve => {
    function test1 () {
      src([`./custom/${customRoot}/views/incentive/assets/*`], { allowEmpty: true })
        .pipe(dest('dist/views/incentive/assets'))
        .on('end', resolve)
    }
    test1()
  })
}

// 登录页用原路径
function taskLogin () {
  return new Promise(resolve => {
    function test1 () {
      src([`./custom/${customRoot}/pages/identity/*`], { allowEmpty: true })
        .pipe(dest('dist/pages/identity'))
        .on('end', resolve)
    }
    test1()
  })
}


function redirectUtils () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/redirect/utils/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/redirect/utils'))
      .on('end', resolve)
      .on('error', console.log)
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
    await Promise.all([forMeTask(), taskPark(), taskIncentive(),taskLogin(),redirectUtils(),copy('utils'),yuanjing()])
    resolve()
  })
}

module.exports.act = act
