const {src, dest} = require('gulp')
var through = require('through2')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/obc/index_c/*`], {allowEmpty: true})
      .pipe(dest('dist/views/user/obc/index'))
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
    //await Promise.all([task1(), copy('views/user/obc')])
    resolve()
  })
}

module.exports.act = act
