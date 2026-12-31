const fs = require('fs-extra')


function hideUnBindCard () {
  return new Promise(resolve => {
    let wxss = fs.readFileSync('dist/views/park/BindCar/BindCarManageV2.wxss', 'utf8')
    let scss = fs.readFileSync('dist/views/park/BindCar/BindCarManageV2.scss', 'utf8')
    wxss += '.untiedbtn {display:none!important;}'
    scss += '.untiedbtn {display:none!important;}'
    fs.writeFileSync('dist/views/park/BindCar/BindCarManageV2.wxss', wxss, 'utf8')
    fs.writeFileSync('dist/views/park/BindCar/BindCarManageV2.scss', scss, 'utf8')
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([hideUnBindCard()])
    resolve()
  })
}

module.exports.act = act
