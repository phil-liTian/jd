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
    resolve()
  })
}

module.exports.act = act
