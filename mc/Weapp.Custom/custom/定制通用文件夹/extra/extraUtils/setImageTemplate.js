import  common from '../../utils/common'
export function setImages (data, imageKeys){
  const images = imageKeys.reduce((acc, key) => {
    if(data[key]) {
      acc[key] = common.formatImgUrl(data[key], null, null, 1, 100, '_raw')
    }
    return acc
  }, {})
  return {
    ...data,
    ...images,
  }
}
export function setOnlyImages (data, imageKeys){
  const images = imageKeys.reduce((acc, key) => {
    acc[key] = common.formatImgUrl(data[key], null, null, 1, 100, '_raw')
    return acc
  }, {})
  return {
    ...images,
  }
}
