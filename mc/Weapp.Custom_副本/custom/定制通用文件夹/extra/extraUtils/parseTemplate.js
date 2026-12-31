export default function parseTemplate (item, keyList) {
  return keyList.reduce((res, key) => {
    res[key] = item?.property?.[key]?.value
    return res
  }, {
    name: item?.name,
    url: item?.linkConfig?.url,
  })
}
