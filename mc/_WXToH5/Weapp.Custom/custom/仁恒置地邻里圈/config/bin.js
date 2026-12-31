const fs = require('fs-extra')
const { src, dest } = require('gulp')
const path = require('path')
const del = require('del')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages'))
      .on('end', resolve)
  })
}

function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-swiper/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-swiper'))
      .on('end', resolve)
  })
}

function task3 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-swiper'])
    resolve()
  })
}
function task4 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-swiper/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-swiper'))
      .on('end', resolve)
  })
}
function task5 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/home/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/home'))
      .on('end', resolve)
  })
}
function task6 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/article/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/article'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2(), task3(),task4(), task5(), task6()])
    resolve()
  })
}

module.exports.act = act
