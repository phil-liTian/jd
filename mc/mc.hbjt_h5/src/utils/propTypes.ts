/*
 * @Author: phil
 * @Date: 2025-05-13 13:58:56
 */
import { createTypes } from 'vue-types';
import type { VueTypesInterface } from 'vue-types';

type PropTypes = VueTypesInterface & {};

const newPropTypes = createTypes({
	func: undefined,
	bool: undefined,
	string: undefined,
	number: undefined,
	object: undefined,
	integer: undefined
}) as PropTypes;

class propTypes extends newPropTypes {}

export { propTypes };
