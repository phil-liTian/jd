const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copyAppJs () {
  return new Promise(resolve => {
    src(`./custom/${customRoot}/app.js`)
      .pipe(dest('dist')).on('end', resolve)}
  )
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copyAppJs()])
    resolve()
  })
}

module.exports.act = act
