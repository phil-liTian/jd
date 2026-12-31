const { src, dest } = require('gulp')
var through = require('through2')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL
// 拷贝标准版obc/index页面
function task1 () {
  return new Promise(resolve => {
    src(['./Mall/views/user/obc/index/*'], { allowEmpty: true })
      .pipe(dest('dist/views/user/obc/index_c'))
      .on('end', resolve)
  })
}

// 修改obc/index页面pagetitle
function task2 () {
  return new Promise(resolve => {
    let js = fs.readFileSync('dist/views/user/obc/index_c/index.js', 'utf8')
    js = js.replace(/换绑/, '绑定身份证')
    fs.writeFileSync('dist/views/user/obc/index_c/index.js', js, 'utf8')
    resolve()
  })
}

function task3 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-quan/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-quan'))
      .on('end', resolve)
  })
}

function copyPark () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park'))
      .on('end', resolve)
  })
}


function task4 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-quan'])
    resolve()
  })
}
// views/promotion/couponRecords/couponRecords
// function task5() {
//   return new Promise(resolve => {
//     src([`./custom/${customRoot}/views/promotion/couponRecords/**/*`], { allowEmpty: true })
//       .pipe(dest('dist/views/promotion/couponRecords'))
//       .on('end', resolve)
//   })
// }
// // views/user/checkin/index
// function task6() {
//   return new Promise(resolve => {
//     src([`./custom/${customRoot}/views/user/checkin/**/*`], { allowEmpty: true })
//       .pipe(dest('dist/views/user/checkin'))
//       .on('end', resolve)
//   })
// }

/* /dist/extra/template/userQRCCode替换/template/userQRCCode */

function task6 () {
  const filePath = 'dist/extra/template/userQRCCode.wxml'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/template'))
      .on('end', resolve)
  })
}

/* /dist/extra/template/ucMenuCCode/template/ucMenuCCode */

function task7 () {
  const filePath = 'dist/extra/template/ucMenuCCode.wxml'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/template'))
      .on('end', resolve)
  })
}



function act () {
  return new Promise(async resolve => {
    await task1()
    await task2()
    await task3()
    await task4()
    await task6()
    await task7()
    await Promise.all([copyPark()])
    resolve()
  })
}

module.exports.act = act
