const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const envLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = envLocal.MALL

// function taskComponents () {
//   return new Promise(resolve => {
//     src([`./custom/${customRoot}/components/**/*`], { allowEmpty: true })
//       .pipe(dest('dist/components'))
//       .on('end', resolve)
//   })
// }
function taskUtilsPage () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/utils/page/**/*`], { allowEmpty: true })
      .pipe(dest('dist/utils/page'))
      .on('end', resolve)
    
  })
}
function taskTemplate () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/template/**/*`], { allowEmpty: true })
      .pipe(dest('dist/template'))
      .on('end', resolve)
  })
}
function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`])
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([taskTemplate(), copy('utils'), copy('components'), copy('views/park/ParkFee'), copy('views/park/apis')])
    resolve()
  })
}

module.exports.act = act
