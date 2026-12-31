// 领取券专享筛选行组件
// 内部维护 UI 状态（展开/选中/标题），通过事件把语义结果抛给页面：
// - change: { actLabel, sort } 专享标签变化 / 排序变化时触发
// - add: 点击「添加券」时触发
Component({
  properties: {
    // 你的专享下拉选项（默认与活动列表口径一致）
    options: {
      type: Array,
      value: [
        { key: '', label: '默认' },
        { key: '业主专享', label: '业主专享' },
        { key: '办公专享', label: '办公专享' },
        { key: '黑金专享', label: '黑金专享' },
        // { key: '白金+专享', label: '白金+专享' },
        // { key: '金卡+专享', label: '金卡+专享' },
      ],
    },
    // 初始专享标签（由页面传入，仅用于初始化 UI 选中态，不触发 change 事件）
    initActLabel: {
      type: String,
      value: '',
    },
  },

  data: {
    exclusiveActive: true, // 「全部」是否选中（重置态）
    actLabel: '', // 当前专享标签，'' 表示不过滤
    exclusiveTitle: '你的专享', // 「你的专享」按钮显示文案
    exclusiveOpen: false, // 下拉是否展开
    sortNewest: false, // 「最新上架」是否激活（激活→Sort=1 倒序）
  },

  lifetimes: {
    attached () {
      var initLabel = this.data.initActLabel
      if (initLabel) {
        var opt = this.data.options.find(function (item) { return item.key === initLabel })
        this.setData({
          exclusiveActive: false,
          actLabel: initLabel,
          exclusiveTitle: opt ? opt.label : initLabel,
        })
      }
    },
  },

  methods: {
    // 抛出筛选变更（专享标签 + 排序）
    emitChange () {
      const { actLabel, sortNewest } = this.data
      this.triggerEvent('change', { actLabel: actLabel, sort: sortNewest ? 1 : 0 })
    },
    // 「全部」：重置专享
    onAllTap () {
      if (this.data.exclusiveActive) return
      this.setData({
        exclusiveActive: true,
        actLabel: '',
        exclusiveTitle: '你的专享',
        exclusiveOpen: false,
      })
      this.emitChange()
    },
    // 「你的专享」：展开/收起下拉
    onExclusiveTap () {
      this.setData({ exclusiveOpen: !this.data.exclusiveOpen })
    },
    // 点击遮罩关闭下拉
    onExclusiveClose () {
      this.setData({ exclusiveOpen: false })
    },
    // 下拉选项点击
    onOptionTap (e) {
      const { key } = e.currentTarget.dataset
      // 选「默认」等同重置专享
      if (!key) {
        this.setData({
          exclusiveActive: true,
          actLabel: '',
          exclusiveTitle: '你的专享',
          exclusiveOpen: false,
        })
        this.emitChange()
        return
      }
      const opt = this.data.options.find(item => item.key === key)
      this.setData({
        exclusiveActive: false,
        actLabel: key,
        exclusiveTitle: opt ? opt.label : '你的专享',
        exclusiveOpen: false,
      })
      this.emitChange()
    },
    // 「最新上架」：切换排序
    onSortTap () {
      this.setData({ sortNewest: !this.data.sortNewest })
      this.emitChange()
    },
    // 「添加券」：抛事件由页面处理
    onAddTap () {
      this.triggerEvent('add')
    },
  },
})
