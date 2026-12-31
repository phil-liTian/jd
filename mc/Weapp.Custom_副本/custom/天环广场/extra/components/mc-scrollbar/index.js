Component({
  properties: {
    show: {
      type: Boolean,
      value: false,
    },
    progress: {
      type: Number,
      value: 0,
    },
    thumbWidth: {
      type: Number,
      value: 100,
    },
    thumbMax: {
      type: Number,
      value: 0,
    },
    hintText: {
      type: String,
      value: '',
    },
    hintColor: {
      type: String,
      value: '#808080',
    },
  },
})
