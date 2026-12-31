const { src, dest } = require('gulp')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-head/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-head'))
      .on('end', resolve)
  })
}

function task2 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-head'])
    resolve()
  })
}

// 更新park下components的scss文件
function task3 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park/components'))
      .on('end', resolve)
  })
}

//
function task4 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/assets/wxss/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park/assets/wxss'))
      .on('end', resolve)
  })
}

//
function task5 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/invoicecenter/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/invoicecenter'))
      .on('end', resolve)
  })
}

function task6 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-quan/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/commonPackage/components/mc-quan'))
      .on('end', resolve)
  })
}

function task7 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-quan'])
    resolve()
  })
}
function task8 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-confirm/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-confirm'))
      .on('end', resolve)
  })
}

function task9 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-confirm'])
    resolve()
  })
}
//
// function task10() {
//   return new Promise(resolve => {
//     src([`./custom/${customRoot}/extra/page/**/*`], { allowEmpty: true })
//       .pipe(dest('dist/utils/page'))
//       .on('end', resolve)
//   })
// }

// function task11() {
//   return new Promise(resolve => {
//     del(['dist/extra/page'])
//     resolve()
//   })
// }
// function task12() {
//   return new Promise(resolve => {
//     src([`./custom/${customRoot}/extra/components/mc-popad/**/*`], { allowEmpty: true })
//       .pipe(dest('dist/components/mc-popad'))
//       .on('end', resolve)
//   })
// }

// function task13() {
//   return new Promise(resolve => {
//     del(['dist/extra/components/mc-popad'])
//     resolve()
//   })
// }
function task14 () {
  return new Promise(resolve => {
    del(['dist/static/asset/reset.scss'])
    resolve()
  })
}
function task15 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/static/asset/reset.scss`], { allowEmpty: true })
      .pipe(dest('dist/static/asset'))
      .on('end', resolve)
  })
}

function task16 () {
  return new Promise(resolve => {
    del(['dist/extra/static/asset'])
    resolve()
  })
}
function task17 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-share/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-share'))
      .on('end', resolve)
  })
}

function task18 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-share'])
    resolve()
  })
}
function task19 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-popshare/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-popshare'))
      .on('end', resolve)
  })
}

function task20 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-popshare'])
    resolve()
  })
}
function task21 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-poppay/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-poppay'))
      .on('end', resolve)
  })
}

function task22 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-poppay'])
    resolve()
  })
}
function task23 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-phonemodal/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-phonemodal'))
      .on('end', resolve)
  })
}

function task24 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-phonemodal'])
    resolve()
  })
}
function task25 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-resulttip/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-resulttip'))
      .on('end', resolve)
  })
}

function task26 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-resulttip'])
    resolve()
  })
}
function task27 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-marquee/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-marquee'))
      .on('end', resolve)
  })
}

function task28 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-marquee'])
    resolve()
  })
}

// 更新park缴费说明
function task29 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/Home/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park/Home'))
      .on('end', resolve)
  })
}
/* hotelInvoiceAssets */
function hotelInvoicecenter () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/hotelInvoicecenter/assets/*`], { allowEmpty: true })
      .pipe(dest('dist/views/hotelInvoicecenter/assets/'))
      .on('end', resolve)
  })
}
function hotelParkWxs () {
  return Promise.all([
    new Promise(resolve => {
      src([`./custom/${customRoot}/views/park/hotel.wxs`], { allowEmpty: true })
        .pipe(dest('dist/views/park/'))
        .on('end', resolve)
    }),
    new Promise(resolve => {
      src([`./custom/${customRoot}/views/hotelInvoicecenter/hotel.wxs`], { allowEmpty: true })
        .pipe(dest('dist/views/hotelInvoicecenter/'))
        .on('end', resolve)
    }),
  ])
}

function requiredPrivateInfosTask () {
  return new Promise(resolve => {
    let appJson = fs.readJsonSync('dist/app.json')
    if (appJson) {
      appJson.requiredPrivateInfos = ['getLocation', 'chooseAddress', 'onLocationChange', 'startLocationUpdate']
      fs.writeJsonSync('dist/app.json', appJson)
    }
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
    packageObj.preloadRule = {
      'views/user/center_c/center': {
        network: 'all',
        packages: ['formePackage'],
      },
      'views/user/virtualImage/index': {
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
      meta: {
        businessSrc: 20000,
      },
    })
    let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
    fs.outputFileSync(path.join(_root, '/dist/utils/route/routeConfig.js'), str_route_config)
    resolve()
  })
}

async function setAuthPlugin () {
  let packageObj = fs.readJsonSync('dist/app.json')
  if (process.env.npm_lifecycle_event === 'release') {
    packageObj.subpackages?.forEach(n => {
      if (n.root === 'views/oauth') {
        n.plugins = {
          mapPlugin: {
            version: '2.0.8',
            provider: 'wx71d08f0aebfa8138',
            export: 'pluginOauth.js',
          },
        }
      }
    })
    fs.outputFileSync(path.join(_root, '/dist/app.json'), JSON.stringify(packageObj))
  }
}

function pointListTask () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/point/list/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/point/list/'))
      .on('end', resolve)
  })
}
function taskCustomMsg () {
  const filePath = 'dist/utils/config/**/*'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/utils/config'))
      .on('end', resolve)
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
function abiee () {
  return new Promise(async resolve => {
    aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
    await aibeeBin.act()
    resolve()
  })
}
function act () {
  return new Promise(async resolve => {
    // setAuthPlugin()
    await task1()
    await task2()
    await task3()
    await task4()
    await task5()
    await task6()
    await task7()
    await task8()
    await task9()
    // await task10()
    // await task11()
    // await task12()
    // await task13()
    await task14()
    await task15()
    await task16()
    await task17()
    await task18()
    await task19()
    await task20()
    await task21()
    await task22()
    await task23()
    await task24()
    await task25()
    await task26()
    await task27()
    await task28()
    await task29()
    await hotelInvoicecenter()
    await hotelParkWxs()
    await requiredPrivateInfosTask()
    await forMeTask()
    await Promise.all([pointListTask(), taskCustomMsg(), copy('views/incentive/detail'), copy('views/redirect'), copy('views/gift/index_c'),copy('utils')])
    await abiee()
    resolve()
  })
}

module.exports.act = act
