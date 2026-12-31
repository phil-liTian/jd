import { getMedia} from '../../utils/index'
Component({
  properties: {
    noLazyLoad: {
      type: Boolean,
    },
    previewList: {
      type: Array,
    },
    imageOptions: {
      type: Object,
      value: {},
    },
    folder: {
      type: String,
      value: 'png',
    },
    src: {
      type: null,
      observer: 'srcChange',
      optionalTypes: [String],
      value: '',
    },
    mode: {
      type: String,
      value: 'aspectFill',
    },
    height: {
      type: String,
    },
    borderRadius: {
      type: String,
    },
    autoplay: {
      type: Boolean,
      value: false,
    },
    controls: {
      type: Boolean,
      value: false,
    },
    'showCenterPlayBtn': {
      type: Boolean,
      value: false,
    },
  },
  observers: {
    src (value) {
      const media = getMedia(value)
      this.setData({
        isVideo: media.type === 'video',
        localSrc: media.type === 'video' ? media.src : value,
        poster: media.poster,
      })
    },
  },
  methods: {
    timeupdate (e) {
      this.triggerEvent('timeupdate', e.detail)
    },
    load (e) {
      this.triggerEvent('load', e.detail)
    },
    error (e) {
      this.triggerEvent('error', e.detail)
    },
  },
})
