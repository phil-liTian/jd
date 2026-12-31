const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1
function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/custom/shopping/asset_mall/**/*`], { allowEmpty: true })
      .pipe(dest('dist/custom/shopping/asset_mall'))
      .on('end', resolve)
  })
}

// 任务2
function task2() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/shop/layoutConfig.js`], { allowEmpty: true })
      .pipe(dest('dist/views/shop'))
      .on('end', resolve)
  })
}


function act() {
  return new Promise(async resolve => {
   // await task1()
    await task2()
    resolve()
  })
}

module.exports.act = act
