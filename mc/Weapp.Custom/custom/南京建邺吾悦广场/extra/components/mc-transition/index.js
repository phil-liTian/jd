import { transition } from '../common/mixins/transition'
Component({
  classes: ['enter-class', 'enter-active-class', 'enter-to-class', 'leave-class', 'leave-active-class', 'leave-to-class'],
  behaviors: [transition(true)],
  data: {
    componentName: 'mc-transition',
  },
  externalClasses: ['custom-class'],
})
