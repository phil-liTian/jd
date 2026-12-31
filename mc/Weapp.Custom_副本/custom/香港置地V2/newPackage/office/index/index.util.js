import { normalizeRichContent } from '../../apartment/Index/index.api'

export function isContentId (id) {
  return typeof id === 'string' && /^[1-9]\d*$/.test(id) &&
    (id.length < 19 || (id.length === 19 && id <= '9223372036854775807'))
}

function asText (value) {
  return typeof value === 'string' ? value.trim() : ''
}

function asList (value, label) {
  if (value === undefined || value === null) return []
  if (!Array.isArray(value) || value.some(item => !item || typeof item !== 'object' || Array.isArray(item))) {
    throw new Error(`${label}数据格式异常`)
  }
  return value
}

function normalizeCard (item, index, prefix) {
  const card = {
    ...item,
    key: `${prefix}-${index}`,
    imageKey: `${prefix}-${index}`,
    name: asText(item.name),
    nameEn: asText(item.nameEn),
    subtitle: asText(item.subtitle),
    listImage: asText(item.listImage),
  }
  return card
}

export function normalizeOffice (detail, id, kind = 'office') {
  const idField = kind === 'office' ? 'officeId' : 'officeBuildingId'
  if (!detail || typeof detail !== 'object' || Array.isArray(detail) || detail[idField] !== id) {
    throw new Error(kind === 'office' ? '办公项目详情数据格式异常' : '写字楼栋详情数据格式异常')
  }
  const headerImages = detail.headerImages === undefined || detail.headerImages === null ? [] : detail.headerImages
  if (!Array.isArray(headerImages) || headerImages.some(item => typeof item !== 'string')) {
    throw new Error('头部图片数据格式异常')
  }
  const office = {
    ...detail,
    name: asText(detail.name),
    nameEn: asText(detail.nameEn),
    logo: asText(detail.logo),
    headerImages: headerImages.map(asText).filter(Boolean),
    phone: asText(detail.phone),
    email: asText(detail.email),
    address: asText(detail.address),
    desc: asText(detail.desc),
    videoUrl: asText(detail.videoUrl),
    spaces: asList(detail.spaces, '空间列表').map((item, index) => normalizeCard(item, index, 'space')),
    spaceContent: normalizeRichContent(detail.spaceContent),
    tags: asList(detail.tags, '标签').map((item, index) => ({ ...item, key: item.tagId || `tag-${index}`, tagName: asText(item.tagName) })),
  }
  if (kind === 'office') {
    // C-10 楼栋摘要没有副标题，不使用设计示例“优质办公环境”补齐
    office.buildings = asList(detail.officeBuildingList, '写字楼栋列表').map((item, index) => {
      const building = normalizeCard(item, index, 'building')
      building.subtitle = ''
      return building
    })
  } else {
    office.contactSalesEnabled = detail.contactSalesEnabled !== false
    office.facilities = asList(detail.facilities, '可用设施列表').map((item, index) => {
      const facility = {
        ...normalizeCard(item, index, 'facility'),
        desc: asText(item.desc),
        content: normalizeRichContent(item.content),
      }
      facility.hasDetail = Boolean(facility.listImage || facility.subtitle || facility.desc || facility.content)
      return facility
    })
  }
  return office
}
