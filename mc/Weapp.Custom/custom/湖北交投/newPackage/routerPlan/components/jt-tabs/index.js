Component({
  properties: {
    newTabs: {
      type: Boolean,
      value: false
    },
    dataList: {
      type: Array,
      value: []
    },
    active: {
      type: String,
      value: '0'
    }
  },

  data: {
    tabList: [],
    ishasTitle: false
  },

  observers: {
    'active': function(active) {
      const item = this.data.tabList.find(item => item.name == active);
      if (item) {
        this.triggerEvent('change', { name: item.name, title: item.title });
      }
    }
  },

  lifetimes: {
    attached() {
      // this.initTabList();
    }
  },

  methods: {
    initTabList() {
      const nodes = this.getRelationNodes('../jt-tab/index');
      console.log(nodes,'sssssssssss')
      const tabList = nodes.map((node, index) => ({
        name: node.data.name || index,
        title: node.data.title || `Tab ${index + 1}`
      }));
      this.setData({ 
        tabList,
        ishasTitle: tabList.every(i => i.title)
      });
    },

    onClick(e) {
      const dataset = e.target.dataset;
      if (!dataset.name && dataset.name !== 0) return;
      this.setData({ active: dataset.name });
      const item = this.data.tabList.find(item => item.name == dataset.name);
      this.triggerEvent('click-tab', { name: item.name, title: item.title, event: e.target });
    },

    click1(e) {
      const { name, title } = e.currentTarget.dataset;
      this.setData({ active: name });
      this.triggerEvent('click-tab', { name, title, event: e });
    },

    changeTab(e) {
      const { code } = e.currentTarget.dataset;
      // this.setData({ active: code });
      this.triggerEvent('change', { code });
    }
  }
});
