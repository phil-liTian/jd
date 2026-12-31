const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1 车场优惠组件
function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-navbar/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-navbar'))
      .on('end', resolve)
     fs.unlinkSync('dist/extra/components/mc-navbar/mc-navbar.js') 
     fs.unlinkSync('dist/extra/components/mc-navbar/mc-navbar.wxml') 
     fs.rmdirSync('dist/extra/components/mc-navbar');
  })
}

function act() {
  return new Promise(async resolve => {
    await task1()
    resolve()
  })
}

module.exports.act = act
