const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL


function task1() {
  return new Promise(async resolve => {
     aibeeBin = require(path.join(_root, '/custom/aibee_sdk/bin'))
     await aibeeBin.act('JNHYC_SD','JNHYC_SD','473')
    resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    await Promise.all([task1()])
    resolve()
  })
}

module.exports.act = act
