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


function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('views/home'),copy('views/user/right'), copy('views/user/components'),copy('views/user/point')])
    resolve()
  })
}

module.exports.act = act
