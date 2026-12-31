import { describe, it } from 'vitest';
import * as constants from '../constants';

describe('debug constants import', () => {
  it('should log what is imported', () => {
    console.log('constants module keys:', Object.keys(constants));
    console.log('CODE_SOURCE_MAP:', constants.CODE_SOURCE_MAP);
    console.log('COUPON_TYPE_MAP:', constants.COUPON_TYPE_MAP);
    console.log('VERIFY_BUSINESS_OPTIONS:', constants.VERIFY_BUSINESS_OPTIONS);
  });
});
