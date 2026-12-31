const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
const replace = require('gulp-replace')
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

function replaceTask () {
  return new Promise(resolve => {
    src(['dist/**/*.js', 'dist/**/*.css', 'dist/**/*.scss', 'dist/**/*.wxml', '!./node_modules/**'])
      .pipe(replace(/i1.mallcoo.cn/g, 'i1-crm.joycity.mobi'))
      .pipe(replace(/api\/customv3?/g, 'api/paas-custom/'))
      .pipe(dest('dist'))
      .on('end', resolve)
  })
}

function abiee () {
  return new Promise(async resolve => {
    aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
    await aibeeBin.act('DYC_HD_V3','DYC_HD_V3','763')
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('views'), copy('utils'),copy('template'),copy('static'),copy('components'),abiee()])
    await replaceTask()
    resolve()
  })
}

module.exports.act = act
