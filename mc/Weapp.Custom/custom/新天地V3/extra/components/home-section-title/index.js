import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    titleIcon: { type: String, value: '' },
    titleCn: { type: String, value: '' },
    titleEn: { type: String, value: '' },
    showMore: { type: Boolean, value: true },
    moreType: { type: Number, value: 1 },
  },
  methods: {
    onMoreTap () {
      this.triggerEvent('moretap')
    },
  },
})
