import config from './config'

export function getConfigUrl(url, options = {}) {
  const project_id = options.project_id || options.group || config.group;
  const _group = options.group || config.group;
  const place_id = options.place_id || config.place_id;
  const paramsStr = Object.keys(options)
    .filter(key => options[key] !== undefined && !["project_id", "group", "place_id"].includes(key))
    .map(key => `${key}=${options[key]}`)
    .join("&")
  const redirectUrl = encodeURIComponent(`${url}?${paramsStr}`)
  return `/aibee-vr/pages/config/index?project_id=${project_id}&group=${_group}&place_id=${place_id}&redirect=${redirectUrl}`
}