const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
const del = require('del')
const _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL
function task1() {
  const filePath = 'dist/extra/config/custom_msg.js'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/utils/config'))
      .on('end', resolve)
  })
}
function task2() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/page/**/*`], { allowEmpty: true })
      .pipe(dest('dist/utils/page'))
      .on('end', resolve)
      .on('error', console.log)
  })
}
function task3() {
  return new Promise(async resolve => {
    await del(['dist/extra/page'])
    resolve()
  })
}
// 更新park下components的scss文件
function task4() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/shopping/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/shopping/components'))
      .on('end', resolve)
  })
}
function task6() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/roles/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/roles/components'))
      .on('end', resolve)
  })
}
// 去掉关于付费会员协议
function task5() {
  // 变更layout.wxml ,添加<mc-gotoback></mc-gotoback>
  return new Promise(resolve => {
    let testwxml = fs.readFileSync('dist/views/home/mall/about/index.wxml', 'utf8')
    testwxml = testwxml.replace('{{isshowpament}}', '{{false}}')
    fs.writeFileSync('dist/views/home/mall/about/index.wxml', testwxml, 'utf8')
    resolve()
  })
}

function act() {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2(), task3(), task4(), task5(), task6()])
    resolve()
  })
}

module.exports.act = act
