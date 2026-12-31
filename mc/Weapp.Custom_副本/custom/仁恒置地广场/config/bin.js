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
function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2(), task3(),copy('utils'), copy('views/uer/obc'), copy('pages')])
    resolve()
  })
}

module.exports.act = act
