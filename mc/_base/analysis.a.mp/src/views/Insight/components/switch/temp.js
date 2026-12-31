import comJs from '@/components/search/com.js'

const tempJs = {
  async attributeTagGroupData(_this) {
    const paramgroup = {
      groups: [],
      source: 'entity',
      eventIds: ['user'],
    }
    const groupData = await comJs.getgroupData(_this, paramgroup, 'Group')
    return groupData
  },
}
export default tempJs
