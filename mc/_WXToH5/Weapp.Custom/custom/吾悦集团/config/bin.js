const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/right/privilege/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/right/privilege'))
      .on('end', resolve)
  })
}
function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/components'))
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
