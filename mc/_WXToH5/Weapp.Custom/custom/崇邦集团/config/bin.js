const fs = require('fs-extra')
const path = require('path')
const { src, dest, watch } = require('gulp')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL
// 定制积分明细页面，调整积分清零文案，在目前的文案前，增加一句话“截止到昨日”
function task1() {
  return new Promise(resolve => {
    let js = fs.readFileSync('dist/views/user/point/list/index.wxml', 'utf8')
    js = js.replace(/notice="{{expiredBounsTips}}"/, 'notice="截止到昨日，{{expiredBounsTips}}"')
    fs.writeFileSync('dist/views/user/point/list/index.wxml', js, 'utf8')
    resolve()
  })
}

// 覆盖首页的js和wxss
function task2() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/home/index/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/home/index'))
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

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`])
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function act() {
  return new Promise(async resolve => {
    await task1()
    await task2()
    await copy2()
    await Promise.all([copy('utils'), copy('views/user/obc'), copy('components'), copy('pages/identity'), copy('views/park')])
    resolve()
  })
}

module.exports.act = act