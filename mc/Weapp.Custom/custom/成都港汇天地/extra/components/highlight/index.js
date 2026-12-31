Component({
  properties: {
    text: String,
    searchVal: {
      type: String,
      value:'',
      observer: '_validateText'
    },
  },
  data: {

  },
  methods: {
    _validateText (e) {
      if (e.length > 0 && this.properties.text.toLowerCase().indexOf(e.toLowerCase()) > -1) {
        this._filterHighlight(this.properties.text, e)
      }
    },

    _filterHighlight (text, searchVal) {
      const textList = text.split('')
      const valList = searchVal.split('')
      let list = []
      textList.forEach(item => {
        list.push({
          highlight: false,
          text: item
        })
      })
      valList.forEach(valItem => {
        list.forEach(listItem => {
          if (listItem.text.toLowerCase() === valItem.toLowerCase()) {
            listItem.highlight = true
          }
        })
      })
      this.setData({
        highlightList: list
      })
    }
  }
});