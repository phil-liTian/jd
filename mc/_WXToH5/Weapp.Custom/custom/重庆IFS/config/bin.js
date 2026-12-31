const { src, dest} = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

// 任务1 搬动park到主包
function task1 () {
  return new Promise(resolve => {
    function parkTask1 () {
      src([`./custom/${customRoot}/views/park/assets/wxss/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park/assets/wxss'))
        .on('end', parkTask2)
    }
    function parkTask2 () {
      src([`./custom/${customRoot}/views/park/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park'))
        .on('end', parkTask3)
    }
    function parkTask3 () {
      src([`./custom/${customRoot}/views/park/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/park/components'))
        .on('end', resolve)
    }
    parkTask1()
  })
}



// 任务2 搬动shop到主包
function task2 () {
  return new Promise(resolve => {
    function shopTask () {
      src([`./custom/${customRoot}/views/shop/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/shop/components'))
        .on('end', resolve)
    }
    shopTask()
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
    await Promise.all([task1(), copy('components/mc-popad'), copy('pages/privacy')])
    resolve()
  })
}

module.exports.act = act
