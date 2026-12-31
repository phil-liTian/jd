import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'


export default Behavior({
  behaviors: [paginationBehaviors],
  data: {
    list: [],
    loading: true,
  },
})