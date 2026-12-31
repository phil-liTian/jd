const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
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
function copy2 () {
  const filePath = `./custom/${customRoot}/config/app.js`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist'))
      .on('end', resolve)
  })
}
// 去除变更接口返的
function task1 () {
  return new Promise(resolve => {
    let js = fs.readFileSync('dist/utils/util/netUtil.js', 'utf8')
    js = js.replace(/getApp\(\)\.globalData\.jifen/g, '\"积分\"')
    fs.writeFileSync('dist/utils/util/netUtil.js', js, 'utf8')
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('utils'), copy('pages/redirect'),copy('views/user/selfintegral'),copy('views/general/wxBusinessCircle'),
      copy('views/user/selfintegralguide'),copy('views/gift/detail'), copy2()])
    await task1()
    resolve()
  })
}

module.exports.act = act
