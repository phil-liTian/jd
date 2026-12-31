const weatherMap = require('../../utils/weatherMap.js')

Component({
  properties:{
    item: {
      type: Object,
      value: () => ({})
    }
  },
  data: {
    weatherMap
  }
});