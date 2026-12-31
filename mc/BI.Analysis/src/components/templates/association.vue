<template>
  <div class="association"></div>
</template>

<script>
import { mapState } from 'vuex'
export default {
  components: {},
  props: ['tempitem'],
  data() {
    return {}
  },
  computed: {
    ...mapState({}),
  },
  created() {
    this.init()
  },
  methods: {
    init() {},
  },
}
</script>
