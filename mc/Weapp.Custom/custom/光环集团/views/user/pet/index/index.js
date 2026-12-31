const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { getPetList, deletePet, getTagList } = require('../../../../extra/apis/petApi')

Page(master.build({
  data: {
    petList: [],
    tagMap: {},
    loading: true,
  },

  onLoad() {
    this.loadTags().then(() => this.loadPets())
  },

  onShow() {
    if (this.tagsLoaded) {
      this.loadPets()
    }
  },

  async loadTags() {
    try {
      const res = await getTagList({})
      if (res.d && res.d.bizCode === 1) {
        const tagMap = {}
        ;(res.d.data.list || []).forEach(t => { tagMap[String(t.id)] = t.name })
        this.setData({ tagMap })
      }
    } catch (e) {}
    this.tagsLoaded = true
  },

  async loadPets() {
    try {
      const res = await getPetList({})
      if (res.d && res.d.bizCode === 1) {
        const tagMap = this.data.tagMap
        const currentYear = new Date().getFullYear()
        const list = (res.d.data.list || []).map(pet => {
          const tagNames = (pet.tags || []).map(t => tagMap[t] || t)
          let ageText = '未知'
          if (pet.birthday) {
            const age = currentYear - parseInt(pet.birthday.split('-')[0])
            ageText = age >= 0 ? age + '岁' : '未知'
          }
          return { ...pet, tagNames, ageText }
        })
        this.setData({ petList: list, loading: false })
      } else {
        this.setData({ loading: false })
      }
    } catch (e) {
      this.setData({ loading: false })
    }
  },

  onAddPet() {
    const { domain, mallId } = getApp().globalData
    const url = `${domain}a/custom/${mallId}/gh/petEdit`
    common.goRoutePage(url)
  },

  onPetDetail(e) {
    const pet = e.currentTarget.dataset.pet
    const { domain, mallId } = getApp().globalData
    const url = `${domain}a/custom/${mallId}/gh/petDetail?id=${pet.id}`
    common.goRoutePage(url)
  },

  async onUnbind(e) {
    const pet = e.currentTarget.dataset.pet
    const res = await wx.showModal({
      title: '提示',
      content: `确定要解除「${pet.name}」的认证吗？`,
    })
    if (res.confirm) {
      try {
        const delRes = await deletePet({ PetId: pet.id })
        if (delRes.d && delRes.d.bizCode === 1) {
          wx.showToast({ title: '已解除认证' })
          this.loadPets()
        } else {
          wx.showToast({ title: delRes.d && delRes.d.msg || '操作失败', icon: 'none' })
        }
      } catch (e) {
        wx.showToast({ title: '操作失败', icon: 'none' })
      }
    }
  },
}))
