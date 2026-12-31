const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
const _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function snsComponents() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/sns/circle/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/sns/circle/components'))
      .on('end', resolve)
      .on('error', console.log)
  })
}
function drawingComponents() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/drawing/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/drawing/components'))
      .on('end', resolve)
      .on('error', console.log)
  })
}
function clockComponents() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/clock/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/clock/components'))
      .on('end', resolve)
      .on('error', console.log)
  })
}
function fashionTradeComponents() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/fashionTrade/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/fashionTrade/components'))
      .on('end', resolve)
      .on('error', console.log)
  })
}

function act() {
  return new Promise(async resolve => {
    await Promise.all([snsComponents, drawingComponents, clockComponents, fashionTradeComponents].map(n => n()))
    resolve()
  })
}

module.exports.act = act
