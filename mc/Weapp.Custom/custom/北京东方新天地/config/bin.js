const { src, dest } = require('gulp')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-navbar/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-navbar'))
      .on('end', resolve)
  })
}

function task2() {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-navbar'])
    resolve()
  })
}
function task3() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-shopping-limitnormal/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-shopping-limitnormal'))
      .on('end', resolve)
  })
}

function task4() {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-shopping-limitnormal'])
    resolve()
  })
}
function task5() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-shopping-model/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-shopping-model'))
      .on('end', resolve)
  })
}

function task6() {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-shopping-model'])
    resolve()
  })
}

function task7() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-popprotocol/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-popprotocol'))
      .on('end', resolve)
  })
}
function task8() {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-popprotocol'])
    resolve()
  })
}
//替换全局的userAgreement.js
function task9() {
  return new Promise(resolve => {
    let testwxml = fs.readFileSync('dist/extra/appUtils/userAgreement.js', 'utf8')
    fs.writeFileSync('dist/utils/app/userAgreement.js', testwxml, 'utf8')
    resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    await task1()
    await task2()
    await task3()
    await task4()
    await task5()
    await task6()
    await task7()
    await task8()
    await task9()
    resolve()
  })
}

module.exports.act = act
