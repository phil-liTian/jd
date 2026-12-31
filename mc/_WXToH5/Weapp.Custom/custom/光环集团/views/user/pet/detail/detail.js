const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { getPetDetail, savePet, deletePet, getTagList } = require('../../../../extra/apis/petApi')
const imageUploadBehavior = require('../../../../extra/behaviors/imageUploadBehavior')

const AGE_LIST = []
for (let i = 0; i <= 30; i++) {
  AGE_LIST.push(i + '岁')
}
AGE_LIST.push('30+')

Page(master.build({
  behaviors: [imageUploadBehavior],

  data: {
    petId: '',
    pet: null,
    form: {
      name: '',
      breedId: null,
      breedName: '',
      type: '',
      gender: '',
      birthday: '',
      weight: '',
      tags: [],
    },
    ageList: AGE_LIST,
    ageIndex: -1,
    tagList: [],
    selectedTagList: [],
    tagSelectVisible: false,
  },

  onLoad(options) {
    if (options.id) {
      this.setData({ petId: options.id })
      this.initPage(options.id)
    }
  },

  async initPage(petId) {
    try {
      const [tagRes, petRes] = await Promise.all([
        getTagList({}),
        getPetDetail({ PetId: petId }),
      ])

      const tagList = tagRes.d && tagRes.d.bizCode === 1 ? tagRes.d.data.list || [] : []
      this.setData({ tagList })

      if (petRes.d && petRes.d.bizCode === 1) {
        const pet = petRes.d.data
        const tagIdMap = {}
        tagList.forEach(t => { tagIdMap[String(t.id)] = t })
        const selectedTagList = (pet.tags || []).map(id => tagIdMap[String(id)]).filter(Boolean)
        const tagIds = selectedTagList.map(t => t.id)
        let ageIndex = -1
        if (pet.birthday) {
          const age = new Date().getFullYear() - parseInt(pet.birthday.split('-')[0])
          ageIndex = age < 0 ? 0 : age >= 31 ? 31 : age
        }
        this.setData({
          pet,
          form: {
            name: pet.name || '',
            breedId: pet.breedId,
            breedName: pet.breedName || '',
            type: pet.type || '',
            gender: pet.gender || 'boy',
            birthday: pet.birthday || '',
            weight: pet.weight != null ? String(pet.weight) : '',
            tags: tagIds,
          },
          selectedTagList,
          ageIndex,
        })
      }
    } catch (e) {
      wx.showToast({ title: '加载失败', icon: 'none' })
    }
  },

  async onEditAvatar() {
    try {
      const result = await this.chooseAndUploadSingleImage()
      this.setData({
        'pet.avatar': result.path,
        'pet.avatarFilePath': result.filePath,
      })
    } catch (e) {
      console.error('上传图片失败:', e)
      if (e.errMsg && !e.errMsg.includes('cancel')) {
        wx.showToast({ title: '上传失败', icon: 'none' })
      }
    }
  },

  onNameInput(e) {
    this.setData({ 'form.name': e.detail.value })
  },

  onWeightInput(e) {
    this.setData({ 'form.weight': e.detail.value })
  },

  onAgeChange(e) {
    const index = Number(e.detail.value)
    const yearsAgo = index >= 31 ? 31 : index
    const birthYear = new Date().getFullYear() - yearsAgo
    this.setData({ ageIndex: index, 'form.birthday': `${birthYear}-01-01` })
  },

  onTagTap(e) {
    const tagId = e.currentTarget.dataset.id
    const tags = this.data.form.tags.filter(id => id !== tagId)
    const selectedTagList = this.data.selectedTagList.filter(t => t.id !== tagId)
    this.setData({ 'form.tags': tags, selectedTagList })
  },

  onTagSelectOpen() {
    this.setData({ tagSelectVisible: true })
  },

  onTagSelectConfirm(e) {
    const tagIds = e.detail.tags
    const tagIdMap = {}
    this.data.tagList.forEach(t => { tagIdMap[t.id] = t })
    const selectedTagList = tagIds.map(id => tagIdMap[id]).filter(Boolean)
    this.setData({ 'form.tags': tagIds, selectedTagList, tagSelectVisible: false })
  },

  onTagSelectClose() {
    this.setData({ tagSelectVisible: false })
  },

  onRemoveTag(e) {
    const tagId = e.currentTarget.dataset.id
    const tags = this.data.form.tags.filter(id => id !== tagId)
    const selectedTagList = this.data.selectedTagList.filter(t => t.id !== tagId)
    this.setData({ 'form.tags': tags, selectedTagList })
  },

  onAddTag() {
    const { domain, mallId } = getApp().globalData
    const url = `${domain}a/custom/${mallId}/gh/petEdit?id=${this.data.petId}`
    common.goRoutePage(url)
  },

  async onSave() {
    try {
      wx.showLoading({ title: '保存中...' })
      const { name, breedId, breedName, type, gender, birthday, weight } = this.data.form
      const res = await savePet({
        Id: Number(this.data.petId),
        Name: name,
        BreedId: breedId,
        BreedName: breedName,
        Type: type,
        Gender: gender,
        Birthday: birthday,
        Weight: weight !== '' ? Number(weight) : undefined,
        Tags: this.data.form.tags,
        Avatar: this.data.pet.avatarFilePath || this.data.pet.avatar || '',
      })
      wx.hideLoading()
      if (res.d && res.d.bizCode === 1) {
        wx.showToast({ title: '保存成功' })
      } else {
        wx.showToast({ title: res.d && res.d.msg || '保存失败', icon: 'none' })
      }
    } catch (e) {
      wx.hideLoading()
      wx.showToast({ title: '保存失败', icon: 'none' })
    }
  },

  async onDelete() {
    const res = await wx.showModal({
      title: '提示',
      content: `确定要解除「${this.data.pet.name}」的认证吗？`,
    })
    if (res.confirm) {
      try {
        const delRes = await deletePet({ PetId: Number(this.data.petId) })
        if (delRes.d && delRes.d.bizCode === 1) {
          wx.showToast({ title: '已解除认证' })
          setTimeout(() => wx.navigateBack(), 1500)
        } else {
          wx.showToast({ title: delRes.d && delRes.d.msg || '操作失败', icon: 'none' })
        }
      } catch (e) {
        wx.showToast({ title: '操作失败', icon: 'none' })
      }
    }
  },
}))
