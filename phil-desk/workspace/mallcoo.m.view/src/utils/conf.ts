interface envconfig {
  env: string
  host: string
  domain: string
  img_domain: string
}
function getEnvConfig(): envconfig {
  const conf = { develop: '-t', pre: '-p', production: '' }
  let env = 'develop'
  let host = ''
  let domain = '/'
  let img_domain = ''

  const p = window.location.hostname
  if (p.includes('m.mallcoo.cn')) {
    env = 'production'
  } else if (p.includes('m-t')) {
    env = 'develop'
  } else if (p.includes('-p')) {
    env = 'pre'
  }

  host = `m${conf[env]}.mallcoo.cn`
  domain = `https://m${conf[env]}.mallcoo.cn`
  img_domain = `https://i1${conf[env]}.mallcoo.cn`

  return {
    env,
    host,
    domain,
    img_domain,
  }
}
export default { getEnvConfig }
