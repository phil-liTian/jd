const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { savePet, getPetDetail, getTagList, getPetAgreement } = require('../../../../extra/apis/petApi')
const imageUploadBehavior = require('../../../../extra/behaviors/imageUploadBehavior')

const AGE_LIST = []
for (let i = 0; i <= 30; i++) {
  AGE_LIST.push(i + '岁')
}
AGE_LIST.push('30+')

Page(master.build({
  behaviors: [imageUploadBehavior],

  data: {
    isEdit: false,
    petId: '',
    form: {
      name: '',
      breedId: null,
      breedName: '',
      type: '',
      gender: 'boy',
      birthday: '',
      avatar: '',
      avatarFilePath: '',
      weight: '',
      tags: [],
    },
    ageList: AGE_LIST,
    ageIndex: -1,
    tagList: [],
    selectedTagList: [],
    agreed: false,
    agreementTitle: '',
    breedModalVisible: false,
    tagSelectVisible: false,
    canSubmit: false,
  },

  onLoad(options) {
    if (options.id) {
      this.setData({ isEdit: true, petId: options.id })
    }
    this.initPage(options.id)
  },

  async initPage(petId) {
    try {
      const reqs = [getTagList({}), getPetAgreement({})]
      if (petId) reqs.push(getPetDetail({ PetId: petId }))
      const [tagRes, agreementRes, petRes] = await Promise.all(reqs)

      const tagList = tagRes.d && tagRes.d.bizCode === 1 ? tagRes.d.data.list || [] : []
      const agreementTitle = agreementRes.d && agreementRes.d.bizCode === 1 ? agreementRes.d.data.title || '' : ''
      this.setData({ tagList, agreementTitle })

      if (petRes && petRes.d && petRes.d.bizCode === 1) {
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
          form: {
            name: pet.name || '',
            breedId: pet.breedId,
            breedName: pet.breedName || '',
            type: pet.type || '',
            gender: pet.gender || 'boy',
            birthday: pet.birthday || '',
            avatar: pet.avatar || '',
            avatarFilePath: pet.avatarFilePath || '',
            weight: pet.weight != null ? String(pet.weight) : '',
            tags: tagIds,
          },
          selectedTagList,
          ageIndex,
          agreed: true,
        })
        this.checkCanSubmit()
      }
    } catch (e) {
      wx.showToast({ title: '加载失败', icon: 'none' })
    }
  },

  checkCanSubmit() {
    const { name, breedName, avatar } = this.data.form
    const canSubmit = !!avatar && !!name && !!breedName && this.data.agreed
    this.setData({ canSubmit })
  },

  onNameInput(e) {
    this.setData({ 'form.name': e.detail.value })
    this.checkCanSubmit()
  },

  onWeightInput(e) {
    this.setData({ 'form.weight': e.detail.value })
  },

  onGenderChange(e) {
    this.setData({ 'form.gender': e.currentTarget.dataset.gender })
  },

  onBirthdayChange(e) {
    this.setData({ 'form.birthday': e.detail.value })
  },

  onAgeChange(e) {
    const index = Number(e.detail.value)
    const yearsAgo = index >= 31 ? 31 : index
    const birthYear = new Date().getFullYear() - yearsAgo
    this.setData({ ageIndex: index, 'form.birthday': `${birthYear}-01-01` })
  },

  onBreedTap() {
    this.setData({ breedModalVisible: true })
  },

  onBreedSelect(e) {
    const { id, name, type } = e.detail
    this.setData({
      'form.breedId': id,
      'form.breedName': name,
      'form.type': type,
      breedModalVisible: false,
    })
    this.checkCanSubmit()
  },

  onBreedClose() {
    this.setData({ breedModalVisible: false })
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

  async onAvatarTap() {
    try {
      const result = await this.chooseAndUploadSingleImage()
      this.setData({
        'form.avatar': result.path,
        'form.avatarFilePath': result.filePath,
      })
      this.checkCanSubmit()
    } catch (e) {
      console.error('上传图片失败:', e)
      if (e.errMsg && !e.errMsg.includes('cancel')) {
        wx.showToast({ title: '上传失败', icon: 'none' })
      }
    }
  },

  onAgreeChange() {
    this.setData({ agreed: !this.data.agreed })
    this.checkCanSubmit()
  },

  onAgreementTap() {
    const { domain, mallId } = getApp().globalData
    const url = `${domain}a/custom/${mallId}/gh/petAgreement`
    common.goRoutePage(url)
  },

  async onSubmit() {
    if (!this.data.canSubmit) return
    try {
      wx.showLoading({ title: '提交中...' })
      const { name, breedId, breedName, type, gender, birthday, avatar, avatarFilePath, weight } = this.data.form
      const params = {
        Name: name,
        BreedId: breedId,
        BreedName: breedName,
        Type: type,
        Gender: gender,
        Birthday: birthday,
        Avatar: avatarFilePath || avatar,
        Weight: weight !== '' ? Number(weight) : undefined,
        Tags: this.data.form.tags,
      }
      if (this.data.isEdit) {
        params.Id = Number(this.data.petId)
      }
      const res = await savePet(params)
      wx.hideLoading()
      if (res.d && res.d.bizCode === 1) {
        wx.showToast({ title: this.data.isEdit ? '保存成功' : '认证成功' })
        setTimeout(() => {
          wx.navigateBack()
        }, 1500)
      } else {
        wx.showToast({ title: res.d && res.d.msg || '提交失败', icon: 'none' })
      }
    } catch (e) {
      wx.hideLoading()
      wx.showToast({ title: '提交失败', icon: 'none' })
    }
  },
}))
