/*
 * 以下代码主要用于演示如何将链接转换为实际目标地址（以便恰当地选择跳转方法/申请添加白名单），亦可用作开发辅助工具
 * 代码运行需要 Node.js 环境
 */

const https = require('https')
const http = require('http')

const parseQuery = (str) => {
  var ret = {}
  str.split('&').forEach((s) => {
    var p = s.includes('=') ? s.indexOf('=') : s.length
    ret[decodeURIComponent(s.slice(0, p))] = decodeURIComponent(s.slice(p + 1))
  })
  return ret
}
// 将跳转链接解析为实际目标地址
// 返回 Promise
//  - 解析成功：resolve({ result, trace })，result 为目标地址，trace 为中间结果
//  - 解析失败：resolve({ error, trace })，error 为错误信息，trace 为中间结果
export function getRealTarget(url) {
  const getLocation = (url) =>
    new Promise((resolve, reject) => {
      if (!/^https?:\/\/(ur|m)\.alipay\.com/i.test(url)) {
        return resolve(url)
      }
      const req = (url.startsWith('https:') ? https : http).request(
        url,
        {
          method: 'HEAD',
          timeout: 1000,
        },
        (res) => {
          res.resume()
          const status = res.statusCode
          if (status == 301 || status == 302) {
            resolve(res.headers.location)
          } else {
            resolve(url)
          }
        }
      )
      req.setTimeout(500, () => req.abort())
      req.on('error', reject)
      req.end()
    })

  const getParams = (url) => {
    const params = {}
    var query = parseQuery(url.slice(url.indexOf('?') + 1))
    for (var k in query) {
      var v = query[k]
      if (k === 'url') {
        v = decodeURIComponent(query[k])
      }
      params[k] = v
    }
    return params
  }

  const onlyHasKeys = (obj, keys) => {
    const kset = new Set(keys)
    for (let key in obj) {
      if (!kset.has(key)) {
        return false
      }
    }
    return true
  }

  const trace = []
  const fail = (msg, last) => {
    trace.push(last)
    return Promise.resolve({ error: msg, trace })
  }
  const success = () => {
    return Promise.resolve({ result: trace[trace.length - 1], trace })
  }

  const resolveUrl = (url) => {
    if (trace.indexOf(url) < 0) {
      trace.push(url)
    } else {
      return fail('redirect loop', url)
    }
    if (url.startsWith('https://ds.alipay.com/?scheme=') || url.startsWith('https://render.alipay.com/p/s/i/?scheme=')) {
      const { scheme } = getParams(url)
      if (scheme.startsWith('alipays://')) {
        return resolveUrl(scheme)
      } else {
        return fail('no scheme in url', scheme)
      }
    }
    if (url.startsWith('https://m.alipay.com/') || url.startsWith('https://ur.alipay.com/')) {
      return getLocation(url).then((location) => {
        return location == url ? success() : resolveUrl(location)
      })
    }
    if (url.startsWith('alipays://')) {
      const params = getParams(url)
      if (params.appId == '20000067' && onlyHasKeys(params, ['appId', 'url'])) {
        if (/^https?:\/\//.test(params.url)) {
          return resolveUrl(params.url)
        }
        return fail('no url in scheme', params.url)
      }
      if (/^\d{16}$/.test(params.appId) && onlyHasKeys(params, ['appId', 'page', 'query'])) {
        const { appId, page, query } = params
        trace.push(
          JSON.parse(
            JSON.stringify({
              appId,
              path: page || void 0,
              query: query ? getParams('x:?' + query) : void 0,
            })
          )
        )
        return success()
      }
    }
    return success()
  }

  return resolveUrl(url)
}

// 调用示例：解析 URL
// getRealTarget('https://ur.alipay.com/1AjU8c').then(console.log)

// 调用示例：解析 scheme
// getRealTarget('alipays://platformapi/startapp?appId=2021002143614743&page=pages/index/index').then(console.log)

// 将 scheme 转换成 navigateMiniProgram 可接受的参数
// 注意：此代码主要用来说明转换逻辑，可作为线下工具使用，不建议直接用于线上

export function schemeToParams(scheme) {
  var params = {}
  var query = parseQuery(scheme.slice(scheme.indexOf('?') + 1))
  for (var k in query) {
    var v = query[k]
    // if (k === 'appId') {
    //   if (v.length !== 16) {
    //     console.log(`! 非 16 位 appId '${v}'`)
    //     params = null
    //     break
    //   }
    // } else
    if (k == 'page') {
      k = 'path'
    } else if (k == 'query') {
      v = parseQuery(v)
    }
    //  else {
    //   console.log(`! 不支持参数 '${k}' `)
    //   params = null
    //   break
    // }
    params[k] = v
  }
  // if (!params) {
  //   console.log(`! 请使用 my.ap.navigateToAlipayPage() 跳转 '${scheme}'`)
  // }
  return params
}

/*
 * 以下代码主要用于演示如何针对跳转目标选择跳转方法，亦可用作开发辅助工具
 */

// 生成跳转代码
// 参数 target，接受附录 1 中的 getRealTarget(url) 得到的 result，两种形式：
//  - 字符串: url 或 scheme
//  - Object: { appId, path, query }
// 返回的代码中包含的错误处理，其中 console.log 打印的信息供开发者参考
export function generateCode(target) {
  var prep, api, params, fail
  if (typeof target == 'string') {
    prep = `var targetUrl = ${JSON.stringify(target)};\n`
    api = 'my.ap.navigateToAlipayPage'
    params = { path: target.startsWith('alipays://') ? '${targetUrl}' : '${encodeTargetUrl}' }
    if (!target.startsWith('https://render.alipay.com/p/')) {
      params.fail = '${fail}'
    }
    fail =
      target.startsWith('alipays://') || /^https:\/\/[^\/]+\.alipay\.com\//.test(target)
        ? (res) => {
            console.log('navigateToAlipayPage 失败。目标地址', targetUrl, '未加白，请联系合作的支付宝业务人员')
            my.showToast({ content: '跳转失败' })
          }
        : (res) => {
            console.log('navigateToAlipayPage 失败。目标地址', targetUrl, '未加白，请考虑使用 web-view 组件或联系合作的支付宝业务人员')
            my.showToast({ content: '跳转失败' })
          }
  } else {
    if (!target.appId || target.appId.length != 16) {
      throw new Error('navigateToMiniProgram 只支持 16 位 appId')
    }
    prep = ''
    api = 'my.navigateToMiniProgram'
    params = { ...target, fail: '${fail}' }
    fail = (res) => {
      if (res.error == 30) {
        my.alert({ content: '目标小程序设置了不允许跳转' })
      } else {
        console.log('navigateToMiniProgram 失败，目标 appId 无效或网络暂不可用')
        my.showToast({ content: '跳转失败' })
      }
    }
  }
  return `${prep}${api}(${JSON.stringify(params, null, 2)});`
    .replace('"${targetUrl}"', 'targetUrl')
    .replace('"${encodeTargetUrl}"', 'encodeURIComponent(targetUrl)')
    .replace('"${fail}"', fail ? fail.toString().replace(/^  /gm, '') : '')
}
