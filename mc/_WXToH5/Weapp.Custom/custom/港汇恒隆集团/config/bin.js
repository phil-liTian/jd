const { src, dest } = require('gulp')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-popprotocol/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-popprotocol'))
      .on('end', resolve)
  })
}
function task2() {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-popprotocol'])
    resolve()
  })
}

// 替换pages/index/index
function task3() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/custom/index/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages/index'))
      .on('end', resolve)
  })
}

function task4() {
  return new Promise(resolve => {
    del(['dist/custom/index'])
    resolve()
  })
}

//替换全局的userAgreement.js
// function task3() {
//   return new Promise(resolve => {
//     let testwxml = fs.readFileSync('dist/extra/appUtils/userAgreement.js', 'utf8')
//     fs.writeFileSync('dist/utils/app/userAgreement.js', testwxml, 'utf8')
//     resolve()
//   })
// }

function copyComponents() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components'))
      .on('end', resolve)
  })
}
function copyUserInfo() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/info/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/info'))
      .on('end', resolve)
  })
}

function act() {
  return new Promise(async resolve => {
    await task1()
    await task2()
    await task3()
    await task4()
    await Promise.all([copyComponents(), copyUserInfo()])
    resolve()
  })
}

module.exports.act = act
