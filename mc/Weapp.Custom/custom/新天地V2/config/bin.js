const { src, dest, watch } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1 搬动mc-calendar控件到分包下
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/newPackage/activity/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/newPackage/activity/components'))
      .on('end', resolve)
  })
}

// 任务2 搬动mc-count控件到分包下
function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/newPackage/gift/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/newPackage/gift/components'))
      .on('end', resolve)
  })
}

// 任务3 搬动mc-platekeyboard、mc-multi-dropdown控件到分包下
function task3 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/newPackage/user/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/newPackage/user/components'))
      .on('end', resolve)
  })
}

// 任务4 搬动mc-skill控件到分包下
function task4 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/tuan/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/tuan/components'))
      .on('end', resolve)
  })
}
function taskCircleComponent () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/sns/circle/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/sns/circle/components'))
      .on('end', resolve)
  })
}
// 覆盖标准的pages/identity/identity页面
function task5 () {
  // const watcher = watch(`./custom/${customRoot}/views/identity/**/*`)
  // function fn (path) {
  //   src(path, { allowEmpty: true }).pipe(dest('dist/pages/identity'))
  // }
  // watcher.on('change', path => {
  //   fn(path)
  //   console.log(`改变${path}`)
  // })
  // watcher.on('add', path => {
  //   fn(path)
  //   console.log(`新增${path}`)
  // })
  // watcher.on('unlink', path => {
  //   fn(path)
  //   console.log(`删除${path}`)
  // })
  // watcher.on('error', path => {
  //   fn(path)
  //   console.log(`error${path}`)
  // })
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/identity/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages/identity'))
      .on('end', resolve)
  })
}

function taskGreenEnergyComponents () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/greenEnergy/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/greenEnergy/components'))
      .on('end', resolve)
  })
}
function taskCustomMsg () {
  const filePath = 'dist/extra/config/custom_msg.js'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/utils/config'))
      .on('end', resolve)
  })
}
function taskConfirmComponent () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/components/mc-confirm/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-confirm'))
      .on('end', resolve)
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
    await Promise.all([task1(), task2(), task3(), task4(), task5(), taskGreenEnergyComponents(),taskCustomMsg(),taskConfirmComponent(), taskCircleComponent(), copy('components'),copy('utils'),copy('pages'),copy('views/user/obc')])
    resolve()
  })
}

module.exports.act = act
