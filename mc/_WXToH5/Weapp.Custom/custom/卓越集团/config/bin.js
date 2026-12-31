const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL


function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/shopping/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/shopping/components'))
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
    await Promise.all([task1(), copy('views/home'), copy('pages'),copy('utils')])
    resolve()
  })
}

module.exports.act = act
