import { type VueTypesInterface, createTypes } from 'vue-types'

type EmptyObject = Record<string, never>
type PropTypes = VueTypesInterface & EmptyObject

const newPropTypes = createTypes({
  func: undefined,
  bool: undefined,
  string: undefined,
  number: undefined,
  object: undefined,
  integer: undefined,
}) as PropTypes

class propTypes extends newPropTypes {}

export { propTypes }
