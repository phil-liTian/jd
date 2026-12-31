const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const envLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = envLocal.MALL
function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components'))
      .on('end', resolve)
  })
}
function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/sns/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/sns/components'))
      .on('end', resolve)
  })
}
function task3 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/components'))
      .on('end', resolve)
  })
}
function rightViews () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/right/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/right'))
      .on('end', resolve)
  })
}
function selfIntegralCopy () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/selfintegral/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/selfintegral'))
      .on('end', resolve)
  })
}

function obc () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/obc/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/obc'))
      .on('end', resolve)
  })
}
function task4 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/template/**/*`], { allowEmpty: true })
      .pipe(dest('dist/template'))
      .on('end', resolve)
  })
}
function newPackagesComponents () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/newPackages/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/newPackages/components'))
      .on('end', resolve)
  })
}
function copyPages () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages'))
      .on('end', resolve)
  })
}



function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2(), task3(), task4(), rightViews(),obc(),newPackagesComponents(),selfIntegralCopy(),copyPages(), copy('views/user/center_c')])
    resolve()
  })
}

module.exports.act = act
