import { isContentId } from '../index/index.util'

function asText (value) {
  return typeof value === 'string' ? value.trim() : ''
}

export function normalizeBuildings (list, version) {
  if (!Array.isArray(list) || list.some(item => !item || typeof item !== 'object' || Array.isArray(item))) {
    throw new Error('写字楼栋列表数据格式异常')
  }
  // 保留服务端排序，业务 ID 保持字符串，避免 Java long 精度丢失
  return list.map((item, index) => ({
    officeBuildingId: item.officeBuildingId,
    key: `building-${version}-${index}`,
    imageKey: `building-${version}-${index}`,
    name: asText(item.name) || '未命名楼栋',
    nameEn: asText(item.nameEn),
    desc: asText(item.desc),
    listImage: asText(item.listImage),
    canViewDetail: isContentId(item.officeBuildingId),
  }))
}
