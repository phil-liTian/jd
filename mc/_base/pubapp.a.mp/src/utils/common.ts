export function isNullOrEmpty(value: any) {
  if (
    value == null ||
    String.prototype.trim.call(value) === '' ||
    (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))
  ) {
    return true
  } else {
    return false
  }
}
