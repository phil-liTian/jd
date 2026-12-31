const fs = require('fs-extra')

// 任务1
function task1 () {
  // 将dist/utils/route/routes 中  url = `${temp_url}?${params1.toString()}` 改成 url = `${temp_url}?${ decodeURIComponent(params1.toString()) }`
  return new Promise(resolve => {
    const filePath = 'dist/utils/route/route.js'
    let routeContent = fs.readFileSync(filePath, 'utf8')
    routeContent = routeContent
      .replace('const goRoutePage = async (url, routeType, useH5, needAuth)', 'const goRoutePage = async (url, routeType, useH5, needAuth, urlParamsToStringDecode)')
      .replace(
        '`${temp_url}?${params1.toString()}`',
        'urlParamsToStringDecode? `${temp_url}?${ decodeURIComponent(params1.toString()) }` : `${temp_url}?${params1.toString()}`'
      )
    fs.writeFileSync(filePath, routeContent, 'utf8')
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    await task1()
    resolve()
  })
}

module.exports.act = act
