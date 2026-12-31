import { getPetBreedList } from '../../apis/petApi'

Component({
  properties: {
    visible: {
      type: Boolean,
      value: false,
    },
  },
  data: {
    activeTab: 'dog',
    breedList: [],
    allBreeds: [],
    selectedId: null,
    selectedBreed: null,
    customBreedMap: { dog: '', cat: '', other: '' },
    currentTabCustom: '',
    customSelectedTab: '',
    customInputVisible: false,
    customInputValue: '',
  },
  observers: {
    visible(val) {
      if (val && this.data.allBreeds.length === 0) {
        this.loadBreeds()
      }
    },
  },
  methods: {
    async loadBreeds() {
      try {
        const res = await getPetBreedList({})
        if (res.d && res.d.bizCode === 1) {
          const breeds = res.d.data.list || []
          this.setData({
            allBreeds: breeds,
            breedList: breeds.filter(b => b.type === 'dog'),
          })
        }
      } catch (e) {
        console.error('[pet-breed-select] loadBreeds error:', e)
      }
    },
    onTabChange(e) {
      const tab = e.currentTarget.dataset.tab
      const breedList = tab === 'other' ? [] : this.data.allBreeds.filter(b => b.type === tab)
      this.setData({
        activeTab: tab,
        breedList,
        currentTabCustom: this.data.customBreedMap[tab],
      })
    },
    onSelect(e) {
      const breed = e.currentTarget.dataset.breed
      this.setData({ selectedId: breed.id, selectedBreed: breed, customSelectedTab: '' })
    },
    onCustomBreed() {
      this.setData({
        customInputVisible: true,
        customInputValue: this.data.currentTabCustom,
      })
    },
    onCustomInput(e) {
      this.setData({ customInputValue: e.detail.value })
    },
    onCustomInputConfirm() {
      const name = this.data.customInputValue.trim()
      if (!name) {
        wx.showToast({ title: '请输入品种名称', icon: 'none' })
        return
      }
      const { activeTab } = this.data
      this.setData({
        [`customBreedMap.${activeTab}`]: name,
        currentTabCustom: name,
        selectedId: null,
        selectedBreed: { id: null, name, type: activeTab },
        customSelectedTab: activeTab,
        customInputVisible: false,
        customInputValue: '',
      })
    },
    onCustomInputCancel() {
      this.setData({ customInputVisible: false, customInputValue: '' })
    },
    onConfirm() {
      const { selectedBreed } = this.data
      if (!selectedBreed) {
        wx.showToast({ title: '请选择品种', icon: 'none' })
        return
      }
      this.triggerEvent('select', { id: selectedBreed.id, name: selectedBreed.name, type: selectedBreed.type })
    },
    onClose() {
      this.setData({ selectedId: null, selectedBreed: null, customSelectedTab: '' })
      this.triggerEvent('close')
    },
  },
})
