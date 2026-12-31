const { src, dest } = require('gulp')
var through = require('through2')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1 () {
  const filePath = 'dist/extra/config/custom_msg.js'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/utils/config'))
      .on('end', resolve)
  })
}
function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/identity/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages/identity'))
      .on('end', resolve)
  })
}


function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(), task2()])
    resolve()
  })
}

module.exports.act = act
