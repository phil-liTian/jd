const { src, dest, del } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1 搬动park到主包
function task1 () {
  return new Promise(resolve => {
    function park_test1 () {
      src([`./custom/${customRoot}/views/park/assets/wxss/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park/assets/wxss'))
        .on('end', park_test2)
    }
    function park_test2 () {
      src([`./custom/${customRoot}/views/park/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park'))
        .on('end', park_test3)
    }
    function park_test3 () {
      src([`./custom/${customRoot}/views/park/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park/components'))
        .on('end', park_test4)
    }
    function park_test4 () {
      src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/components'))
        .on('end', resolve)
    }
    park_test1()
  })
}
function task3 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-head/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-head'))
      .on('end', resolve)
  })
}

// 任务2 搬动shop到主包
function task2 () {
  return new Promise(resolve => {
    function shop_test1 () {
      src([`./custom/${customRoot}/views/shop/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/shop/components'))
        .on('end', resolve)
    }
    shop_test1()
  })
}

// 通用拷贝：把商场 custom 下的某个目录整体覆盖到 dist 同名路径
function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath, { allowEmpty: true })
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    // await task1()
    // await task2()
    // await task3()
    await Promise.all([task1(), task2(), copy('pages/privacy'), copy('utils')])
    resolve()
  })
}

module.exports.act = act
