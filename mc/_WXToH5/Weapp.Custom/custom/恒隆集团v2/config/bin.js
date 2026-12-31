const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL


function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
        .pipe(dest('dist/components'))
        .on('end', resolve)
  })
}

function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/**/*`], { allowEmpty: true })
        .pipe(dest('dist/views/user'))
        .on('end', resolve)
  })
}

function copyUtils () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/utils/**/*`], { allowEmpty: true })
      .pipe(dest('dist/utils'))
      .on('end', resolve)
  })
}



function task3 () {
  return new Promise(resolve => {
    function test1 () {
      src([`./custom/${customRoot}/views/shop/assets/*`], { allowEmpty: true })
        .pipe(dest('dist/views/shop/assets'))
        .on('end', resolve)
    }
    test1()
  })
}

function articleView () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/article/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/article'))
      .on('end', resolve)
  })
}

function task4 () {
  return new Promise(resolve => {
    const packageObj = fs.readJsonSync('dist/app.json')
    packageObj.window.navigationBarTextStyle = 'white'
    fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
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
    await Promise.all([task1(), task2(), task3(),task4(),copyUtils(),articleView(),copy('views/lipstickmachine'),copy('views/index'), copy('views/park')])
    resolve()
  })
}

module.exports.act = act
