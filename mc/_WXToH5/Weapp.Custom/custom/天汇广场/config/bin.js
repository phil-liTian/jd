const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))

      .on('end', resolve)
  })
}
function copyExchangePoints () {
  const filePath = './custom/天环广场/views/user/exchangePoint/**/*'
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`, '!**/options.js'])
      .pipe(dest('dist/views/user/exchangePoint'))
      .on('end', resolve)
  })
}



function act () {
  return new Promise(async resolve => {
    await copy('views')
    await Promise.all([copy('utils') ,copyExchangePoints()])
    resolve()
  })
}

module.exports.act = act
