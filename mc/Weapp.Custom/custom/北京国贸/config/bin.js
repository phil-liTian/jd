const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`])
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/newPackage/gift/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/newPackage/gift/components'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('views'), copy('components'), task1()])
    resolve()
  })
}

module.exports.act = act
