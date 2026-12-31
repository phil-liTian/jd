const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL


function abiee () {
  return new Promise(async resolve => {
     aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
     await aibeeBin.act('HQG_CZ_V3','HQG_CZ_V3','721')
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    Promise.all([abiee()]).then(() => {
      resolve()
    })
  })
}

module.exports.act = act
