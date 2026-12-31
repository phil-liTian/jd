const fs = require('fs-extra')
const { src, dest } = require('gulp')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/shop/detail/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/shop/detail'))
      .on('end', resolve)
  })
}

function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/shopping/user/shoppingcart/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/shopping/user/shoppingcart'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(),task2()])
    resolve()
  })
}

module.exports.act = act
